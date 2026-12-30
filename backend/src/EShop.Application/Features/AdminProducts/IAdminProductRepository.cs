using EShop.Domain.Catalog;

namespace EShop.Application.Features.AdminProducts;

public interface IAdminProductRepository
{
    Task<IReadOnlyList<Product>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    Task<Product?> FindProductAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProductVariant?> FindVariantAsync(Guid variantId, CancellationToken cancellationToken = default);
    Task AddProductAsync(Product product, CancellationToken cancellationToken = default);
}
