import type { CouponDto } from '@/core/types/commerceTypes'
import { formatCurrency } from '@/core/utils/format'

type TranslatorFn = (key: string, params?: Record<string, unknown>) => string

export function formatBenefitValue(coupon: CouponDto, translate: TranslatorFn): string {
  if (coupon.discountType === 'FreeShipping') {
    return translate('cart.free')
  }
  if (coupon.discountType === 'Percentage') {
    return `${coupon.discountValue}% OFF`
  }

  return formatCurrency(coupon.discountValue)
}

export function resolveTypeLabel(coupon: CouponDto, translate: TranslatorFn): string {
  if (coupon.discountType === 'FreeShipping') {
    return translate('promotion.typeShipping')
  }
  if (coupon.discountType === 'Percentage') {
    return translate('promotion.typePercent')
  }

  return translate('promotion.typeFixed')
}
