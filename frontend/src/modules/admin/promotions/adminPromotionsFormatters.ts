import type { CouponDto } from '@/core/types/commerceTypes'
import { formatCurrency } from '@/core/utils/format'

type TranslatorFn = (key: string, params?: Record<string, unknown>) => string

export function formatCouponRuleSummary(coupon: CouponDto, translate: TranslatorFn): string {
  const minSpend = formatCurrency(coupon.minOrderAmount)

  if (coupon.discountType === 'FreeShipping') {
    return `${translate('promotion.typeShipping')} (≥ ${minSpend})`
  }
  if (coupon.discountType === 'Percentage') {
    return `${coupon.discountValue}% OFF (≥ ${minSpend})`
  }

  return `-${formatCurrency(coupon.discountValue)} (≥ ${minSpend})`
}
