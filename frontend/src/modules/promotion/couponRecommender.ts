import type { MemberCouponDto } from '@/core/types/commerceTypes'

export interface EvaluatedCoupon {
  coupon: MemberCouponDto
  isEligible: boolean
  estimatedSavings: number
  amountNeeded: number
}

export interface CouponRecommendation {
  bestEligible: EvaluatedCoupon | null
  nextUnlockable: EvaluatedCoupon | null
  allEvaluated: EvaluatedCoupon[]
}

export function evaluateMemberCoupons(
  coupons: MemberCouponDto[],
  subtotal: number,
  baseShippingFee: number,
): CouponRecommendation {
  const activeCoupons = coupons.filter((item) => !item.isUsed && !item.isExpired)
  const evaluated: EvaluatedCoupon[] = activeCoupons.map((coupon) => {
    const amountNeeded = Math.max(0, coupon.minOrderAmount - subtotal)
    const isEligible = subtotal > 0 && amountNeeded === 0

    let savings = 0

    if (coupon.discountType === 'FreeShipping') {
      savings = baseShippingFee
    } else if (coupon.discountType === 'Percentage') {
      const raw = Math.floor(subtotal * (coupon.discountValue / 100))

      savings = coupon.maxDiscountAmount ? Math.min(raw, coupon.maxDiscountAmount) : raw
    } else {
      savings = Math.min(subtotal, coupon.discountValue)
    }

    return {
      coupon,
      isEligible,
      estimatedSavings: isEligible ? savings : 0,
      amountNeeded,
    }
  })

  const eligibleSorted = evaluated
    .filter((item) => item.isEligible && item.estimatedSavings > 0)
    .sort((a, b) => b.estimatedSavings - a.estimatedSavings)

  const unlockableSorted = evaluated
    .filter((item) => !item.isEligible && item.amountNeeded > 0)
    .sort((a, b) => a.amountNeeded - b.amountNeeded)

  return {
    bestEligible: eligibleSorted[0] ?? null,
    nextUnlockable: unlockableSorted[0] ?? null,
    allEvaluated: evaluated,
  }
}
