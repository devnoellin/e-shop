using System.Text.Json;
using EShop.Application.Common;
using EShop.Domain.Common;

namespace EShop.Api.Middleware;

public sealed partial class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            await WriteErrorAsync(context, ex.HttpStatusCode, ex.Code, ex.Message);
        }
        catch (Exception ex)
        {
            LogUnhandledException(_logger, context.Request.Path.Value ?? string.Empty, context.TraceIdentifier, ex);
            await WriteErrorAsync(context, StatusCodes.Status500InternalServerError, ErrorCodes.InternalError, "伺服器發生內部錯誤");
        }
    }

    private static Task WriteErrorAsync(HttpContext context, int statusCode, string code, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        string payload = JsonSerializer.Serialize(
            ApiResponse<object?>.Fail(code, message, context.TraceIdentifier),
            JsonOptions);

        return context.Response.WriteAsync(payload);
    }

    [LoggerMessage(
        EventId = 5000,
        Level = LogLevel.Error,
        Message = "未預期的系統例外，Path={RequestPath}，TraceId={TraceIdentifier}")]
    private static partial void LogUnhandledException(ILogger logger, string requestPath, string traceIdentifier, Exception exception);
}
