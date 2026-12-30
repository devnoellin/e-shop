using EShop.Domain.Common;

namespace EShop.Domain.Promotions;

public sealed class HeroBanner : AggregateRoot
{
    private HeroBanner() { }

    private HeroBanner(
        string titleZh,
        string titleEn,
        string subtitleZh,
        string subtitleEn,
        string ctaLabelZh,
        string ctaLabelEn,
        string ctaLink,
        string imageUrl,
        int sortOrder,
        bool isActive)
    {
        Id = Guid.NewGuid();
        TitleZh = titleZh;
        TitleEn = titleEn;
        SubtitleZh = subtitleZh;
        SubtitleEn = subtitleEn;
        CtaLabelZh = ctaLabelZh;
        CtaLabelEn = ctaLabelEn;
        CtaLink = ctaLink;
        ImageUrl = imageUrl;
        SortOrder = sortOrder;
        IsActive = isActive;
    }

    public string TitleZh { get; private set; } = string.Empty;
    public string TitleEn { get; private set; } = string.Empty;
    public string SubtitleZh { get; private set; } = string.Empty;
    public string SubtitleEn { get; private set; } = string.Empty;
    public string CtaLabelZh { get; private set; } = string.Empty;
    public string CtaLabelEn { get; private set; } = string.Empty;
    public string CtaLink { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }

    public static HeroBanner Create(
        string titleZh,
        string titleEn,
        string subtitleZh,
        string subtitleEn,
        string ctaLabelZh,
        string ctaLabelEn,
        string ctaLink,
        string imageUrl,
        int sortOrder,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(titleZh) || string.IsNullOrWhiteSpace(imageUrl))
        {
            throw new DomainException(ErrorCodes.ValidationError, "輪播標題與圖片路徑不可為空", 400);
        }

        return new HeroBanner(
            titleZh.Trim(),
            titleEn.Trim(),
            subtitleZh.Trim(),
            subtitleEn.Trim(),
            ctaLabelZh.Trim(),
            ctaLabelEn.Trim(),
            ctaLink.Trim(),
            imageUrl.Trim(),
            sortOrder,
            isActive);
    }

    public void Update(
        string titleZh,
        string titleEn,
        string subtitleZh,
        string subtitleEn,
        string ctaLabelZh,
        string ctaLabelEn,
        string ctaLink,
        string imageUrl,
        int sortOrder,
        bool isActive)
    {
        TitleZh = titleZh.Trim();
        TitleEn = titleEn.Trim();
        SubtitleZh = subtitleZh.Trim();
        SubtitleEn = subtitleEn.Trim();
        CtaLabelZh = ctaLabelZh.Trim();
        CtaLabelEn = ctaLabelEn.Trim();
        CtaLink = ctaLink.Trim();
        ImageUrl = imageUrl.Trim();
        SortOrder = sortOrder;
        IsActive = isActive;
    }
}
