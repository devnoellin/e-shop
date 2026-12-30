export type { CouponDto } from '@/api/apiTypes'

/** 後台新增優惠券表單狀態 */
export interface CouponCreateFormState {
  code: string
  titleZh: string
  titleEn: string
  discountType: 'FixedAmount' | 'Percentage' | 'FreeShipping'
  discountValue: string
  minOrderAmount: string
  totalLimit: string
}

/** 後台編輯優惠券草稿狀態 */
export interface CouponEditDraftState {
  titleZh: string
  titleEn: string
  totalLimit: string
  isActive: boolean
}
