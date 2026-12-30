using EShop.Domain.Common;

namespace EShop.Domain.Catalog;

public sealed class Product : AggregateRoot
{
    private readonly List<ProductVariant> _variants = [];

    private Product() { }

    private Product(
        string slug,
        string nameZh,
        string nameEn,
        string subtitleZh,
        string subtitleEn,
        string descriptionZh,
        string descriptionEn,
        string materialZh,
        string materialEn,
        string categorySlug,
        decimal basePrice,
        string imageUrl,
        bool isPublished,
        bool isFeatured,
        DateTimeOffset createdAt)
    {
        Id = Guid.NewGuid();
        Slug = slug;
        NameZh = nameZh;
        NameEn = nameEn;
        SubtitleZh = subtitleZh;
        SubtitleEn = subtitleEn;
        DescriptionZh = descriptionZh;
        DescriptionEn = descriptionEn;
        MaterialZh = materialZh;
        MaterialEn = materialEn;
        CategorySlug = categorySlug;
        BasePrice = basePrice;
        ImageUrl = imageUrl;
        IsPublished = isPublished;
        IsFeatured = isFeatured;
        CreatedAt = createdAt;
    }

    public string Slug { get; private set; } = string.Empty;
    public string NameZh { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;
    public string SubtitleZh { get; private set; } = string.Empty;
    public string SubtitleEn { get; private set; } = string.Empty;
    public string DescriptionZh { get; private set; } = string.Empty;
    public string DescriptionEn { get; private set; } = string.Empty;
    public string MaterialZh { get; private set; } = string.Empty;
    public string MaterialEn { get; private set; } = string.Empty;
    public string CategorySlug { get; private set; } = string.Empty;
    public decimal BasePrice { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public bool IsPublished { get; private set; }
    public bool IsFeatured { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<ProductVariant> Variants => _variants.AsReadOnly();

    public static Product Create(
        string slug,
        string nameZh,
        string nameEn,
        string subtitleZh,
        string subtitleEn,
        string descriptionZh,
        string descriptionEn,
        string materialZh,
        string materialEn,
        string categorySlug,
        decimal basePrice,
        string imageUrl,
        bool isPublished = true,
        bool isFeatured = false,
        DateTimeOffset? utcNow = null)
    {
        if (string.IsNullOrWhiteSpace(slug) || string.IsNullOrWhiteSpace(nameZh) || basePrice <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "商品識別碼、名稱與價格必須有效", 400);
        }

        return new Product(
            slug.Trim().ToLowerInvariant(),
            nameZh.Trim(),
            nameEn.Trim(),
            subtitleZh.Trim(),
            subtitleEn.Trim(),
            descriptionZh.Trim(),
            descriptionEn.Trim(),
            materialZh.Trim(),
            materialEn.Trim(),
            categorySlug.Trim().ToLowerInvariant(),
            basePrice,
            imageUrl.Trim(),
            isPublished,
            isFeatured,
            utcNow ?? DateTimeOffset.UtcNow);
    }

    public ProductVariant AddVariant(string sku, string labelZh, string labelEn, string colorHex, decimal price, int stockQuantity)
    {
        ProductVariant variant = ProductVariant.Create(Id, sku, labelZh, labelEn, colorHex, price, stockQuantity);

        _variants.Add(variant);

        return variant;
    }

    public void UpdateCatalogInfo(string nameZh, string nameEn, decimal basePrice, bool isPublished, bool isFeatured)
    {
        if (string.IsNullOrWhiteSpace(nameZh) || basePrice <= 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "商品名稱與售價不可為空或小於等於零", 400);
        }

        NameZh = nameZh.Trim();
        NameEn = nameEn.Trim();
        BasePrice = basePrice;
        IsPublished = isPublished;
        IsFeatured = isFeatured;
    }
}
