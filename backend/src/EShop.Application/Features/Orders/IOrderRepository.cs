using EShop.Domain.Catalog;
using EShop.Domain.Orders;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Orders;

public interface IOrderRepository
{
    Task<Order?> FindByIdempotencyKeyAsync(Guid userId, string idempotencyKey, CancellationToken cancellationToken = default);
    Task<Order?> FindByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductVariant>> LockVariantsForUpdateAsync(IReadOnlyList<Guid> sortedVariantIds, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, Product>> GetProductsByIdsAsync(IEnumerable<Guid> productIds, CancellationToken cancellationToken = default);
    Task<Coupon?> FindCouponByCodeForUpdateAsync(string normalizedCode, CancellationToken cancellationToken = default);
    Task<MemberCoupon?> FindMemberCouponAsync(Guid userId, Guid couponId, CancellationToken cancellationToken = default);
    Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default);
    Task AddOrderAsync(Order order, CancellationToken cancellationToken = default);
}
