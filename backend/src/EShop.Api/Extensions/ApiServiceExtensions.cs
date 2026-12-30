using System.IO.Compression;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using EShop.Api.Middleware;
using EShop.Application.Common;
using EShop.Domain.Common;
using EShop.Infrastructure.Security;
using EShop.Infrastructure.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

namespace EShop.Api.Extensions;

public static class ApiServiceExtensions
{
    private const string ClientCorsPolicyName = "ClientPolicy";
    private const string AuthRateLimitPolicyName = "auth";
    private const string CheckoutRateLimitPolicyName = "checkout";
    private const string StorefrontCachePolicyName = "PublicStorefront";
    private const string CatalogCachePolicyName = "PublicCatalog";
    private const int MinimumSecretByteLength = 32;
    private const long MaxRequestBodyBytes = 1_048_576;

    private static readonly string[] DefaultAllowedOrigins =
    [
        "http://localhost:5173",
        "http://localhost:8089"
    ];

    private static readonly string[] AllowedCorsMethods =
    [
        "GET",
        "POST",
        "PUT",
        "PATCH",
        "DELETE",
        "OPTIONS"
    ];

    private static readonly string[] AllowedCorsHeaders =
    [
        "Authorization",
        "Content-Type",
        "Idempotency-Key",
        "X-Idempotency-Key",
        "X-Correlation-Id",
        "X-Requested-With"
    ];

    public static WebApplicationBuilder AddShopWebHostHardening(this WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.AddServerHeader = false;
            options.Limits.MaxRequestBodySize = MaxRequestBodyBytes;
        });

        return builder;
    }

    public static IServiceCollection AddShopApiBehavior(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = actionContext =>
            {
                string firstError = actionContext.ModelState.Values
                    .SelectMany(entry => entry.Errors)
                    .Select(error => error.ErrorMessage)
                    .FirstOrDefault(message => !string.IsNullOrWhiteSpace(message))
                    ?? "請求參數格式不正確";

                ApiResponse<object?> payload = ApiResponse<object?>.Fail(
                    ErrorCodes.ValidationError,
                    firstError,
                    actionContext.HttpContext.TraceIdentifier);

                return new BadRequestObjectResult(payload);
            };
        });

        return services;
    }

    public static IServiceCollection AddShopResponseCompression(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        services.Configure<BrotliCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        services.Configure<GzipCompressionProviderOptions>(options =>
        {
            options.Level = CompressionLevel.Fastest;
        });

        return services;
    }

    public static IServiceCollection AddShopOutputCache(this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            options.AddPolicy(
                StorefrontCachePolicyName,
                policy => policy.Expire(TimeSpan.FromSeconds(10)).Tag("storefront"));
            options.AddPolicy(
                CatalogCachePolicyName,
                policy => policy.Expire(TimeSpan.FromSeconds(10)).Tag("catalog"));
        });

        return services;
    }

    public static IServiceCollection AddShopRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "local",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 200,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

            options.AddPolicy(AuthRateLimitPolicyName, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "local",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 20,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));

            options.AddPolicy(CheckoutRateLimitPolicyName, context =>
            {
                string partitionKey = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? context.Connection.RemoteIpAddress?.ToString()
                    ?? "local";

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: partitionKey,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 15,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    });
            });
        });

        return services;
    }

    public static IServiceCollection AddShopAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        JwtSettings jwtSettings = ResolveAndValidateJwtSettings(configuration, environment);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromSeconds(10),
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
                };
            });

        services.AddAuthorization();

        return services;
    }

    public static IServiceCollection AddShopCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string[] allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? DefaultAllowedOrigins;

        services.AddCors(options =>
        {
            options.AddPolicy(ClientCorsPolicyName, policy =>
                policy.WithOrigins(allowedOrigins)
                    .WithMethods(AllowedCorsMethods)
                    .WithHeaders(AllowedCorsHeaders)
                    .AllowCredentials());
        });

        return services;
    }

    public static async Task InitializeShopDatabaseAsync(this WebApplication app)
    {
        if (app.Environment.IsEnvironment("Testing"))
        {
            return;
        }

        using IServiceScope scope = app.Services.CreateScope();
        DatabaseInitializer initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        bool shouldSeedDevAccounts = app.Environment.IsDevelopment()
            || string.Equals(app.Configuration["SEED_DEV_ACCOUNTS"], "true", StringComparison.OrdinalIgnoreCase);

        await initializer.InitializeAsync(shouldSeedDevAccounts);
    }

    public static WebApplication UseShopPipeline(this WebApplication app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();
        app.UseMiddleware<SecurityHeadersMiddleware>();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseResponseCompression();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options => options.Title = "E-Shop API");
        }

        app.UseRouting();
        app.UseCors(ClientCorsPolicyName);
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();
        app.UseOutputCache();
        app.MapControllers();

        return app;
    }

    private static JwtSettings ResolveAndValidateJwtSettings(
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        JwtSettings jwtSettings = configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
            ?? new JwtSettings();
        string defaultDevSecret = new JwtSettings().SecretKey;

        if (!environment.IsDevelopment())
        {
            bool isInvalidSecret = string.IsNullOrWhiteSpace(jwtSettings.SecretKey)
                || jwtSettings.SecretKey == defaultDevSecret
                || jwtSettings.SecretKey.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase)
                || Encoding.UTF8.GetByteCount(jwtSettings.SecretKey) < MinimumSecretByteLength;

            if (isInvalidSecret)
            {
                throw new InvalidOperationException(
                    "正式環境啟動失敗：必須透過環境變數 Jwt__SecretKey 提供至少 32 位元組的專屬簽章密鑰。");
            }
        }

        if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
        {
            jwtSettings.SecretKey = defaultDevSecret;
        }

        return jwtSettings;
    }
}
