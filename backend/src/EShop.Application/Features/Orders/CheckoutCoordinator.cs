using EShop.Application.Features.Carts;
using EShop.Application.Ports;
using EShop.Domain.Carts;
using EShop.Domain.Catalog;
using EShop.Domain.Common;
using EShop.Domain.Orders;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Orders;

public sealed class CheckoutCoordinator
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public CheckoutCoordinator(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<OrderDto> PlaceOrderAsync(Guid userId, string idempotencyKey, CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        string safeKey = string.IsNullOrWhiteSpace(idempotencyKey) ? Guid.NewGuid().ToString("N") : idempotencyKey.Trim();
        Order? duplicate = await _orderRepository.FindByIdempotencyKeyAsync(userId, safeKey, cancellationToken);

        if (duplicate is not null)
        {
            return OrderMapper.ToDto(duplicate);
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            transactionToken => ExecuteCheckoutTransactionAsync(userId, safeKey, request, transactionToken),
            cancellationToken);
    }

    private async Task<OrderDto> ExecuteCheckoutTransactionAsync(
        Guid userId,
        string safeKey,
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CartItem> cartItems = await _cartRepository.GetUserCartItemsAsync(userId, cancellationToken);

        if (cartItems.Count == 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "購物車內沒有商品", 400);
        }

        (decimal subtotal, Dictionary<Guid, ProductVariant> variantMap, Dictionary<Guid, Product> productMap) =
            await LockAndDeductInventoryAsync(cartItems, cancellationToken);

        DateTimeOffset now = _timeProvider.GetUtcNow();
        decimal baseShipping = subtotal >= CartService.FreeShippingThreshold ? 0m : CartService.DefaultShippingFee;
        string orderNumber = $"ES{now:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}";
        (decimal discountAmount, decimal finalShipping, string? appliedCouponCode) =
            await ResolveOrderPricingAsync(userId, request.CouponCode, subtotal, baseShipping, orderNumber, cancellationToken);

        Order order = BuildOrderEntity(
            orderNumber,
            userId,
            safeKey,
            subtotal,
            discountAmount,
            finalShipping,
            appliedCouponCode,
            request,
            cartItems,
            productMap,
            variantMap,
            now);

        await _orderRepository.AddOrderAsync(order, cancellationToken);
        _cartRepository.RemoveRange(cartItems);

        return OrderMapper.ToDto(order);
    }

    private async Task<(decimal Subtotal, Dictionary<Guid, ProductVariant> VariantMap, Dictionary<Guid, Product> ProductMap)> LockAndDeductInventoryAsync(
        IReadOnlyList<CartItem> cartItems,
        CancellationToken cancellationToken)
    {
        // 依固定 VariantId 升冪排序取得 FOR UPDATE 悲觀鎖，杜絕併發死鎖與超賣
        List<Guid> sortedVariantIds = cartItems.Select(c => c.VariantId).Distinct().OrderBy(id => id).ToList();
        IReadOnlyList<ProductVariant> lockedVariants = await _orderRepository.LockVariantsForUpdateAsync(sortedVariantIds, cancellationToken);
        Dictionary<Guid, ProductVariant> variantMap = lockedVariants.ToDictionary(v => v.Id);
        Dictionary<Guid, Product> productMap = await _orderRepository.GetProductsByIdsAsync(
            cartItems.Select(c => c.ProductId).Distinct(),
            cancellationToken);

        decimal subtotal = 0m;

        foreach (CartItem item in cartItems)
        {
            if (!variantMap.TryGetValue(item.VariantId, out ProductVariant? variant) || !productMap.ContainsKey(item.ProductId))
            {
                throw new DomainException(ErrorCodes.NotFound, "購物車包含已下架商品，請重新整理", 404);
            }

            variant.DeductStock(item.Quantity);
            subtotal += variant.Price * item.Quantity;
        }

        return (subtotal, variantMap, productMap);
    }

    private async Task<(decimal DiscountAmount, decimal FinalShipping, string? AppliedCouponCode)> ResolveOrderPricingAsync(
        Guid userId,
        string? couponCode,
        decimal subtotal,
        decimal baseShipping,
        string orderNumber,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
        {
            return (0m, baseShipping, null);
        }

        (decimal discount, decimal shipping, string code) = await ApplyCouponAsync(
            userId, couponCode, subtotal, baseShipping, orderNumber, cancellationToken);

        return (discount, shipping, code);
    }

    private static Order BuildOrderEntity(
        string orderNumber,
        Guid userId,
        string safeKey,
        decimal subtotal,
        decimal discountAmount,
        decimal finalShipping,
        string? appliedCouponCode,
        CreateOrderRequest request,
        IReadOnlyList<CartItem> cartItems,
        IReadOnlyDictionary<Guid, Product> productMap,
        IReadOnlyDictionary<Guid, ProductVariant> variantMap,
        DateTimeOffset createdAt)
    {
        InvoiceType parsedInvoiceType = Enum.TryParse<InvoiceType>(request.InvoiceType, true, out InvoiceType parsed)
            ? parsed
            : InvoiceType.CloudCarrier;

        string fullAddress = $"{request.PostalCode.Trim()} {request.City.Trim()}{request.AddressLine.Trim()}".Trim();
        Order order = Order.Create(
            orderNumber,
            userId,
            safeKey,
            subtotal,
            discountAmount,
            finalShipping,
            appliedCouponCode,
            request.RecipientName,
            request.RecipientPhone,
            fullAddress,
            string.IsNullOrWhiteSpace(request.PaymentMethod) ? "CreditCard" : request.PaymentMethod,
            request.Note ?? string.Empty,
            parsedInvoiceType,
            request.InvoiceCarrier,
            request.CompanyTaxId,
            request.CompanyTitle,
            request.DonationCode,
            createdAt);

        foreach (CartItem item in cartItems)
        {
            Product product = productMap[item.ProductId];
            ProductVariant variant = variantMap[item.VariantId];

            order.AddItem(product.Id, variant.Id, product.NameZh, product.NameEn, variant.LabelZh, product.ImageUrl, variant.Price, item.Quantity);
        }

        return order;
    }

    public async Task<OrderDto> CancelOrderAsync(Guid userId, string orderNumber, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
        {
            Order order = await _orderRepository.FindByOrderNumberAsync(orderNumber, transactionToken)
                ?? throw new DomainException(ErrorCodes.NotFound, "找不到此訂單", 404);

            if (order.UserId != userId)
            {
                throw new DomainException(ErrorCodes.Forbidden, "無權操作此訂單", 403);
            }

            order.Cancel(_timeProvider.GetUtcNow());

            List<Guid> sortedVariantIds = order.Items.Select(i => i.VariantId).Distinct().OrderBy(id => id).ToList();
            IReadOnlyList<ProductVariant> variants = await _orderRepository.LockVariantsForUpdateAsync(sortedVariantIds, transactionToken);
            Dictionary<Guid, ProductVariant> variantMap = variants.ToDictionary(v => v.Id);

            foreach (OrderItem item in order.Items)
            {
                if (variantMap.TryGetValue(item.VariantId, out ProductVariant? variant))
                {
                    variant.RestoreStock(item.Quantity);
                }
            }

            return OrderMapper.ToDto(order);
        }, cancellationToken);
    }

    public async Task<OrderDto> RequestReturnAsync(Guid userId, string orderNumber, RequestReturnInput request, CancellationToken cancellationToken = default)
    {
        Order order = await _orderRepository.FindByOrderNumberAsync(orderNumber, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到此訂單", 404);

        if (order.UserId != userId)
        {
            throw new DomainException(ErrorCodes.Forbidden, "無權操作此訂單", 403);
        }

        order.RequestReturn(request.Reason, request.Note ?? string.Empty, _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OrderMapper.ToDto(order);
    }

    public async Task<OrderDto> ApproveReturnAsync(string orderNumber, CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async transactionToken =>
        {
            Order order = await _orderRepository.FindByOrderNumberAsync(orderNumber, transactionToken)
                ?? throw new DomainException(ErrorCodes.NotFound, "找不到此訂單", 404);

            order.ApproveReturn(_timeProvider.GetUtcNow());

            // 核准退貨後依固定順序悲觀鎖回補商品庫存
            List<Guid> sortedVariantIds = order.Items.Select(i => i.VariantId).Distinct().OrderBy(id => id).ToList();
            IReadOnlyList<ProductVariant> variants = await _orderRepository.LockVariantsForUpdateAsync(sortedVariantIds, transactionToken);
            Dictionary<Guid, ProductVariant> variantMap = variants.ToDictionary(v => v.Id);

            foreach (OrderItem item in order.Items)
            {
                if (variantMap.TryGetValue(item.VariantId, out ProductVariant? variant))
                {
                    variant.RestoreStock(item.Quantity);
                }
            }

            return OrderMapper.ToDto(order);
        }, cancellationToken);
    }

    public async Task<OrderDto> RejectReturnAsync(string orderNumber, CancellationToken cancellationToken = default)
    {
        Order order = await _orderRepository.FindByOrderNumberAsync(orderNumber, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到此訂單", 404);

        order.RejectReturn(_timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return OrderMapper.ToDto(order);
    }

    private async Task<(decimal Discount, decimal Shipping, string Code)> ApplyCouponAsync(
        Guid userId,
        string rawCode,
        decimal subtotal,
        decimal baseShipping,
        string orderNumber,
        CancellationToken cancellationToken)
    {
        string normalized = rawCode.Trim().ToUpperInvariant();
        Coupon coupon = await _orderRepository.FindCouponByCodeForUpdateAsync(normalized, cancellationToken)
            ?? throw new DomainException(ErrorCodes.CouponInvalid, "無效的優惠碼", 400);

        MemberCoupon? memberCoupon = await _orderRepository.FindMemberCouponAsync(userId, coupon.Id, cancellationToken);

        DateTimeOffset now = _timeProvider.GetUtcNow();

        if (memberCoupon is null)
        {
            coupon.ReserveClaim(now);
            memberCoupon = MemberCoupon.Create(userId, coupon.Id, now);
            await _orderRepository.AddMemberCouponAsync(memberCoupon, cancellationToken);
        }

        DiscountCalculationResult result = coupon.CalculateDiscount(subtotal, baseShipping, now);

        memberCoupon.MarkUsed(orderNumber, now);

        return (result.DiscountAmount, result.FinalShippingFee, coupon.Code);
    }
}
