using System.Security.Claims;
using EShop.Domain.Common;

namespace EShop.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredUserId(this ClaimsPrincipal principal)
    {
        Guid? userId = principal.TryGetUserId();

        if (!userId.HasValue)
        {
            throw new DomainException(ErrorCodes.Unauthorized, "請先登入會員帳號", 401);
        }

        return userId.Value;
    }

    public static Guid? TryGetUserId(this ClaimsPrincipal principal)
    {
        string? rawId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return Guid.TryParse(rawId, out Guid parsed) ? parsed : null;
    }
}
