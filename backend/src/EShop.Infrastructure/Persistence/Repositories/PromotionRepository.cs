using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Promotions;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class PromotionRepository : IPromotionRepository
{
    private readonly AppDbContext _dbContext;
    private readonly TimeProvider _timeProvider;

    public PromotionRepository(AppDbContext dbContext, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<Coupon>> GetActiveCouponsAsync(CancellationToken cancellationToken = default)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();

        return await _dbContext.Coupons.AsNoTracking()
            .Where(c => c.IsActive && c.StartsAt <= now && c.EndsAt >= now)
            .OrderBy(c => c.MinOrderAmount)
            .ToListAsync(cancellationToken);
    }

    public Task<Coupon?> FindByCodeAsync(string normalizedCode, CancellationToken cancellationToken = default) =>
        _dbContext.Coupons.FirstOrDefaultAsync(c => c.Code == normalizedCode, cancellationToken);

    public Task<MemberCoupon?> FindMemberCouponAsync(Guid userId, Guid couponId, CancellationToken cancellationToken = default) =>
        _dbContext.MemberCoupons.AsNoTracking().FirstOrDefaultAsync(mc => mc.UserId == userId && mc.CouponId == couponId, cancellationToken);

    public async Task<HashSet<Guid>> GetClaimedCouponIdsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        List<Guid> ids = await _dbContext.MemberCoupons.AsNoTracking()
            .Where(mc => mc.UserId == userId)
            .Select(mc => mc.CouponId)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }

    public async Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default) =>
        await _dbContext.MemberCoupons.AddAsync(memberCoupon, cancellationToken);
}
