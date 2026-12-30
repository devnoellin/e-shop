using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Members;
using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class MemberRepository : IMemberRepository
{
    private readonly AppDbContext _dbContext;

    public MemberRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<UserAccount?> FindUserByIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        _dbContext.UserAccounts.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<IReadOnlyList<ShippingAddress>> GetAddressesAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _dbContext.ShippingAddresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<ShippingAddress?> FindAddressAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default) =>
        _dbContext.ShippingAddresses.FirstOrDefaultAsync(a => a.UserId == userId && a.Id == addressId, cancellationToken);

    public async Task AddAddressAsync(ShippingAddress address, CancellationToken cancellationToken = default) =>
        await _dbContext.ShippingAddresses.AddAsync(address, cancellationToken);

    public void RemoveAddress(ShippingAddress address) => _dbContext.ShippingAddresses.Remove(address);

    public async Task<IReadOnlyList<(MemberCoupon MemberCoupon, Coupon Coupon)>> GetMemberCouponsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        List<MemberCoupon> claimed = await _dbContext.MemberCoupons.AsNoTracking()
            .Where(mc => mc.UserId == userId)
            .OrderByDescending(mc => mc.ClaimedAt)
            .ToListAsync(cancellationToken);

        List<Guid> couponIds = claimed.Select(c => c.CouponId).Distinct().ToList();
        Dictionary<Guid, Coupon> coupons = await _dbContext.Coupons.AsNoTracking()
            .Where(c => couponIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        List<(MemberCoupon, Coupon)> results = [];
        foreach (MemberCoupon item in claimed)
        {
            if (coupons.TryGetValue(item.CouponId, out Coupon? coupon))
            {
                results.Add((item, coupon));
            }
        }

        return results;
    }

    public async Task<IReadOnlyList<Product>> GetWishlistProductsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        List<Guid> productIds = await _dbContext.WishlistItems.AsNoTracking()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.CreatedAt)
            .Select(w => w.ProductId)
            .ToListAsync(cancellationToken);

        if (productIds.Count == 0)
        {
            return [];
        }

        return await _dbContext.Products.AsNoTracking()
            .Include(p => p.Variants)
            .AsSplitQuery()
            .Where(p => productIds.Contains(p.Id) && p.IsPublished)
            .ToListAsync(cancellationToken);
    }

    public Task<WishlistItem?> FindWishlistItemAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default) =>
        _dbContext.WishlistItems.FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId, cancellationToken);

    public async Task AddWishlistItemAsync(WishlistItem item, CancellationToken cancellationToken = default) =>
        await _dbContext.WishlistItems.AddAsync(item, cancellationToken);

    public void RemoveWishlistItem(WishlistItem item) => _dbContext.WishlistItems.Remove(item);
}
