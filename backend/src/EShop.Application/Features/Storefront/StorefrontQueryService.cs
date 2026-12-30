using EShop.Application.Features.Catalog;
using EShop.Application.Features.Promotions;
using EShop.Domain.Catalog;
using EShop.Domain.Promotions;

namespace EShop.Application.Features.Storefront;

public sealed class StorefrontQueryService
{
    private readonly IStorefrontRepository _repository;

    public StorefrontQueryService(IStorefrontRepository repository) => _repository = repository;

    public async Task<StorefrontHomeDto> GetHomeAsync(Guid? currentUserId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<MarqueeAnnouncement> marquees = await _repository.GetActiveMarqueesAsync(cancellationToken);
        IReadOnlyList<HeroBanner> banners = await _repository.GetActiveBannersAsync(cancellationToken);
        IReadOnlyList<Category> categories = await _repository.GetCategoriesAsync(cancellationToken);
        IReadOnlyList<Product> products = await _repository.GetFeaturedProductsAsync(cancellationToken);
        IReadOnlyList<Coupon> coupons = await _repository.GetActiveCouponsAsync(cancellationToken);
        HashSet<Guid> claimedIds = currentUserId.HasValue
            ? await _repository.GetClaimedCouponIdsAsync(currentUserId.Value, cancellationToken)
            : [];

        return new StorefrontHomeDto(
            marquees.Select(m => new MarqueeDto(m.Id, m.TextZh, m.TextEn, m.LinkUrl, m.SortOrder, m.IsActive)).ToList(),
            banners.Select(b => new HeroBannerDto(b.Id, b.TitleZh, b.TitleEn, b.SubtitleZh, b.SubtitleEn, b.CtaLabelZh, b.CtaLabelEn, b.CtaLink, b.ImageUrl, b.SortOrder, b.IsActive)).ToList(),
            categories.Select(c => new CategoryDto(c.Slug, c.NameZh, c.NameEn, c.SortOrder)).ToList(),
            products.Select(CatalogMapper.ToSummary).ToList(),
            coupons.Take(3).Select(c => PromotionMapper.ToDto(c, claimedIds.Contains(c.Id))).ToList());
    }
}
