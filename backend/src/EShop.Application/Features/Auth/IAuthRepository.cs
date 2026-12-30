using EShop.Domain.Accounts;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Auth;

public interface IAuthRepository
{
    Task<UserAccount?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddUserAsync(UserAccount account, CancellationToken cancellationToken = default);
    Task<RefreshToken?> FindRefreshTokenAsync(string token, CancellationToken cancellationToken = default);
    Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task<Coupon?> FindWelcomeCouponAsync(CancellationToken cancellationToken = default);
    Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default);
}
