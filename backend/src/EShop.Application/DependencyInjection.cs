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

namespace EShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<StorefrontQueryService>();
        services.AddScoped<CatalogService>();
        services.AddScoped<CartService>();
        services.AddScoped<PromotionService>();
        services.AddScoped<CheckoutCoordinator>();
        services.AddScoped<OrderQueryService>();
        services.AddScoped<MemberService>();
        services.AddScoped<AdminOverviewService>();
        services.AddScoped<AdminMembersService>();
        services.AddScoped<AdminProductsService>();
        services.AddScoped<AdminPromotionsService>();
        services.AddScoped<AdminOrdersService>();
        services.AddScoped<AdminContentService>();

        return services;
    }
}
