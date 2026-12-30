import { describe, expect, it } from 'vitest'
import type { MemberCouponDto } from '@/core/types/commerceTypes'
import { evaluateMemberCoupons } from '@/modules/promotion/couponRecommender'

function buildCoupon(overrides: Partial<MemberCouponDto>): MemberCouponDto {
  return {
    memberCouponId: 'mc-1',
    code: 'WELCOME100',
    titleZh: '新客滿額折抵',
    titleEn: 'Welcome Discount',
    descriptionZh: '全館滿額即可使用',
    descriptionEn: 'Applicable on orders above threshold',
    discountType: 'FixedAmount',
    discountValue: 100,
    minOrderAmount: 1000,
    maxDiscountAmount: null,
    endsAt: '2027-01-01T00:00:00Z',
    isUsed: false,
    isExpired: false,
    orderNumber: null,
    ...overrides,
  }
}

describe('promotion/couponRecommender', () => {
  it('應過濾已使用與過期優惠券並選出省最多的可用券', () => {
    const coupons: MemberCouponDto[] = [
      buildCoupon({ memberCouponId: 'used', isUsed: true, discountValue: 500 }),
      buildCoupon({ memberCouponId: 'expired', isExpired: true, discountValue: 600 }),
      buildCoupon({
        memberCouponId: 'fixed',
        discountType: 'FixedAmount',
        discountValue: 150,
        minOrderAmount: 1000,
      }),
      buildCoupon({
        memberCouponId: 'pct',
        discountType: 'Percentage',
        discountValue: 15,
        minOrderAmount: 1500,
        maxDiscountAmount: 400,
      }),
      buildCoupon({
        memberCouponId: 'ship',
        discountType: 'FreeShipping',
        discountValue: 0,
        minOrderAmount: 500,
      }),
    ]

    const recommendation = evaluateMemberCoupons(coupons, 2000, 120)

    expect(recommendation.allEvaluated).toHaveLength(3)
    expect(recommendation.bestEligible?.coupon.memberCouponId).toBe('pct')
    expect(recommendation.bestEligible?.estimatedSavings).toBe(300)
    expect(recommendation.nextUnlockable).toBeNull()
  })

  it('百分比折扣超過上限時應正確套用 maxDiscountAmount', () => {
    const coupons: MemberCouponDto[] = [
      buildCoupon({
        memberCouponId: 'pct-cap',
        discountType: 'Percentage',
        discountValue: 20,
        minOrderAmount: 1000,
        maxDiscountAmount: 250,
      }),
    ]

    const recommendation = evaluateMemberCoupons(coupons, 3000, 100)

    expect(recommendation.bestEligible?.estimatedSavings).toBe(250)
  })

  it('未達門檻時應回傳距離門檻最近的 nextUnlockable', () => {
    const coupons: MemberCouponDto[] = [
      buildCoupon({ memberCouponId: 'far', minOrderAmount: 3000, discountValue: 400 }),
      buildCoupon({ memberCouponId: 'near', minOrderAmount: 1200, discountValue: 120 }),
    ]

    const recommendation = evaluateMemberCoupons(coupons, 950, 80)

    expect(recommendation.bestEligible).toBeNull()
    expect(recommendation.nextUnlockable?.coupon.memberCouponId).toBe('near')
    expect(recommendation.nextUnlockable?.amountNeeded).toBe(250)
  })

  it('購物車為空（小計 0）時不應推薦任何可用券', () => {
    const coupons: MemberCouponDto[] = [
      buildCoupon({ memberCouponId: 'ship', discountType: 'FreeShipping', minOrderAmount: 0 }),
    ]

    const recommendation = evaluateMemberCoupons(coupons, 0, 100)

    expect(recommendation.bestEligible).toBeNull()
  })
})
