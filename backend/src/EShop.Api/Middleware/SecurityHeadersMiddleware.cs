namespace EShop.Api.Middleware;

public sealed class SecurityHeadersMiddleware
{
    private static readonly PathString[] SensitiveRoutePrefixes =
    [
        new PathString("/api/v1/account"),
        new PathString("/api/v1/auth"),
        new PathString("/api/v1/members"),
        new PathString("/api/v1/orders"),
        new PathString("/api/v1/admin"),
        new PathString("/api/v1/cart")
    ];

    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        IHeaderDictionary headers = context.Response.Headers;
        PathString requestPath = context.Request.Path;

        headers["X-Content-Type-Options"] = "nosniff";
        headers["X-Frame-Options"] = "DENY";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";

        bool isDocsRoute = requestPath.StartsWithSegments("/scalar", StringComparison.OrdinalIgnoreCase)
            || requestPath.StartsWithSegments("/openapi", StringComparison.OrdinalIgnoreCase);

        if (!isDocsRoute)
        {
            headers["Content-Security-Policy"] = "default-src 'none'; frame-ancestors 'none'";
        }

        if (IsSensitiveRoute(requestPath))
        {
            headers["Cache-Control"] = "no-store";
            headers["Pragma"] = "no-cache";
        }

        return _next(context);
    }

    private static bool IsSensitiveRoute(PathString requestPath)
    {
        foreach (PathString prefix in SensitiveRoutePrefixes)
        {
            if (requestPath.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
