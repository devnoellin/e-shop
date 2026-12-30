using System.Text.RegularExpressions;
using Microsoft.Extensions.Primitives;

namespace EShop.Api.Middleware;

public sealed partial class CorrelationIdMiddleware
{
    private const string CorrelationIdHeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string correlationId = ResolveCorrelationId(context.Request.Headers);

        context.TraceIdentifier = correlationId;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[CorrelationIdHeaderName] = correlationId;

            return Task.CompletedTask;
        });

        Dictionary<string, object> scopeState = new()
        {
            ["CorrelationId"] = correlationId
        };

        using (_logger.BeginScope(scopeState))
        {
            await _next(context);
        }
    }

    private static string ResolveCorrelationId(IHeaderDictionary headers)
    {
        if (headers.TryGetValue(CorrelationIdHeaderName, out StringValues headerValues))
        {
            string? candidate = headerValues.FirstOrDefault()?.Trim();

            if (!string.IsNullOrEmpty(candidate) && ValidCorrelationIdRegex().IsMatch(candidate))
            {
                return candidate;
            }
        }

        return Guid.NewGuid().ToString("N");
    }

    [GeneratedRegex("^[A-Za-z0-9_-]{1,64}$")]
    private static partial Regex ValidCorrelationIdRegex();
}
