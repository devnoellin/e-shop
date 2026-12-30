import type { InvoiceFormState } from '@/core/types/commerceTypes'

export type {
  InvoiceFormState,
  InvoiceType,
  OrderDto,
  ShippingAddressDto,
} from '@/core/types/commerceTypes'

/** 結帳收件與備註表單狀態 */
export interface CheckoutShippingFormState {
  recipientName: string
  recipientPhone: string
  city: string
  postalCode: string
  addressLine: string
  note: string
}

/** 電子發票欄位驗證錯誤類型 */
export type InvoiceValidationError = 'carrier' | 'company' | 'donation' | null

const DEFAULT_POSTAL_CODE = '106'

/** 建立結帳收件表單初始狀態 */
export function createInitialShippingForm(): CheckoutShippingFormState {
  return {
    recipientName: '',
    recipientPhone: '',
    city: '',
    postalCode: DEFAULT_POSTAL_CODE,
    addressLine: '',
    note: '',
  }
}

/** 建立電子發票初始狀態 */
export function createInitialInvoiceState(): InvoiceFormState {
  return {
    invoiceType: 'CloudCarrier',
    invoiceCarrier: '',
    companyTaxId: '',
    companyTitle: '',
    donationCode: '919',
  }
}

/** 驗證台灣電子發票載具、統一編號與捐贈碼格式 */
export function validateInvoiceState(state: InvoiceFormState): InvoiceValidationError {
  if (state.invoiceType === 'CloudCarrier') {
    const clean = state.invoiceCarrier.trim().toUpperCase()

    if (clean && !/^\/[0-9A-Z.+-]{7}$/.test(clean)) {
      return 'carrier'
    }

    return null
  }
  if (state.invoiceType === 'CompanyTriplicate') {
    if (!/^\d{8}$/.test(state.companyTaxId.trim()) || !state.companyTitle.trim()) {
      return 'company'
    }

    return null
  }
  if (!/^\d{3,7}$/.test(state.donationCode.trim())) {
    return 'donation'
  }

  return null
}
