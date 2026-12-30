using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.AdminContent;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AdminContentRepository : IAdminContentRepository
{
    private readonly AppDbContext _dbContext;

    public AdminContentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<MarqueeAnnouncement>> GetAllMarqueesAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.MarqueeAnnouncements
            .AsNoTracking()
            .OrderBy(m => m.SortOrder)
            .ToListAsync(cancellationToken);

    public Task<MarqueeAnnouncement?> FindMarqueeAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.MarqueeAnnouncements.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task AddMarqueeAsync(MarqueeAnnouncement marquee, CancellationToken cancellationToken = default) =>
        await _dbContext.MarqueeAnnouncements.AddAsync(marquee, cancellationToken);

    public void RemoveMarquee(MarqueeAnnouncement marquee) =>
        _dbContext.MarqueeAnnouncements.Remove(marquee);

    public async Task<IReadOnlyList<HeroBanner>> GetAllBannersAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.HeroBanners
            .AsNoTracking()
            .OrderBy(b => b.SortOrder)
            .ToListAsync(cancellationToken);

    public Task<HeroBanner?> FindBannerAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.HeroBanners.FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task AddBannerAsync(HeroBanner banner, CancellationToken cancellationToken = default) =>
        await _dbContext.HeroBanners.AddAsync(banner, cancellationToken);

    public void RemoveBanner(HeroBanner banner) =>
        _dbContext.HeroBanners.Remove(banner);
}
