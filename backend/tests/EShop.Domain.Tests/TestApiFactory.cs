using EShop.Application.Features.Auth;
using EShop.Application.Features.Catalog;
using EShop.Application.Features.Members;
using EShop.Application.Ports;
using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Promotions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EShop.Domain.Tests;

public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    private const string TestJwtSecretKey = "integration-test-jwt-signing-key-e-shop-2026-32bytes-ok!";
    private const string TestJwtIssuer = "EShop.Api";
    private const string TestJwtAudience = "EShop.Client";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:SecretKey", TestJwtSecretKey);
        builder.UseSetting("Jwt:Issuer", TestJwtIssuer);
        builder.UseSetting("Jwt:Audience", TestJwtAudience);

        builder.ConfigureAppConfiguration((_, configBuilder) =>
        {
            Dictionary<string, string?> overrides = new()
            {
                ["Jwt:SecretKey"] = TestJwtSecretKey,
                ["Jwt:Issuer"] = TestJwtIssuer,
                ["Jwt:Audience"] = TestJwtAudience
            };

            configBuilder.AddInMemoryCollection(overrides);
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDatabaseHealthChecker>();
            services.RemoveAll<IUnitOfWork>();
            services.RemoveAll<IAuthRepository>();
            services.RemoveAll<IMemberRepository>();
            services.RemoveAll<ICatalogRepository>();

            InMemoryShopStore store = new();

            services.AddSingleton<IDatabaseHealthChecker>(store);
            services.AddSingleton<IUnitOfWork>(store);
            services.AddSingleton<IAuthRepository>(store);
            services.AddSingleton<IMemberRepository>(store);
            services.AddSingleton<ICatalogRepository>(store);
        });
    }

    private sealed class InMemoryShopStore : IDatabaseHealthChecker, IUnitOfWork, IAuthRepository, IMemberRepository, ICatalogRepository
    {
        private readonly object _syncRoot = new();
        private readonly List<UserAccount> _users = [];
        private readonly List<RefreshToken> _refreshTokens = [];
        private readonly List<ShippingAddress> _addresses = [];
        private readonly List<MemberCoupon> _memberCoupons = [];
        private readonly List<WishlistItem> _wishlistItems = [];
        private readonly List<Category> _categories = [];
        private readonly List<Product> _products = [];

        public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(true);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(1);
        }

        public Task<TResult> ExecuteInTransactionAsync<TResult>(
            Func<CancellationToken, Task<TResult>> action,
            CancellationToken cancellationToken = default)
        {
            return action(cancellationToken);
        }

        public Task<UserAccount?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                UserAccount? matched = _users.FirstOrDefault(
                    user => string.Equals(user.Email, normalizedEmail, StringComparison.Ordinal));

                return Task.FromResult(matched);
            }
        }

        public Task<UserAccount?> FindByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                UserAccount? matched = _users.FirstOrDefault(user => user.Id == userId);

                return Task.FromResult(matched);
            }
        }

        public Task AddUserAsync(UserAccount account, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                _users.Add(account);
            }

            return Task.CompletedTask;
        }

        public Task<RefreshToken?> FindRefreshTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                RefreshToken? matched = _refreshTokens.FirstOrDefault(
                    refreshToken => string.Equals(refreshToken.Token, token, StringComparison.Ordinal));

                return Task.FromResult(matched);
            }
        }

        public Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                _refreshTokens.Add(refreshToken);
            }

            return Task.CompletedTask;
        }

        public Task<Coupon?> FindWelcomeCouponAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult<Coupon?>(null);
        }

        public Task AddMemberCouponAsync(MemberCoupon memberCoupon, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                _memberCoupons.Add(memberCoupon);
            }

            return Task.CompletedTask;
        }

        public Task<UserAccount?> FindUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return FindByIdAsync(userId, cancellationToken);
        }

        public Task<IReadOnlyList<ShippingAddress>> GetAddressesAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                IReadOnlyList<ShippingAddress> result = _addresses.Where(address => address.UserId == userId).ToList();

                return Task.FromResult(result);
            }
        }

        public Task<ShippingAddress?> FindAddressAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                ShippingAddress? matched = _addresses.FirstOrDefault(
                    address => address.UserId == userId && address.Id == addressId);

                return Task.FromResult(matched);
            }
        }

        public Task AddAddressAsync(ShippingAddress address, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                _addresses.Add(address);
            }

            return Task.CompletedTask;
        }

        public void RemoveAddress(ShippingAddress address)
        {
            lock (_syncRoot)
            {
                _addresses.Remove(address);
            }
        }

        public Task<IReadOnlyList<(MemberCoupon MemberCoupon, Coupon Coupon)>> GetMemberCouponsAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<(MemberCoupon MemberCoupon, Coupon Coupon)> empty = [];

            return Task.FromResult(empty);
        }

        public Task<IReadOnlyList<Product>> GetWishlistProductsAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Product> empty = [];

            return Task.FromResult(empty);
        }

        public Task<WishlistItem?> FindWishlistItemAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                WishlistItem? matched = _wishlistItems.FirstOrDefault(
                    item => item.UserId == userId && item.ProductId == productId);

                return Task.FromResult(matched);
            }
        }

        public Task AddWishlistItemAsync(WishlistItem item, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                _wishlistItems.Add(item);
            }

            return Task.CompletedTask;
        }

        public void RemoveWishlistItem(WishlistItem item)
        {
            lock (_syncRoot)
            {
                _wishlistItems.Remove(item);
            }
        }

        public Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                IReadOnlyList<Category> result = _categories.ToList();

                return Task.FromResult(result);
            }
        }

        public Task<IReadOnlyList<Product>> QueryPublishedProductsAsync(
            ProductListQuery query,
            CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                IReadOnlyList<Product> result = _products.Where(product => product.IsPublished).ToList();

                return Task.FromResult(result);
            }
        }

        public Task<Product?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default)
        {
            lock (_syncRoot)
            {
                Product? matched = _products.FirstOrDefault(
                    product => string.Equals(product.Slug, slug, StringComparison.OrdinalIgnoreCase));

                return Task.FromResult(matched);
            }
        }

        public Task<IReadOnlyList<Product>> GetRelatedProductsAsync(
            string categorySlug,
            Guid excludeProductId,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Product> empty = [];

            return Task.FromResult(empty);
        }
    }
}
