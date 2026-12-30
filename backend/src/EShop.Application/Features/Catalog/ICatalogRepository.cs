using EShop.Domain.Catalog;

namespace EShop.Application.Features.Catalog;

public interface ICatalogRepository
{
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> QueryPublishedProductsAsync(ProductListQuery query, CancellationToken cancellationToken = default);
    Task<Product?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetRelatedProductsAsync(string categorySlug, Guid excludeProductId, CancellationToken cancellationToken = default);
}
