using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.AdminPromotions;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AdminPromotionRepository : IAdminPromotionRepository
{
    private readonly AppDbContext _dbContext;

    public AdminPromotionRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Coupon>> GetAllCouponsAsync(CancellationToken cancellationToken = default) =>
        await _dbContext.Coupons
            .AsNoTracking()
            .OrderByDescending(c => c.StartsAt)
            .ToListAsync(cancellationToken);

    public Task<Coupon?> FindCouponAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Coupons.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddCouponAsync(Coupon coupon, CancellationToken cancellationToken = default) =>
        await _dbContext.Coupons.AddAsync(coupon, cancellationToken);
}
