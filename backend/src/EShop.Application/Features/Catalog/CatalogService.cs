using EShop.Domain.Catalog;
using EShop.Domain.Common;

namespace EShop.Application.Features.Catalog;

public sealed class CatalogService
{
    private readonly ICatalogRepository _repository;

    public CatalogService(ICatalogRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Category> categories = await _repository.GetCategoriesAsync(cancellationToken);

        return categories.Select(c => new CategoryDto(c.Slug, c.NameZh, c.NameEn, c.SortOrder)).ToList();
    }

    public async Task<IReadOnlyList<ProductSummaryDto>> QueryProductsAsync(ProductListQuery query, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> products = await _repository.QueryPublishedProductsAsync(query, cancellationToken);

        return products.Select(CatalogMapper.ToSummary).ToList();
    }

    public async Task<ProductDetailDto> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        Product? product = await _repository.FindBySlugAsync(slug.Trim().ToLowerInvariant(), cancellationToken);

        if (product is null || !product.IsPublished)
        {
            throw new DomainException(ErrorCodes.NotFound, "找不到此商品", 404);
        }

        IReadOnlyList<Product> related = await _repository.GetRelatedProductsAsync(product.CategorySlug, product.Id, cancellationToken);

        return new ProductDetailDto(
            product.Id,
            product.Slug,
            product.NameZh,
            product.NameEn,
            product.SubtitleZh,
            product.SubtitleEn,
            product.DescriptionZh,
            product.DescriptionEn,
            product.MaterialZh,
            product.MaterialEn,
            product.CategorySlug,
            product.BasePrice,
            product.ImageUrl,
            product.IsPublished,
            product.IsFeatured,
            product.Variants.Select(CatalogMapper.ToVariant).ToList(),
            related.Select(CatalogMapper.ToSummary).ToList());
    }
}
