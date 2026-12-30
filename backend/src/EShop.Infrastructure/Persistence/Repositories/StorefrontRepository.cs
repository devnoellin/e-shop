using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Storefront;
using EShop.Domain.Catalog;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class StorefrontRepository : IStorefrontRepository
{
    private readonly AppDbContext _dbContext;
    private readonly TimeProvider _timeProvider;

    public StorefrontRepository(AppDbContext dbContext, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<MarqueeAnnouncement>> GetActiveMarqueesAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.MarqueeAnnouncements.AsNoTracking()
            .Where(m => m.IsActive)
            .OrderBy(m => m.SortOrder)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<HeroBanner>> GetActiveBannersAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.HeroBanners.AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.SortOrder)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Categories.AsNoTracking()
            .OrderBy(c => c.SortOrder)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Products.AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .Where(p => p.IsPublished && p.IsFeatured)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Coupon>> GetActiveCouponsAsync(CancellationToken cancellationToken = default)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();

        return await _dbContext.Coupons.AsNoTracking()
            .Where(c => c.IsActive && c.StartsAt <= now && c.EndsAt >= now)
            .OrderBy(c => c.MinOrderAmount)
            .ToListAsync(cancellationToken);
    }

    public async Task<HashSet<Guid>> GetClaimedCouponIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        List<Guid> ids = await _dbContext.MemberCoupons.AsNoTracking()
            .Where(mc => mc.UserId == userId)
            .Select(mc => mc.CouponId)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }
}
