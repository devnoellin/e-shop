using System.ComponentModel.DataAnnotations;

namespace EShop.Application.Features.Auth;

public sealed record RegisterRequest(
    [Required(ErrorMessage = "電子信箱為必填"), EmailAddress(ErrorMessage = "電子信箱格式不正確"), StringLength(255)] string Email,
    [Required(ErrorMessage = "會員名稱為必填"), StringLength(40, MinimumLength = 2, ErrorMessage = "會員名稱長度需介於 2 至 40 字元")] string DisplayName,
    [StringLength(32)] string Phone,
    [Required(ErrorMessage = "密碼為必填"), StringLength(128, MinimumLength = 8, ErrorMessage = "密碼長度至少需要 8 個字元")] string Password);

public sealed record LoginRequest(
    [Required(ErrorMessage = "電子信箱為必填"), EmailAddress(ErrorMessage = "電子信箱格式不正確"), StringLength(255)] string Email,
    [Required(ErrorMessage = "密碼為必填"), StringLength(128, MinimumLength = 1)] string Password);

public sealed record AuthUserDto(
    Guid Id,
    string Email,
    string DisplayName,
    string Phone,
    string Role,
    DateTimeOffset CreatedAt);

public sealed record AuthResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    AuthUserDto User);

public sealed record AuthSessionWithCookie(
    AuthResponse Session,
    string RawRefreshToken,
    DateTimeOffset RefreshExpiresAt);

public sealed record SessionStatusDto(bool HasSession);
