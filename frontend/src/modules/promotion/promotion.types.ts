import type { CouponDto } from '@/api/apiTypes'

export type { CouponDto, CouponPreviewDto, MemberCouponDto } from '@/api/apiTypes'
export type { CouponRecommendation, EvaluatedCoupon } from './couponRecommender'

/** 優惠活動折扣型別 */
export type PromotionDiscountType = CouponDto['discountType']

/** 優惠活動中心畫面狀態 */
export interface PromotionViewState {
  isLoading: boolean
  claimingCode: string | null
}
