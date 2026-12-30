using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Orders;
using EShop.Domain.Catalog;
using EShop.Domain.Orders;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<Order?> FindByIdempotencyKeyAsync(Guid userId, string idempotencyKey, CancellationToken cancellationToken = default) =>
        _dbContext.Orders.AsNoTracking()
            .Include(o => o.Items)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.UserId == userId && o.IdempotencyKey == idempotencyKey, cancellationToken);

    public Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default) =>
        _dbContext.Orders
            .Include(o => o.Items)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber, cancellationToken);

    public async Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _dbContext.Orders.AsNoTracking()
            .Include(o => o.Items)
            .AsSplitQuery()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProductVariant>> LockVariantsForUpdateAsync(IReadOnlyList<Guid> sortedVariantIds, CancellationToken cancellationToken = default)
    {
        if (sortedVariantIds.Count == 0)
        {
            return [];
        }
        Guid[] ids = sortedVariantIds.ToArray();

        return await _dbContext.ProductVariants
            .FromSqlInterpolated($"SELECT * FROM product_variants WHERE \"Id\" = ANY({ids}) ORDER BY \"Id\" ASC FOR UPDATE")
            .ToListAsync(cancellationToken);
    }

    public Task<Dictionary<Guid, Product>> GetProductsByIdsAsync(IEnumerable<Guid> productIds, CancellationToken cancellationToken = default)
    {
        List<Guid> ids = productIds.Distinct().ToList();

        return _dbContext.Products.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);
    }

    public Task<Coupon?> FindCouponByCodeForUpdateAsync(string normalizedCode, CancellationToken cancellationToken = default) =>
        _dbContext.Coupons
            .FromSqlInterpolated($"SELECT * FROM coupons WHERE \"Code\" = {normalizedCode} FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken);

    public Task<MemberCoupon?> FindMemberCouponAsync(Guid userId, Guid couponId, CancellationToken cancellationToken = default) =>
        _dbContext.MemberCoupons.FirstOrDefaultAsync(mc => mc.UserId == userId && mc.CouponId == couponId, cancellationToken);

    public async Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default) =>
        await _dbContext.MemberCoupons.AddAsync(memberCoupon, cancellationToken);

    public async Task AddOrderAsync(Order order, CancellationToken cancellationToken = default) =>
        await _dbContext.Orders.AddAsync(order, cancellationToken);
}
