using Microsoft.EntityFrameworkCore;
using EShop.Domain.Accounts;
using EShop.Domain.Carts;
using EShop.Domain.Catalog;
using EShop.Domain.Orders;
using EShop.Domain.Promotions;

namespace EShop.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ShippingAddress> ShippingAddresses => Set<ShippingAddress>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<MemberCoupon> MemberCoupons => Set<MemberCoupon>();
    public DbSet<MarqueeAnnouncement> MarqueeAnnouncements => Set<MarqueeAnnouncement>();
    public DbSet<HeroBanner> HeroBanners => Set<HeroBanner>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
