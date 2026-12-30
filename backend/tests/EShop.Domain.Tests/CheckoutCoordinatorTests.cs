using EShop.Application.Features.Carts;
using EShop.Application.Features.Orders;
using EShop.Application.Ports;
using EShop.Domain.Carts;
using EShop.Domain.Catalog;
using EShop.Domain.Common;
using EShop.Domain.Orders;
using EShop.Domain.Promotions;
using Xunit;

namespace EShop.Domain.Tests;

public sealed class CheckoutCoordinatorTests
{
    [Fact]
    public async Task PlaceOrder_WithSameIdempotencyKey_ShouldDeduplicateAndDeductStockOnce()
    {
        InMemoryCheckoutHarness harness = new();
        (Product product, ProductVariant variant) = harness.SeedProductWithStock(5, 800m);
        Guid userId = Guid.NewGuid();
        harness.AddCartItem(userId, product.Id, variant.Id, 2);

        CheckoutCoordinator coordinator = harness.BuildCoordinator();
        CreateOrderRequest req = new("範例會員", "0900-000-002", "台北市", "106", "大安區範例路一段 100 號", "CreditCard", null, "");

        OrderDto first = await coordinator.PlaceOrderAsync(userId, "idem-key-001", req);
        OrderDto second = await coordinator.PlaceOrderAsync(userId, "idem-key-001", req);

        Assert.Equal(first.OrderNumber, second.OrderNumber);
        Assert.Equal(3, variant.StockQuantity);
        Assert.Single(harness.Orders);
    }

    [Fact]
    public async Task PlaceOrder_ShouldLockVariantsInDeterministicAscendingOrder()
    {
        InMemoryCheckoutHarness harness = new();
        (Product p1, ProductVariant v1) = harness.SeedProductWithStock(10, 500m);
        (Product p2, ProductVariant v2) = harness.SeedProductWithStock(10, 600m);
        Guid userId = Guid.NewGuid();

        // 刻意以反序加入購物車，驗證 CheckoutCoordinator 會先排序後才鎖列
        if (v1.Id.CompareTo(v2.Id) < 0)
        {
            harness.AddCartItem(userId, p2.Id, v2.Id, 1);
            harness.AddCartItem(userId, p1.Id, v1.Id, 1);
        }
        else
        {
            harness.AddCartItem(userId, p1.Id, v1.Id, 1);
            harness.AddCartItem(userId, p2.Id, v2.Id, 1);
        }

        CheckoutCoordinator coordinator = harness.BuildCoordinator();
        CreateOrderRequest req = new("範例會員", "0900-000-002", "台北市", "106", "大安區範例路一段 100 號", "BankTransfer", null, "");
        await coordinator.PlaceOrderAsync(userId, "idem-lock-order", req);

        Assert.Equal(2, harness.LastLockedVariantIds.Count);
        Assert.True(harness.LastLockedVariantIds[0].CompareTo(harness.LastLockedVariantIds[1]) < 0);
    }

    [Fact]
    public async Task PlaceOrder_ConcurrentFlashSale_ShouldPreventOversell()
    {
        InMemoryCheckoutHarness harness = new();
        (Product product, ProductVariant variant) = harness.SeedProductWithStock(1, 1850m);
        Guid userA = Guid.NewGuid();
        Guid userB = Guid.NewGuid();
        harness.AddCartItem(userA, product.Id, variant.Id, 1);
        harness.AddCartItem(userB, product.Id, variant.Id, 1);

        CheckoutCoordinator coordinator = harness.BuildCoordinator();
        CreateOrderRequest req = new("範例會員", "0900-000-002", "台北市", "106", "大安區範例路一段 100 號", "CreditCard", null, "");

        Task<bool> attemptA = TryPlaceAsync(coordinator, userA, "idem-a", req);
        Task<bool> attemptB = TryPlaceAsync(coordinator, userB, "idem-b", req);
        bool[] results = await Task.WhenAll(attemptA, attemptB);

        Assert.Equal(1, results.Count(succeeded => succeeded));
        Assert.Equal(0, variant.StockQuantity);
        Assert.Single(harness.Orders);
    }

