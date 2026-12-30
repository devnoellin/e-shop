using EShop.Domain.Common;

namespace EShop.Domain.Catalog;

public sealed class Category : AggregateRoot
{
    private Category() { }

    private Category(string slug, string nameZh, string nameEn, int sortOrder)
    {
        Id = Guid.NewGuid();
        Slug = slug;
        NameZh = nameZh;
        NameEn = nameEn;
        SortOrder = sortOrder;
    }

    public string Slug { get; private set; } = string.Empty;
    public string NameZh { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }

    public static Category Create(string slug, string nameZh, string nameEn, int sortOrder) =>
        new(slug.Trim().ToLowerInvariant(), nameZh.Trim(), nameEn.Trim(), sortOrder);
}
