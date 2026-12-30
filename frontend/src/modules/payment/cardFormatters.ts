import type { CodDeliverySlot, PaymentMethodType } from './payment.types'

export type CardBrand = 'VISA' | 'MASTERCARD' | 'JCB' | 'CARD'

export const CARD_NUMBER_LENGTH = 16
export const CARD_GROUP_SIZE = 4
export const CARD_CVV_LENGTH = 3
export const CARD_LAST_FOUR_LENGTH = 4
export const TRANSFER_LAST_FIVE_LENGTH = 5
export const DEFAULT_EXPECTED_OTP = '628491'

const CARD_GROUP_SECOND_END = 8
const CARD_GROUP_THIRD_END = 12
const CARD_EXPIRY_MAX_DIGITS = 4

/** 依卡號前綴辨識發卡組織 */
export function detectCardBrand(rawCardNumber: string): CardBrand {
  const digits = rawCardNumber.replace(/\D/g, '')

  if (digits.startsWith('4')) {
    return 'VISA'
  }
  if (/^5[1-5]/.test(digits) || /^2[2-7]/.test(digits)) {
    return 'MASTERCARD'
  }
  if (/^35/.test(digits)) {
    return 'JCB'
  }

  return 'CARD'
}

/** 格式化 16 碼信用卡號為四組空白分隔字串 */
export function formatCardDigits(raw: string): string {
  const digits = raw.replace(/\D/g, '').slice(0, CARD_NUMBER_LENGTH)

  return digits.replace(/(\d{4})(?=\d)/g, '$1 ')
}

/** 格式化信用卡有效期限為 MM/YY */
export function formatExpiryInput(raw: string): string {
  const digits = raw.replace(/\D/g, '').slice(0, CARD_EXPIRY_MAX_DIGITS)

  if (digits.length <= 2) {
    return digits
  }

  return `${digits.slice(0, 2)}/${digits.slice(2)}`
}

/** 將卡號拆分為 4 組並以圓點補齊未輸入位數 */
export function formatCardDigitGroups(cardNumber: string): string[] {
  const digits = cardNumber.replace(/\D/g, '').slice(0, CARD_NUMBER_LENGTH)
  const padded = digits.padEnd(CARD_NUMBER_LENGTH, '•')

  return [
    padded.slice(0, CARD_GROUP_SIZE),
    padded.slice(CARD_GROUP_SIZE, CARD_GROUP_SECOND_END),
    padded.slice(CARD_GROUP_SECOND_END, CARD_GROUP_THIRD_END),
    padded.slice(CARD_GROUP_THIRD_END, CARD_NUMBER_LENGTH),
  ]
}

/** 格式化卡片背面安全碼遮罩顯示 */
export function formatMaskedCvv(cardCvv: string): string {
  if (!cardCvv) {
    return '•••'
  }

  return cardCvv.padEnd(CARD_CVV_LENGTH, '•')
}

/** 擷取卡號末四碼 */
export function extractCardLastFour(cardNumber: string): string {
  const digits = cardNumber.replace(/\D/g, '')

  return digits.slice(-CARD_LAST_FOUR_LENGTH) || '0000'
}

/** 過濾並限制信用卡安全碼僅留數字 */
export function sanitizeCardCvv(rawValue: string): string {
  return rawValue.replace(/\D/g, '').slice(0, CARD_CVV_LENGTH)
}

/** 依發卡組織回傳低飽和金屬質感卡面漸層樣式 */
export function resolveCardSurfaceStyle(cardBrand: CardBrand | string): string {
  if (cardBrand === 'VISA') {
    return 'background: linear-gradient(135deg, #2D3035 0%, #1B1D21 52%, #26292E 100%);'
  }
  if (cardBrand === 'MASTERCARD') {
    return 'background: linear-gradient(135deg, #352D28 0%, #1E1916 52%, #2C2520 100%);'
  }
  if (cardBrand === 'JCB') {
    return 'background: linear-gradient(135deg, #2B302C 0%, #191C1A 52%, #242925 100%);'
  }

  return 'background: linear-gradient(135deg, #312E2A 0%, #1B1917 52%, #2A2724 100%);'
}

/** 依付款方式回傳確認彈窗標題 i18n 鍵值 */
export function resolvePaymentConfirmTitleKey(method: PaymentMethodType): string {
  if (method === 'CreditCard') {
    return 'cart.modalCardTitle'
  }
  if (method === 'BankTransfer') {
    return 'cart.modalTransferTitle'
  }

  return 'cart.modalCodTitle'
}

/** 依貨到付款時段回傳文案 i18n 鍵值 */
export function resolveCodSlotLabelKey(slot: CodDeliverySlot): string {
  if (slot === 'morning') {
    return 'cart.codSlotMorning'
  }
  if (slot === 'afternoon') {
    return 'cart.codSlotAfternoon'
  }

  return 'cart.codSlotAny'
}

const ESTIMATED_DELIVERY_DAYS = 2
const HOURS_PER_DAY = 24
const MINUTES_PER_HOUR = 60
const SECONDS_PER_MINUTE = 60
const MS_PER_SECOND = 1000
const ESTIMATED_DELIVERY_MS =
  ESTIMATED_DELIVERY_DAYS * HOURS_PER_DAY * MINUTES_PER_HOUR * SECONDS_PER_MINUTE * MS_PER_SECOND

/** 過濾並限制轉帳帳號後五碼僅留數字 */
export function sanitizeTransferLastFive(rawValue: string): string {
  return rawValue.replace(/\D/g, '').slice(0, TRANSFER_LAST_FIVE_LENGTH)
}

/** 計算貨到付款預計送達日期（ISO 字串） */
export function computeEstimatedDeliveryIso(): string {
  return new Date(Date.now() + ESTIMATED_DELIVERY_MS).toISOString()
}

/** 複製虛擬帳號至剪貼簿（移除連字號） */
export async function copyVirtualAccountNumber(virtualAccountNumber: string): Promise<boolean> {
  try {
    await navigator.clipboard.writeText(virtualAccountNumber.replace(/-/g, ''))

    return true
  } catch {
    return false
  }
}
