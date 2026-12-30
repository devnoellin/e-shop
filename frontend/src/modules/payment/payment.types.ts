export type { CardBrand } from './cardFormatters'
export {
  detectCardBrand,
  formatCardDigits,
  formatExpiryInput,
} from './cardFormatters'

export type PaymentMethodType = 'CreditCard' | 'BankTransfer' | 'CashOnDelivery'
export type CodDeliverySlot = 'any' | 'morning' | 'afternoon'
export type CodPayMode = 'cash' | 'terminal'

const TRANSFER_DEADLINE_HOURS = 48
const MINUTES_PER_HOUR = 60
const SECONDS_PER_MINUTE = 60
const MS_PER_SECOND = 1000
const TRANSFER_DEADLINE_MS =
  TRANSFER_DEADLINE_HOURS * MINUTES_PER_HOUR * SECONDS_PER_MINUTE * MS_PER_SECOND
const VIRTUAL_ACCOUNT_SUFFIX_MIN = 1000
const VIRTUAL_ACCOUNT_SUFFIX_RANGE = 8999

/** 付款方式子表單狀態 */
export interface PaymentFormState {
  cardHolder: string
  cardNumber: string
  cardExpiry: string
  cardCvv: string
  virtualAccountNumber: string
  transferDeadlineIso: string
  transferLastFive: string
  codDeliverySlot: CodDeliverySlot
  codPayMode: CodPayMode
}

/** 建立付款方式初始表單資料（含專屬虛擬帳號與繳費期限） */
export function createInitialPaymentState(): PaymentFormState {
  const deadline = new Date(Date.now() + TRANSFER_DEADLINE_MS).toISOString()
  const suffix = String(
    Math.floor(VIRTUAL_ACCOUNT_SUFFIX_MIN + Math.random() * VIRTUAL_ACCOUNT_SUFFIX_RANGE),
  )

  return {
    cardHolder: '',
    cardNumber: '',
    cardExpiry: '',
    cardCvv: '',
    virtualAccountNumber: `9527-2026-8814-${suffix}`,
    transferDeadlineIso: deadline,
    transferLastFive: '',
    codDeliverySlot: 'any',
    codPayMode: 'cash',
  }
}
