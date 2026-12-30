import type { AdminCreateCouponPayload } from '@/api'
import type { CouponCreateFormState, CouponEditDraftState } from './adminPromotions.types'

const DEFAULT_COUPON_VALUE = '150'
const DEFAULT_COUPON_MIN_SPEND = '1000'
const DEFAULT_COUPON_LIMIT = '200'
const DEFAULT_PERCENT_MAX_DISCOUNT = 500
const DEFAULT_COUPON_FALLBACK_LIMIT = 100
const DEFAULT_COUPON_VALID_DAYS = 60

export function createInitialCouponCreateForm(): CouponCreateFormState {
  return {
    code: '',
    titleZh: '',
    titleEn: '',
    discountType: 'FixedAmount',
    discountValue: DEFAULT_COUPON_VALUE,
    minOrderAmount: DEFAULT_COUPON_MIN_SPEND,
    totalLimit: DEFAULT_COUPON_LIMIT,
  }
}

export function createInitialCouponEditDraft(): CouponEditDraftState {
  return {
    titleZh: '',
    titleEn: '',
    totalLimit: DEFAULT_COUPON_LIMIT,
    isActive: true,
  }
}

export function buildCreateCouponPayload(form: CouponCreateFormState): AdminCreateCouponPayload {
  return {
    code: form.code,
    titleZh: form.titleZh,
    titleEn: form.titleEn || form.titleZh,
    descriptionZh: form.titleZh,
    descriptionEn: form.titleEn || form.titleZh,
    discountType: form.discountType,
    discountValue: Number(form.discountValue) || 0,
    minOrderAmount: Number(form.minOrderAmount) || 0,
    maxDiscountAmount: form.discountType === 'Percentage' ? DEFAULT_PERCENT_MAX_DISCOUNT : null,
    totalLimit: Number(form.totalLimit) || DEFAULT_COUPON_FALLBACK_LIMIT,
    validDays: DEFAULT_COUPON_VALID_DAYS,
  }
}
