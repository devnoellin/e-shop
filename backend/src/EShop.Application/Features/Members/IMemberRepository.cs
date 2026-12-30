using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Members;

public interface IMemberRepository
{
    Task<UserAccount?> FindUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ShippingAddress>> GetAddressesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ShippingAddress?> FindAddressAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
    Task AddAddressAsync(ShippingAddress address, CancellationToken cancellationToken = default);
    void RemoveAddress(ShippingAddress address);
    Task<IReadOnlyList<(MemberCoupon MemberCoupon, Coupon Coupon)>> GetMemberCouponsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetWishlistProductsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<WishlistItem?> FindWishlistItemAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task AddWishlistItemAsync(WishlistItem item, CancellationToken cancellationToken = default);
    void RemoveWishlistItem(WishlistItem item);
}
