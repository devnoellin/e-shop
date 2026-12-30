using EShop.Application.Features.Catalog;
using EShop.Application.Features.Promotions;

namespace EShop.Application.Features.Storefront;

public sealed record MarqueeDto(Guid Id, string TextZh, string TextEn, string LinkUrl, int SortOrder, bool IsActive);

public sealed record HeroBannerDto(
    Guid Id,
    string TitleZh,
    string TitleEn,
    string SubtitleZh,
    string SubtitleEn,
    string CtaLabelZh,
    string CtaLabelEn,
    string CtaLink,
    string ImageUrl,
    int SortOrder,
    bool IsActive);

public sealed record StorefrontHomeDto(
    IReadOnlyList<MarqueeDto> Marquees,
    IReadOnlyList<HeroBannerDto> Banners,
    IReadOnlyList<CategoryDto> Categories,
    IReadOnlyList<ProductSummaryDto> FeaturedProducts,
    IReadOnlyList<CouponDto> HighlightCoupons);
