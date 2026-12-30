using EShop.Application.Features.Auth;
using EShop.Application.Features.Catalog;
using EShop.Application.Features.Promotions;
using EShop.Application.Ports;
using EShop.Domain.Accounts;
using EShop.Domain.Catalog;
using EShop.Domain.Common;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Members;

public sealed class MemberService
{
    private readonly IMemberRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public MemberService(
        IMemberRepository repository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<AuthUserDto> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        UserAccount user = await _repository.FindUserByIdAsync(userId, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到會員帳號", 404);

        user.UpdateProfile(request.DisplayName, request.Phone, _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthUserDto(user.Id, user.Email, user.DisplayName, user.Phone, user.Role.ToString(), user.CreatedAt);
    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
        {
            throw new DomainException(ErrorCodes.ValidationError, "新密碼長度至少需要 8 個字元", 400);
        }

        UserAccount user = await _repository.FindUserByIdAsync(userId, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到會員帳號", 404);

        if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.PasswordHash))
        {
            throw new DomainException(ErrorCodes.InvalidCredentials, "目前密碼不正確", 400);
        }

        user.ChangePassword(_passwordHasher.HashPassword(request.NewPassword), _timeProvider.GetUtcNow());
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ShippingAddressDto>> GetAddressesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ShippingAddress> addresses = await _repository.GetAddressesAsync(userId, cancellationToken);

        return addresses.Select(MapAddress).ToList();
    }

    public async Task<ShippingAddressDto> AddAddressAsync(Guid userId, CreateAddressRequest request, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ShippingAddress> existing = await _repository.GetAddressesAsync(userId, cancellationToken);
        bool shouldBeDefault = request.IsDefault || existing.Count == 0;

        if (shouldBeDefault)
        {
            foreach (ShippingAddress item in existing)
            {
                item.SetDefault(false);
            }
        }

        ShippingAddress address = ShippingAddress.Create(
            userId, request.RecipientName, request.Phone, request.City, request.PostalCode, request.AddressLine, shouldBeDefault, _timeProvider.GetUtcNow());

        await _repository.AddAddressAsync(address, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapAddress(address);
    }

    public async Task DeleteAddressAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
    {
        ShippingAddress? address = await _repository.FindAddressAsync(userId, addressId, cancellationToken);

        if (address is null)
        {
            return;
        }
        _repository.RemoveAddress(address);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MemberCouponDto>> GetCouponsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<(MemberCoupon MemberCoupon, Coupon Coupon)> pairs = await _repository.GetMemberCouponsAsync(userId, cancellationToken);
        DateTimeOffset now = _timeProvider.GetUtcNow();

        return pairs.Select(p => new MemberCouponDto(
            p.MemberCoupon.Id,
            p.Coupon.Code,
            p.Coupon.TitleZh,
            p.Coupon.TitleEn,
            p.Coupon.DescriptionZh,
            p.Coupon.DescriptionEn,
            p.Coupon.DiscountType.ToString(),
            p.Coupon.DiscountValue,
            p.Coupon.MinOrderAmount,
            p.Coupon.MaxDiscountAmount,
            p.Coupon.EndsAt,
            p.MemberCoupon.IsUsed,
            !p.MemberCoupon.IsUsed && (now > p.Coupon.EndsAt || !p.Coupon.IsActive),
            p.MemberCoupon.OrderNumber)).ToList();
    }

    public async Task<IReadOnlyList<ProductSummaryDto>> GetWishlistAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> products = await _repository.GetWishlistProductsAsync(userId, cancellationToken);

        return products.Select(CatalogMapper.ToSummary).ToList();
    }

    public async Task<WishlistToggleDto> ToggleWishlistAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default)
    {
        WishlistItem? existing = await _repository.FindWishlistItemAsync(userId, productId, cancellationToken);

        if (existing is not null)
        {
            _repository.RemoveWishlistItem(existing);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new WishlistToggleDto(productId, false);
        }

        await _repository.AddWishlistItemAsync(WishlistItem.Create(userId, productId, _timeProvider.GetUtcNow()), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new WishlistToggleDto(productId, true);
    }

    private static ShippingAddressDto MapAddress(ShippingAddress address) =>
        new(address.Id, address.RecipientName, address.Phone, address.City, address.PostalCode, address.AddressLine, address.IsDefault);
}
