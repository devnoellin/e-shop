using EShop.Domain.Catalog;

namespace EShop.Application.Features.Catalog;

public sealed record CategoryDto(string Slug, string NameZh, string NameEn, int SortOrder);

public sealed record ProductVariantDto(
    Guid Id,
    string Sku,
    string LabelZh,
    string LabelEn,
    string ColorHex,
    decimal Price,
    int StockQuantity);

public sealed record ProductSummaryDto(
    Guid Id,
    string Slug,
    string NameZh,
    string NameEn,
    string SubtitleZh,
    string SubtitleEn,
    string CategorySlug,
    decimal BasePrice,
    string ImageUrl,
    bool IsPublished,
    bool IsFeatured,
    int TotalStock,
    IReadOnlyList<ProductVariantDto> Variants);

public sealed record ProductDetailDto(
    Guid Id,
    string Slug,
    string NameZh,
    string NameEn,
    string SubtitleZh,
    string SubtitleEn,
    string DescriptionZh,
    string DescriptionEn,
    string MaterialZh,
    string MaterialEn,
    string CategorySlug,
    decimal BasePrice,
    string ImageUrl,
    bool IsPublished,
    bool IsFeatured,
    IReadOnlyList<ProductVariantDto> Variants,
    IReadOnlyList<ProductSummaryDto> RelatedProducts);

public sealed record ProductListQuery(string? Category, string? Keyword, string? Sort, decimal? MinPrice, decimal? MaxPrice);

public static class CatalogMapper
{
    public static ProductSummaryDto ToSummary(Product product) =>
        new(
            product.Id,
            product.Slug,
            product.NameZh,
            product.NameEn,
            product.SubtitleZh,
            product.SubtitleEn,
            product.CategorySlug,
            product.BasePrice,
            product.ImageUrl,
            product.IsPublished,
            product.IsFeatured,
            product.Variants.Sum(v => v.StockQuantity),
            product.Variants.Select(ToVariant).ToList());

    public static ProductVariantDto ToVariant(ProductVariant variant) =>
        new(variant.Id, variant.Sku, variant.LabelZh, variant.LabelEn, variant.ColorHex, variant.Price, variant.StockQuantity);
}
