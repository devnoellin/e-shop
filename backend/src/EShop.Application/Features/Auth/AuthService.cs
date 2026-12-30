using System.Security.Cryptography;
using System.Text;
using EShop.Application.Ports;
using EShop.Domain.Accounts;
using EShop.Domain.Common;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Auth;

public sealed class AuthService
{
    private const int RefreshTokenDays = 14;
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public AuthService(
        IAuthRepository authRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<AuthSessionWithCookie> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
        {
            throw new DomainException(ErrorCodes.ValidationError, "密碼長度至少需要 8 個字元", 400);
        }

        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        UserAccount? existing = await _authRepository.FindByEmailAsync(normalizedEmail, cancellationToken);

        if (existing is not null)
        {
            throw new DomainException(ErrorCodes.AccountEmailExists, "此電子信箱已被註冊", 409);
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        string passwordHash = _passwordHasher.HashPassword(request.Password);
        UserAccount account = UserAccount.Create(normalizedEmail, request.DisplayName, request.Phone, passwordHash, UserRole.Member, now);

        await _authRepository.AddUserAsync(account, cancellationToken);

        Coupon? welcomeCoupon = await _authRepository.FindWelcomeCouponAsync(cancellationToken);

        if (welcomeCoupon is not null && welcomeCoupon.IsActive && welcomeCoupon.ClaimedCount < welcomeCoupon.TotalLimit)
        {
            welcomeCoupon.ReserveClaim(now);
            await _authRepository.AddMemberCouponAsync(MemberCoupon.Create(account.Id, welcomeCoupon.Id, now), cancellationToken);
        }

        return await IssueTokenPairAsync(account, cancellationToken);
    }

    public async Task<AuthSessionWithCookie> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        UserAccount? account = await _authRepository.FindByEmailAsync(normalizedEmail, cancellationToken);

        if (account is null || !_passwordHasher.VerifyPassword(request.Password, account.PasswordHash))
        {
            throw new DomainException(ErrorCodes.InvalidCredentials, "電子信箱或密碼不正確", 401);
        }

        if (!account.IsActive)
        {
            throw new DomainException(ErrorCodes.AccountDisabled, "此帳號目前已被停用，請聯繫客服", 403);
        }

        return await IssueTokenPairAsync(account, cancellationToken);
    }

    public async Task<AuthSessionWithCookie> RefreshAsync(
        string rawRefreshToken,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            throw new DomainException(ErrorCodes.Unauthorized, "登入憑證已失效，請重新登入", 401);
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        string tokenHash = HashRefreshToken(rawRefreshToken);
        RefreshToken? existingToken = await _authRepository.FindRefreshTokenAsync(tokenHash, cancellationToken);

        if (existingToken is null || !existingToken.IsActive(now))
        {
            throw new DomainException(ErrorCodes.Unauthorized, "登入憑證已失效，請重新登入", 401);
        }

        UserAccount? account = await _authRepository.FindByIdAsync(existingToken.UserId, cancellationToken);

        if (account is null || !account.IsActive)
        {
            throw new DomainException(ErrorCodes.Unauthorized, "會員帳號無效或已停用", 401);
        }

        existingToken.Revoke(now);

        return await IssueTokenPairAsync(account, cancellationToken);
    }

    public async Task LogoutAsync(string? rawRefreshToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            return;
        }

        string tokenHash = HashRefreshToken(rawRefreshToken);
        RefreshToken? existingToken = await _authRepository.FindRefreshTokenAsync(tokenHash, cancellationToken);

        if (existingToken is null)
        {
            return;
        }

        existingToken.Revoke(_timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<AuthUserDto> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        UserAccount? account = await _authRepository.FindByIdAsync(userId, cancellationToken);

        if (account is null)
        {
            throw new DomainException(ErrorCodes.NotFound, "找不到會員帳號", 404);
        }

        return MapUser(account);
    }

    private async Task<AuthSessionWithCookie> IssueTokenPairAsync(UserAccount account, CancellationToken cancellationToken)
    {
        DateTimeOffset now = _timeProvider.GetUtcNow();
        (string accessToken, DateTimeOffset expiresAt) = _jwtTokenGenerator.GenerateAccessToken(account);
        string rawRefreshToken = _jwtTokenGenerator.GenerateRefreshToken();
        DateTimeOffset refreshExpiresAt = now.AddDays(RefreshTokenDays);
        string tokenHash = HashRefreshToken(rawRefreshToken);
        RefreshToken refreshToken = RefreshToken.Create(account.Id, tokenHash, refreshExpiresAt, now);

        await _authRepository.AddRefreshTokenAsync(refreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        AuthResponse session = new(accessToken, expiresAt, MapUser(account));

        return new AuthSessionWithCookie(session, rawRefreshToken, refreshExpiresAt);
    }

    private static string HashRefreshToken(string rawToken)
    {
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));

        return Convert.ToHexString(hashBytes);
    }

    private static AuthUserDto MapUser(UserAccount account) =>
        new(account.Id, account.Email, account.DisplayName, account.Phone, account.Role.ToString(), account.CreatedAt);
}
