using EShop.Application.Ports;
using EShop.Domain.Carts;
using EShop.Domain.Catalog;
using EShop.Domain.Common;

namespace EShop.Application.Features.Carts;

public sealed class CartService
{
    public const decimal FreeShippingThreshold = 1500m;
    public const decimal DefaultShippingFee = 80m;

    private readonly ICartRepository _cartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public CartService(ICartRepository cartRepository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    {
        _cartRepository = cartRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<CartSummaryDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CartItem> items = await _cartRepository.GetUserCartItemsAsync(userId, cancellationToken);

        if (items.Count == 0)
        {
            return new CartSummaryDto([], 0, 0m, 0m, FreeShippingThreshold);
        }

        Dictionary<Guid, (Product Product, ProductVariant Variant)> variantMap =
            await _cartRepository.GetVariantsMapAsync(items.Select(i => i.VariantId), cancellationToken);

        List<CartItemDto> dtoItems = [];

        foreach (CartItem item in items)
        {
            if (!variantMap.TryGetValue(item.VariantId, out (Product Product, ProductVariant Variant) pair))
            {
                continue;
            }
            decimal lineTotal = pair.Variant.Price * item.Quantity;

            dtoItems.Add(new CartItemDto(
                pair.Product.Id,
                pair.Variant.Id,
                pair.Product.Slug,
                pair.Product.NameZh,
                pair.Product.NameEn,
                pair.Variant.LabelZh,
                pair.Variant.LabelEn,
                pair.Product.ImageUrl,
                pair.Variant.Price,
                item.Quantity,
                pair.Variant.StockQuantity,
                lineTotal));
        }

        decimal subtotal = dtoItems.Sum(i => i.LineTotal);
        decimal shipping = subtotal == 0m || subtotal >= FreeShippingThreshold ? 0m : DefaultShippingFee;

        return new CartSummaryDto(dtoItems, dtoItems.Sum(i => i.Quantity), subtotal, shipping, FreeShippingThreshold);
    }

    public async Task<CartSummaryDto> AddItemAsync(Guid userId, AddCartItemRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Quantity <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "購買數量必須大於 0", 400);
        }

        (Product Product, ProductVariant Variant) pair = await _cartRepository.FindProductVariantAsync(request.VariantId, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定商品規格", 404);

        CartItem? existing = await _cartRepository.FindCartItemAsync(userId, request.VariantId, cancellationToken);
        int targetQuantity = (existing?.Quantity ?? 0) + request.Quantity;

        if (targetQuantity > pair.Variant.StockQuantity)
        {
            throw new DomainException(ErrorCodes.InsufficientStock, $"此規格目前最多可購買 {pair.Variant.StockQuantity} 件", 409);
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();

        if (existing is null)
        {
            await _cartRepository.AddAsync(CartItem.Create(userId, pair.Product.Id, pair.Variant.Id, request.Quantity, now), cancellationToken);
        }
        else
        {
            existing.AddQuantity(request.Quantity, now);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<CartSummaryDto> UpdateItemAsync(Guid userId, Guid variantId, UpdateCartItemRequest request, CancellationToken cancellationToken = default)
    {
        CartItem? existing = await _cartRepository.FindCartItemAsync(userId, variantId, cancellationToken);

        if (existing is null)
        {
            return await GetCartAsync(userId, cancellationToken);
        }

        if (request.Quantity <= 0)
        {
            _cartRepository.Remove(existing);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return await GetCartAsync(userId, cancellationToken);
        }

        (Product Product, ProductVariant Variant) pair = await _cartRepository.FindProductVariantAsync(variantId, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定商品規格", 404);

        if (request.Quantity > pair.Variant.StockQuantity)
        {
            throw new DomainException(ErrorCodes.InsufficientStock, $"此規格庫存上限為 {pair.Variant.StockQuantity} 件", 409);
        }

        existing.SetQuantity(request.Quantity, _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<CartSummaryDto> RemoveItemAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default)
    {
        CartItem? existing = await _cartRepository.FindCartItemAsync(userId, variantId, cancellationToken);

        if (existing is not null)
        {
            _cartRepository.Remove(existing);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<CartSummaryDto> MergeItemsAsync(Guid userId, MergeCartRequest request, CancellationToken cancellationToken = default)
    {
        foreach (AddCartItemRequest item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                continue;
            }
            (Product Product, ProductVariant Variant)? pair = await _cartRepository.FindProductVariantAsync(item.VariantId, cancellationToken);

            if (pair is null || pair.Value.Variant.StockQuantity <= 0)
            {
                continue;
            }

            CartItem? existing = await _cartRepository.FindCartItemAsync(userId, item.VariantId, cancellationToken);
            int clampedQuantity = Math.Min(pair.Value.Variant.StockQuantity, (existing?.Quantity ?? 0) + item.Quantity);

            DateTimeOffset now = _timeProvider.GetUtcNow();

            if (existing is null)
            {
                await _cartRepository.AddAsync(CartItem.Create(userId, pair.Value.Product.Id, item.VariantId, clampedQuantity, now), cancellationToken);
            }
            else
            {
                existing.SetQuantity(clampedQuantity, now);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetCartAsync(userId, cancellationToken);
    }
}
