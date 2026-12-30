using EShop.Application.Features.Storefront;
using EShop.Application.Ports;
using EShop.Domain.Common;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.AdminContent;

public sealed class AdminContentService
{
    private readonly IAdminContentRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AdminContentService(IAdminContentRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AdminContentBundleDto> GetContentAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MarqueeAnnouncement> marquees = await _repository.GetAllMarqueesAsync(cancellationToken);
        IReadOnlyList<HeroBanner> banners = await _repository.GetAllBannersAsync(cancellationToken);

        return new AdminContentBundleDto(
            marquees.Select(MapMarquee).ToList(),
            banners.Select(MapBanner).ToList());
    }

    public async Task<MarqueeDto> CreateMarqueeAsync(
        AdminUpsertMarqueeRequest request,
        CancellationToken cancellationToken = default)
    {
        MarqueeAnnouncement marquee = MarqueeAnnouncement.Create(
            request.TextZh,
            request.TextEn,
            request.LinkUrl,
            request.SortOrder,
            request.IsActive);

        await _repository.AddMarqueeAsync(marquee, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapMarquee(marquee);
    }

    public async Task<MarqueeDto> UpdateMarqueeAsync(
        Guid id,
        AdminUpsertMarqueeRequest request,
        CancellationToken cancellationToken = default)
    {
        MarqueeAnnouncement marquee = await _repository.FindMarqueeAsync(id, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到跑馬燈項目", 404);

        marquee.Update(request.TextZh, request.TextEn, request.LinkUrl, request.SortOrder, request.IsActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapMarquee(marquee);
    }

    public async Task DeleteMarqueeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        MarqueeAnnouncement? marquee = await _repository.FindMarqueeAsync(id, cancellationToken);

        if (marquee is null)
        {
            return;
        }

        _repository.RemoveMarquee(marquee);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<HeroBannerDto> CreateBannerAsync(
        AdminUpsertBannerRequest request,
        CancellationToken cancellationToken = default)
    {
        HeroBanner banner = HeroBanner.Create(
            request.TitleZh,
            request.TitleEn,
            request.SubtitleZh,
            request.SubtitleEn,
            request.CtaLabelZh,
            request.CtaLabelEn,
            request.CtaLink,
            request.ImageUrl,
            request.SortOrder,
            request.IsActive);

        await _repository.AddBannerAsync(banner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapBanner(banner);
    }

    public async Task<HeroBannerDto> UpdateBannerAsync(
        Guid id,
        AdminUpsertBannerRequest request,
        CancellationToken cancellationToken = default)
    {
        HeroBanner banner = await _repository.FindBannerAsync(id, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到輪播項目", 404);

        banner.Update(
            request.TitleZh,
            request.TitleEn,
            request.SubtitleZh,
            request.SubtitleEn,
            request.CtaLabelZh,
            request.CtaLabelEn,
            request.CtaLink,
            request.ImageUrl,
            request.SortOrder,
            request.IsActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapBanner(banner);
    }

    public async Task DeleteBannerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        HeroBanner? banner = await _repository.FindBannerAsync(id, cancellationToken);

        if (banner is null)
        {
            return;
        }

        _repository.RemoveBanner(banner);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static MarqueeDto MapMarquee(MarqueeAnnouncement marquee) =>
        new(marquee.Id, marquee.TextZh, marquee.TextEn, marquee.LinkUrl, marquee.SortOrder, marquee.IsActive);

    private static HeroBannerDto MapBanner(HeroBanner banner) =>
        new(
            banner.Id,
            banner.TitleZh,
            banner.TitleEn,
            banner.SubtitleZh,
            banner.SubtitleEn,
            banner.CtaLabelZh,
            banner.CtaLabelEn,
            banner.CtaLink,
            banner.ImageUrl,
            banner.SortOrder,
            banner.IsActive);
}
