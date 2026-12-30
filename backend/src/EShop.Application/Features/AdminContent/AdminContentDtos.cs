using System.ComponentModel.DataAnnotations;
using EShop.Application.Features.Storefront;

namespace EShop.Application.Features.AdminContent;

public sealed record AdminUpsertMarqueeRequest(
    [Required, StringLength(240)] string TextZh,
    [Required, StringLength(240)] string TextEn,
    [Required, StringLength(200)] string LinkUrl,
    int SortOrder,
    bool IsActive);

public sealed record AdminUpsertBannerRequest(
    [Required, StringLength(120)] string TitleZh,
    [Required, StringLength(120)] string TitleEn,
    [Required, StringLength(300)] string SubtitleZh,
    [Required, StringLength(300)] string SubtitleEn,
    [Required, StringLength(60)] string CtaLabelZh,
    [Required, StringLength(60)] string CtaLabelEn,
    [Required, StringLength(200)] string CtaLink,
    [Required, StringLength(300)] string ImageUrl,
    int SortOrder,
    bool IsActive);

public sealed record AdminContentBundleDto(IReadOnlyList<MarqueeDto> Marquees, IReadOnlyList<HeroBannerDto> Banners);
