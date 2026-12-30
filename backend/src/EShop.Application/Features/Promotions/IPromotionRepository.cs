using EShop.Domain.Promotions;

namespace EShop.Application.Features.Promotions;

public interface IPromotionRepository
{
    Task<IReadOnlyList<Coupon>> GetActiveCouponsAsync(CancellationToken cancellationToken = default);
    Task<Coupon?> FindByCodeAsync(string normalizedCode, CancellationToken cancellationToken = default);
    Task<MemberCoupon?> FindMemberCouponAsync(Guid userId, Guid couponId, CancellationToken cancellationToken = default);
    Task<HashSet<Guid>> GetClaimedCouponIdsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default);
}