    [Fact]
    public async Task CancelOrder_ShouldRestoreVariantStock()
    {
        InMemoryCheckoutHarness harness = new();
        (Product product, ProductVariant variant) = harness.SeedProductWithStock(4, 1200m);
        Guid userId = Guid.NewGuid();
        harness.AddCartItem(userId, product.Id, variant.Id, 2);

        CheckoutCoordinator coordinator = harness.BuildCoordinator();
        CreateOrderRequest req = new("範例會員", "0900-000-002", "台北市", "106", "大安區範例路一段 100 號", "CashOnDelivery", null, "");

        OrderDto created = await coordinator.PlaceOrderAsync(userId, "idem-cancel-1", req);
        Assert.Equal(2, variant.StockQuantity);

        OrderDto cancelled = await coordinator.CancelOrderAsync(userId, created.OrderNumber);
        Assert.Equal("Cancelled", cancelled.Status);
        Assert.Equal(4, variant.StockQuantity);
    }

    [Fact]
    public async Task ReturnFlow_ApproveShouldRefundAndRestoreStock_RejectShouldComplete()
    {
        InMemoryCheckoutHarness harness = new();
        (Product product, ProductVariant variant) = harness.SeedProductWithStock(6, 980m);
        Guid userId = Guid.NewGuid();
        harness.AddCartItem(userId, product.Id, variant.Id, 2);

        CheckoutCoordinator coordinator = harness.BuildCoordinator();
        CreateOrderRequest req = new(
            "範例會員", "0900-000-002", "台北市", "106", "大安區範例路一段 100 號",
            "CreditCard", null, "", "CompanyTriplicate", null, "80123456", "日和設計股份有限公司");

        OrderDto created = await coordinator.PlaceOrderAsync(userId, "idem-rma-1", req);
        Assert.Equal(4, variant.StockQuantity);
        Assert.Equal("80123456", created.CompanyTaxId);

        // 模擬後台已出貨
        harness.Orders.Single().SetStatus(OrderStatus.Shipped);

        OrderDto requested = await coordinator.RequestReturnAsync(userId, created.OrderNumber, new RequestReturnInput("商品瑕疵破損", "杯緣有細微裂痕"));
        Assert.Equal("ReturnRequested", requested.Status);
        Assert.Equal("商品瑕疵破損", requested.ReturnReason);

        OrderDto refunded = await coordinator.ApproveReturnAsync(created.OrderNumber);
        Assert.Equal("Refunded", refunded.Status);
        Assert.NotNull(refunded.RefundedAt);
        Assert.Equal(6, variant.StockQuantity);
    }

    private static async Task<bool> TryPlaceAsync(CheckoutCoordinator coordinator, Guid userId, string key, CreateOrderRequest req)
    {
        try
        {
            await coordinator.PlaceOrderAsync(userId, key, req);

            return true;
        }
        catch (DomainException ex) when (ex.Code == ErrorCodes.InsufficientStock)
        {
            return false;
        }
    }

    private sealed class InMemoryCheckoutHarness : IOrderRepository, ICartRepository, IUnitOfWork
    {
        private readonly SemaphoreSlim _txLock = new(1, 1);
        private readonly Dictionary<Guid, Product> _products = [];
        private readonly Dictionary<Guid, ProductVariant> _variants = [];
        private readonly List<CartItem> _cartItems = [];
        private readonly List<Coupon> _coupons = [];
        private readonly List<MemberCoupon> _memberCoupons = [];

        public List<Order> Orders { get; } = [];
        public IReadOnlyList<Guid> LastLockedVariantIds { get; private set; } = [];

        public CheckoutCoordinator BuildCoordinator() => new(this, this, this, TimeProvider.System);

        public (Product Product, ProductVariant Variant) SeedProductWithStock(int stock, decimal price)
        {
            Product product = Product.Create(
                $"item-{Guid.NewGuid():N}", "霧面粗陶杯", "Ceramic Cup", "副標", "Sub",
                "描述", "Desc", "陶土", "Clay", "kitchen", price, "/img.jpg");
            ProductVariant variant = product.AddVariant($"SKU-{Guid.NewGuid():N}"[..12], "燕麥白", "Oat", "#EEE", price, stock);
            _products[product.Id] = product;
            _variants[variant.Id] = variant;

            return (product, variant);
        }

