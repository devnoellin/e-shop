using EShop.Application.Features.Carts;
using EShop.Application.Ports;
using EShop.Domain.Common;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Promotions;

public sealed class PromotionService
{
    private readonly IPromotionRepository _promotionRepository;
    private readonly CartService _cartService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;

    public PromotionService(
        IPromotionRepository promotionRepository,
        CartService cartService,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider)
    {
        _promotionRepository = promotionRepository;
        _cartService = cartService;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
    }

    public async Task<IReadOnlyList<CouponDto>> GetPublicCouponsAsync(Guid? userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Coupon> coupons = await _promotionRepository.GetActiveCouponsAsync(cancellationToken);
        HashSet<Guid> claimedIds = userId.HasValue
            ? await _promotionRepository.GetClaimedCouponIdsAsync(userId.Value, cancellationToken)
            : [];

        return coupons.Select(c => PromotionMapper.ToDto(c, claimedIds.Contains(c.Id))).ToList();
    }

    public async Task<CouponDto> ClaimCouponAsync(Guid userId, string code, CancellationToken cancellationToken = default)
    {
        string normalized = code.Trim().ToUpperInvariant();
        Coupon coupon = await _promotionRepository.FindByCodeAsync(normalized, cancellationToken)
            ?? throw new DomainException(ErrorCodes.NotFound, "找不到此優惠券代碼", 404);

        MemberCoupon? existing = await _promotionRepository.FindMemberCouponAsync(userId, coupon.Id, cancellationToken);

        if (existing is not null)
        {
            throw new DomainException(ErrorCodes.CouponAlreadyClaimed, "您已經領取過這張優惠券", 409);
        }

        DateTimeOffset now = _timeProvider.GetUtcNow();

        coupon.ReserveClaim(now);
        await _promotionRepository.AddMemberCouponAsync(MemberCoupon.Create(userId, coupon.Id, now), cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return PromotionMapper.ToDto(coupon, true);
    }

    public async Task<CouponPreviewDto> PreviewDiscountAsync(Guid userId, CouponPreviewRequest request, CancellationToken cancellationToken = default)
    {
        CartSummaryDto cart = await _cartService.GetCartAsync(userId, cancellationToken);

        if (cart.Items.Count == 0)
        {
            throw new DomainException(ErrorCodes.ValidationError, "購物車內沒有商品，無法試算優惠", 400);
        }

        string normalized = request.CouponCode.Trim().ToUpperInvariant();
        Coupon coupon = await _promotionRepository.FindByCodeAsync(normalized, cancellationToken)
            ?? throw new DomainException(ErrorCodes.CouponInvalid, "找不到此優惠碼，請確認輸入是否正確", 404);

        MemberCoupon? claimed = await _promotionRepository.FindMemberCouponAsync(userId, coupon.Id, cancellationToken);

        if (claimed is not null && claimed.IsUsed)
        {
            throw new DomainException(ErrorCodes.CouponInvalid, "此優惠券已經使用過", 409);
        }

        DiscountCalculationResult calc = coupon.CalculateDiscount(cart.Subtotal, cart.EstimatedShippingFee, _timeProvider.GetUtcNow());
        decimal grandTotal = Math.Max(0m, cart.Subtotal - calc.DiscountAmount + calc.FinalShippingFee);

        return new CouponPreviewDto(
            coupon.Code,
            coupon.TitleZh,
            coupon.TitleEn,
            cart.Subtotal,
            calc.DiscountAmount,
            calc.FinalShippingFee,
            grandTotal);
    }
}
