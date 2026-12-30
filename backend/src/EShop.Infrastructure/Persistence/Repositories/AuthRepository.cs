using Microsoft.EntityFrameworkCore;
using EShop.Application.Features.Auth;
using EShop.Domain.Accounts;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence.Repositories;

public sealed class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _dbContext;

    public AuthRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public Task<UserAccount?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        _dbContext.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

    public Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        _dbContext.UserAccounts.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task AddUserAsync(UserAccount account, CancellationToken cancellationToken = default) =>
        await _dbContext.UserAccounts.AddAsync(account, cancellationToken);

    public Task<RefreshToken?> FindRefreshTokenAsync(string token, CancellationToken cancellationToken = default) =>
        _dbContext.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token, cancellationToken);

    public async Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default) =>
        await _dbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);

    public Task<Coupon?> FindWelcomeCouponAsync(CancellationToken cancellationToken = default) =>
        _dbContext.Coupons.FirstOrDefaultAsync(c => c.Code == "WELCOME200", cancellationToken);

    public async Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default) =>
        await _dbContext.MemberCoupons.AddAsync(memberCoupon, cancellationToken);
}
