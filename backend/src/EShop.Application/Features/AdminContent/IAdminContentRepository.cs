using EShop.Domain.Promotions;

namespace EShop.Application.Features.AdminContent;

public interface IAdminContentRepository
{
    Task<IReadOnlyList<MarqueeAnnouncement>> GetAllMarqueesAsync(CancellationToken cancellationToken = default);
    Task<MarqueeAnnouncement?> FindMarqueeAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddMarqueeAsync(MarqueeAnnouncement marquee, CancellationToken cancellationToken = default);
    void RemoveMarquee(MarqueeAnnouncement marquee);
    Task<IReadOnlyList<HeroBanner>> GetAllBannersAsync(CancellationToken cancellationToken = default);
    Task<HeroBanner?> FindBannerAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddBannerAsync(HeroBanner banner, CancellationToken cancellationToken = default);
    void RemoveBanner(HeroBanner banner);
}
