using EShop.Domain.Promotions;

namespace EShop.Application.Features.AdminPromotions;

public interface IAdminPromotionRepository
{
    Task<IReadOnlyList<Coupon>> GetAllCouponsAsync(CancellationToken cancellationToken = default);
    Task<Coupon?> FindCouponAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddCouponAsync(Coupon coupon, CancellationToken cancellationToken = default);
}
