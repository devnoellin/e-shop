using EShop.Application.Features.Promotions;
using EShop.Application.Ports;
using EShop.Domain.Common;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.AdminPromotions;

public sealed class AdminPromotionsService
{
    private readonly IAdminPromotionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public AdminPromotionsService(
        IAdminPromotionRepository repository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<CouponDto>> GetCouponsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Coupon> coupons = await _repository.GetAllCouponsAsync(cancellationToken);

        return coupons.Select(c => PromotionMapper.ToDto(c, false)).ToList();
    }

    public async Task<CouponDto> CreateCouponAsync(
        AdminCreateCouponRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<DiscountType>(request.DiscountType, true, out DiscountType discountType))
        {
            throw new DomainException(ErrorCodes.ValidationError, "無效的折扣類型", 400);
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();
        Coupon coupon = Coupon.Create(
            request.Code,
            request.TitleZh,
            request.TitleEn,
            request.DescriptionZh,
            request.DescriptionEn,
            discountType,
            request.DiscountValue,
            request.MinOrderAmount,
            request.MaxDiscountAmount,
            request.TotalLimit,
            now,
            now.AddDays(Math.Max(1, request.ValidDays)));

        await _repository.AddCouponAsync(coupon, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return PromotionMapper.ToDto(coupon, false);
    }

    public async Task<CouponDto> UpdateCouponAsync(
        Guid id,
        AdminUpdateCouponRequest request,
        CancellationToken cancellationToken = default)
    {
        Coupon coupon = await _repository.FindCouponAsync(id, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到指定優惠券", 404);

        coupon.UpdateRule(request.TitleZh, request.TitleEn, request.IsActive, request.TotalLimit);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return PromotionMapper.ToDto(coupon, false);
    }
}
