export type {
  AuthUserDto,
  MemberCouponDto,
  ProductSummaryDto,
  ShippingAddressDto,
} from '@/api/apiTypes'

/** 會員基本資料編輯表單狀態 */
export interface MemberProfileFormState {
  displayName: string
  phone: string
}

/** 會員密碼變更表單狀態 */
export interface MemberPasswordFormState {
  currentPassword: string
  newPassword: string
}

/** 會員新增收件地址表單狀態 */
export interface MemberAddressFormState {
  recipientName: string
  phone: string
  city: string
  postalCode: string
  addressLine: string
}
