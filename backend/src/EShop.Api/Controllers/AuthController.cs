using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using EShop.Api.Extensions;
using EShop.Application.Common;
using EShop.Application.Features.Auth;
using EShop.Domain.Common;

namespace EShop.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private const string RefreshCookieName = "eshop_rt";
    private const string RefreshCookiePath = "/api/v1/auth";

    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("session-status")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<SessionStatusDto>> SessionStatus()
    {
        bool hasSession = !string.IsNullOrWhiteSpace(Request.Cookies[RefreshCookieName]);

        return Ok(ApiResponse<SessionStatusDto>.Ok(new SessionStatusDto(hasSession), HttpContext.TraceIdentifier));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        AuthSessionWithCookie result = await _authService.RegisterAsync(request, cancellationToken);

        WriteRefreshCookie(result.RawRefreshToken, result.RefreshExpiresAt);

        return Ok(ApiResponse<AuthResponse>.Ok(result.Session, HttpContext.TraceIdentifier));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        AuthSessionWithCookie result = await _authService.LoginAsync(request, cancellationToken);

        WriteRefreshCookie(result.RawRefreshToken, result.RefreshExpiresAt);

        return Ok(ApiResponse<AuthResponse>.Ok(result.Session, HttpContext.TraceIdentifier));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Refresh(CancellationToken cancellationToken)
    {
        string rawRefreshToken = Request.Cookies[RefreshCookieName] ?? string.Empty;

        try
        {
            AuthSessionWithCookie result = await _authService.RefreshAsync(rawRefreshToken, cancellationToken);

            WriteRefreshCookie(result.RawRefreshToken, result.RefreshExpiresAt);

            return Ok(ApiResponse<AuthResponse>.Ok(result.Session, HttpContext.TraceIdentifier));
        }
        catch (DomainException)
        {
            ClearRefreshCookie();
            throw;
        }
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<bool>>> Logout(CancellationToken cancellationToken)
    {
        string? rawRefreshToken = Request.Cookies[RefreshCookieName];

        await _authService.LogoutAsync(rawRefreshToken, cancellationToken);
        ClearRefreshCookie();

        return Ok(ApiResponse<bool>.Ok(true, HttpContext.TraceIdentifier));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<AuthUserDto>>> Me(CancellationToken cancellationToken)
    {
        AuthUserDto result = await _authService.GetCurrentUserAsync(User.GetRequiredUserId(), cancellationToken);

        return Ok(ApiResponse<AuthUserDto>.Ok(result, HttpContext.TraceIdentifier));
    }

    private void WriteRefreshCookie(string rawRefreshToken, DateTimeOffset expiresAt)
    {
        Response.Cookies.Append(RefreshCookieName, rawRefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = RefreshCookiePath,
            Expires = expiresAt
        });
    }

    private void ClearRefreshCookie()
    {
        Response.Cookies.Delete(RefreshCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = RefreshCookiePath
        });
    }
}
