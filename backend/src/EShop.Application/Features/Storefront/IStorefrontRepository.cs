using EShop.Domain.Catalog;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Storefront;

public interface IStorefrontRepository
{
    Task<IReadOnlyList<MarqueeAnnouncement>> GetActiveMarqueesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HeroBanner>> GetActiveBannersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetFeaturedProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Coupon>> GetActiveCouponsAsync(CancellationToken cancellationToken = default);
    Task<HashSet<Guid>> GetClaimedCouponIdsAsync(Guid userId, CancellationToken cancellationToken = default);
}