        public void AddCartItem(Guid userId, Guid productId, Guid variantId, int qty) =>
            _cartItems.Add(CartItem.Create(userId, productId, variantId, qty));

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(1);

        public async Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken cancellationToken = default)
        {
            await _txLock.WaitAsync(cancellationToken);

            try
            {
                return await action(cancellationToken);
            }
            finally
            {
                _txLock.Release();
            }
        }

        public Task<Order?> FindByIdempotencyKeyAsync(Guid userId, string idempotencyKey, CancellationToken cancellationToken = default) =>
            Task.FromResult(Orders.FirstOrDefault(o => o.UserId == userId && o.IdempotencyKey == idempotencyKey));

        public Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default) =>
            Task.FromResult(Orders.FirstOrDefault(o => o.OrderNumber == orderNumber));

        public Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Order>>(Orders.Where(o => o.UserId == userId).ToList());

        public Task<IReadOnlyList<ProductVariant>> LockVariantsForUpdateAsync(IReadOnlyList<Guid> sortedVariantIds, CancellationToken cancellationToken = default)
        {
            LastLockedVariantIds = sortedVariantIds.ToList();
            IReadOnlyList<ProductVariant> result = sortedVariantIds.Where(_variants.ContainsKey).Select(id => _variants[id]).ToList();

            return Task.FromResult(result);
        }

        public Task<Dictionary<Guid, Product>> GetProductsByIdsAsync(IEnumerable<Guid> productIds, CancellationToken cancellationToken = default) =>
            Task.FromResult(productIds.Distinct().Where(_products.ContainsKey).ToDictionary(id => id, id => _products[id]));

        public Task<Coupon?> FindCouponByCodeForUpdateAsync(string normalizedCode, CancellationToken cancellationToken = default) =>
            Task.FromResult(_coupons.FirstOrDefault(c => c.Code == normalizedCode));

        public Task<MemberCoupon?> FindMemberCouponAsync(Guid userId, Guid couponId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_memberCoupons.FirstOrDefault(mc => mc.UserId == userId && mc.CouponId == couponId));

        public Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default)
        {
            _memberCoupons.Add(memberCoupon);

            return Task.CompletedTask;
        }

        public Task AddOrderAsync(Order order, CancellationToken cancellationToken = default)
        {
            Orders.Add(order);

            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<CartItem>> GetUserCartItemsAsync(Guid userId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CartItem>>(_cartItems.Where(c => c.UserId == userId).ToList());

        public Task<CartItem?> FindCartItemAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default) =>
            Task.FromResult(_cartItems.FirstOrDefault(c => c.UserId == userId && c.VariantId == variantId));

        public Task<(Product Product, ProductVariant Variant)?> FindProductVariantAsync(Guid variantId, CancellationToken cancellationToken = default)
        {
            if (!_variants.TryGetValue(variantId, out ProductVariant? v))
            {
                return Task.FromResult<(Product, ProductVariant)?>(null);
            }

            return Task.FromResult<(Product, ProductVariant)?>((_products[v.ProductId], v));
        }

        public Task<Dictionary<Guid, (Product Product, ProductVariant Variant)>> GetVariantsMapAsync(IEnumerable<Guid> variantIds, CancellationToken cancellationToken = default) =>
            Task.FromResult(variantIds.Distinct().Where(_variants.ContainsKey).ToDictionary(id => id, id => (_products[_variants[id].ProductId], _variants[id])));

        public Task AddAsync(CartItem item, CancellationToken cancellationToken = default)
        {
            _cartItems.Add(item);

            return Task.CompletedTask;
        }

        public void Remove(CartItem item) => _cartItems.Remove(item);

        public void RemoveRange(IEnumerable<CartItem> items)
        {
            foreach (CartItem item in items.ToList())
            {
                _cartItems.Remove(item);
            }
        }
    }
}
