using EShop.Domain.Carts;
using EShop.Domain.Catalog;

namespace EShop.Application.Features.Carts;

public interface ICartRepository
{
    Task<IReadOnlyList<CartItem>> GetUserCartItemsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<CartItem?> FindCartItemAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default);
    Task<(Product Product, ProductVariant Variant)?> FindProductVariantAsync(Guid variantId, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, (Product Product, ProductVariant Variant)>> GetVariantsMapAsync(IEnumerable<Guid> variantIds, CancellationToken cancellationToken = default);
    Task AddAsync(CartItem item, CancellationToken cancellationToken = default);
    void Remove(CartItem item);
    void RemoveRange(IEnumerable<CartItem> items);
}
