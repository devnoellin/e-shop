using System.ComponentModel.DataAnnotations;

namespace EShop.Application.Features.AdminProducts;

public sealed record AdminCreateProductRequest(
    [Required, StringLength(120)] string Slug,
    [Required, StringLength(120)] string NameZh,
    [Required, StringLength(120)] string NameEn,
    [Required, StringLength(240)] string SubtitleZh,
    [Required, StringLength(240)] string SubtitleEn,
    [Required, StringLength(60)] string CategorySlug,
    [Range(typeof(decimal), "0.01", "9999999")] decimal BasePrice,
    [Required, StringLength(300)] string ImageUrl,
    [Required, StringLength(80)] string VariantLabelZh,
    [Required, StringLength(80)] string VariantLabelEn,
    [Required, StringLength(60)] string Sku,
    [Range(0, 1000000)] int InitialStock);

public sealed record AdminUpdateProductRequest(
    [Required, StringLength(120)] string NameZh,
    [Required, StringLength(120)] string NameEn,
    [Range(typeof(decimal), "0.01", "9999999")] decimal BasePrice,
    bool IsPublished,
    bool IsFeatured);

public sealed record AdminAdjustStockRequest(
    [Range(0, 1000000)] int StockQuantity);
