using Microsoft.EntityFrameworkCore;
using EShop.Application.Ports;
using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Promotions;
using EShop.Infrastructure.Persistence;

namespace EShop.Infrastructure.Seeding;

public sealed class DatabaseInitializer
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TimeProvider _timeProvider;

    public DatabaseInitializer(AppDbContext dbContext, IPasswordHasher passwordHasher, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _timeProvider = timeProvider;
    }

    public async Task InitializeAsync(bool shouldSeedDevAccounts = false, CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        if (shouldSeedDevAccounts)
        {
            await SeedAccountsAsync(cancellationToken);
        }

        await SeedCategoriesAndProductsAsync(cancellationToken);
        await SeedStorefrontContentAsync(cancellationToken);
        await SeedCouponsAsync(cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedAccountsAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.UserAccounts.AnyAsync(cancellationToken))
        {
            return;
        }

        string? adminPassword = Environment.GetEnvironmentVariable("DEV_SEED_ADMIN_PASSWORD");
        string? memberPassword = Environment.GetEnvironmentVariable("DEV_SEED_MEMBER_PASSWORD");

        if (string.IsNullOrWhiteSpace(adminPassword) || string.IsNullOrWhiteSpace(memberPassword))
        {
            return;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        UserAccount admin = UserAccount.Create(
            "admin@example.com",
            "系統管理員",
            "0900-000-001",
            _passwordHasher.HashPassword(adminPassword),
            UserRole.Admin,
            now);

        UserAccount member = UserAccount.Create(
            "member@example.com",
            "範例會員",
            "0900-000-002",
            _passwordHasher.HashPassword(memberPassword),
            UserRole.Member,
            now);

        _dbContext.UserAccounts.AddRange(admin, member);
        _dbContext.ShippingAddresses.Add(
            ShippingAddress.Create(member.Id, "範例會員", "0900-000-002", "台北市", "106", "大安區範例路一段 100 號 6 樓", true, now));
    }

    private async Task SeedCategoriesAndProductsAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        Category[] categories =
        [
            Category.Create("kitchen", "餐廚器物", "Kitchen", 1),
            Category.Create("living", "起居織品", "Living", 2),
            Category.Create("storage", "秩序收納", "Storage", 3),
            Category.Create("desk", "書桌文具", "Desk", 4),
            Category.Create("aroma", "香氛保養", "Aroma", 5)
        ];

        _dbContext.Categories.AddRange(categories);

        Product[] products = SeedProductCatalog.BuildAll();

        _dbContext.Products.AddRange(products);
    }

    private async Task SeedStorefrontContentAsync(CancellationToken cancellationToken)
    {
        if (!await _dbContext.MarqueeAnnouncements.AnyAsync(cancellationToken))
        {
            _dbContext.MarqueeAnnouncements.AddRange(
                MarqueeAnnouncement.Create("季節優惠活動・起居織品與香氛限定 88 折", "SEASONAL COUPON EVENT · 12% OFF LINEN & HOME", "/offers", 1),
                MarqueeAnnouncement.Create("全館單筆滿 NT$ 1,500 享免運優惠", "COMPLIMENTARY DELIVERY OVER NT$ 1,500", "/shop", 2),
                MarqueeAnnouncement.Create("新會員註冊即贈 NT$ 200 首購專屬折抵券", "NEW MEMBERS RECEIVE NT$ 200 WELCOME VOUCHER", "/register", 3)
            );
        }

        if (!await _dbContext.HeroBanners.AnyAsync(cancellationToken))
        {
            _dbContext.HeroBanners.AddRange(
                HeroBanner.Create(
                    "柔和起居，純粹日常", "Soft Living, Simply Made",
                    "以未漂白亞麻與天然香氛，為靜謐且有意識的居家空間帶來餘裕。", "Thoughtfully crafted everyday essentials for a quiet, intentional home.",
                    "立即探索", "EXPLORE NOW", "/shop?category=living", "/images/hero/kv-linen-living.jpg", 1),
                HeroBanner.Create(
                    "晨光木質，生活器物", "Quiet Everyday Objects",
                    "從手感粗陶杯到天然白橡木托盤，讓每個早晨的茶飲時刻更顯從容。", "Warm white oak and tactile stoneware proportioned for daily rituals.",
                    "瀏覽餐廚器物", "SHOP KITCHEN", "/shop?category=kitchen", "/images/hero/kv-morning-oak.jpg", 2),
                HeroBanner.Create(
                    "秩序收納，書桌風景", "Order in Every Detail",
                    "模組化霧面收納盒與極簡鋁合金檯燈，梳理清晰專注的工作節奏。", "Modular frosted trays and calm desk tools built for focused living.",
                    "探索秩序收納", "SHOP STORAGE", "/shop?category=storage", "/images/hero/kv-modular-desk.jpg", 3)
            );
        }
    }

    private async Task SeedCouponsAsync(CancellationToken cancellationToken)
    {
        if (await _dbContext.Coupons.AnyAsync(cancellationToken))
        {
            return;
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();

        _dbContext.Coupons.AddRange(
            Coupon.Create("WELCOME200", "新客首購折抵 NT$ 200", "Welcome Gift NT$ 200 Off", "全館單筆消費滿 NT$ 1,200 即可現折 NT$ 200", "Save NT$ 200 on orders over NT$ 1,200", DiscountType.FixedAmount, 200m, 1200m, null, 500, now.AddDays(-7), now.AddDays(180)),
            Coupon.Create("LINEN12", "起居生活季 88 折優惠券", "Seasonal Living 12% Off", "全館滿 NT$ 1,000 享 88 折，單筆最高折抵 NT$ 450", "12% off orders over NT$ 1,000 (max NT$ 450)", DiscountType.Percentage, 12m, 1000m, 450m, 300, now.AddDays(-7), now.AddDays(90)),
            Coupon.Create("FREESHIP699", "會員專屬滿 NT$ 699 免運券", "Free Shipping Over NT$ 699", "單筆商品小計達 NT$ 699 即享宅配免運費", "Complimentary delivery on orders over NT$ 699", DiscountType.FreeShipping, 0m, 699m, null, 1000, now.AddDays(-7), now.AddDays(120)),
            Coupon.Create("QUIET350", "滿額策展折抵 NT$ 350", "Curated Home NT$ 350 Off", "單筆消費滿 NT$ 2,500 現折 NT$ 350", "Save NT$ 350 on orders over NT$ 2,500", DiscountType.FixedAmount, 350m, 2500m, null, 200, now.AddDays(-7), now.AddDays(120))
        );
    }
}
