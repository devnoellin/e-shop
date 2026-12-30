using EShop.Domain.Common;

namespace EShop.Domain.Promotions;

public sealed class MarqueeAnnouncement : AggregateRoot
{
    private MarqueeAnnouncement() { }

    private MarqueeAnnouncement(string textZh, string textEn, string linkUrl, int sortOrder, bool isActive)
    {
        Id = Guid.NewGuid();
        TextZh = textZh;
        TextEn = textEn;
        LinkUrl = linkUrl;
        SortOrder = sortOrder;
        IsActive = isActive;
    }

    public string TextZh { get; private set; } = string.Empty;
    public string TextEn { get; private set; } = string.Empty;
    public string LinkUrl { get; private set; } = string.Empty;
    public int SortOrder { get; private set; }
    public bool IsActive { get; private set; }

    public static MarqueeAnnouncement Create(string textZh, string textEn, string linkUrl, int sortOrder, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(textZh))
        {
            throw new DomainException(ErrorCodes.ValidationError, "跑馬燈文字不可為空", 400);
        }

        return new MarqueeAnnouncement(textZh.Trim(), textEn.Trim(), linkUrl.Trim(), sortOrder, isActive);
    }

    public void Update(string textZh, string textEn, string linkUrl, int sortOrder, bool isActive)
    {
        TextZh = textZh.Trim();
        TextEn = textEn.Trim();
        LinkUrl = linkUrl.Trim();
        SortOrder = sortOrder;
        IsActive = isActive;
    }
}
