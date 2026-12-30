import type { ProductSummaryDto } from '@/api/apiTypes'

export type {
  CartItemDto,
  CartSummaryDto,
  CouponPreviewDto,
  MemberCouponDto,
  ProductSummaryDto,
  ProductVariantDto,
} from '@/api/apiTypes'
export type { CouponRecommendation, EvaluatedCoupon } from '@/modules/promotion/couponRecommender'

/** 加入購物車所需的商品核心欄位 */
export type CartProductPick = Pick<
  ProductSummaryDto,
  'id' | 'slug' | 'nameZh' | 'nameEn' | 'imageUrl'
>
