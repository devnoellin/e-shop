using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EShop.Application.Features.AdminContent;
using EShop.Application.Features.AdminMembers;
using EShop.Application.Features.AdminOrders;
using EShop.Application.Features.AdminOverview;
using EShop.Application.Features.AdminProducts;
using EShop.Application.Features.AdminPromotions;
using EShop.Application.Features.Auth;
using EShop.Application.Features.Carts;
using EShop.Application.Features.Catalog;
using EShop.Application.Features.Members;
using EShop.Application.Features.Orders;
using EShop.Application.Features.Promotions;
using EShop.Application.Features.Storefront;
using EShop.Application.Ports;
using EShop.Infrastructure.Persistence;
using EShop.Infrastructure.Persistence.Repositories;
using EShop.Infrastructure.Security;
using EShop.Infrastructure.Seeding;

namespace EShop.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        string? configuredConnection = configuration.GetConnectionString("DefaultConnection");
        string connectionString = !string.IsNullOrWhiteSpace(configuredConnection)
            ? configuredConnection
            : "Host=localhost;Port=5434;Database=e_shop;Username=eshop;Password=eshop_dev_password";

        services.AddDbContextPool<AppDbContext>(options => options.UseNpgsql(connectionString));
        IConfigurationSection jwtSection = configuration.GetSection(JwtSettings.SectionName);

        services.Configure<JwtSettings>(options =>
        {
            if (!string.IsNullOrWhiteSpace(jwtSection["SecretKey"]))
            {
                options.SecretKey = jwtSection["SecretKey"]!;
            }
            if (!string.IsNullOrWhiteSpace(jwtSection["Issuer"]))
            {
                options.Issuer = jwtSection["Issuer"]!;
            }
            if (!string.IsNullOrWhiteSpace(jwtSection["Audience"]))
            {
                options.Audience = jwtSection["Audience"]!;
            }
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDatabaseHealthChecker, DatabaseHealthChecker>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IStorefrontRepository, StorefrontRepository>();
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IAdminOverviewRepository, AdminOverviewRepository>();
        services.AddScoped<IAdminMemberRepository, AdminMemberRepository>();
        services.AddScoped<IAdminProductRepository, AdminProductRepository>();
        services.AddScoped<IAdminPromotionRepository, AdminPromotionRepository>();
        services.AddScoped<IAdminOrderRepository, AdminOrderRepository>();
        services.AddScoped<IAdminContentRepository, AdminContentRepository>();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<DatabaseInitializer>();

        return services;
    }
}
