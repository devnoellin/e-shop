import type { PaymentFormState } from './payment.types'
import { CARD_CVV_LENGTH, CARD_NUMBER_LENGTH } from './cardFormatters'

const CARD_HOLDER_MIN_LENGTH = 2

/** 驗證信用卡卡號、有效期限、安全碼與持卡人姓名是否完整有效 */
export function isCardFormValid(payment: PaymentFormState): boolean {
  const digits = payment.cardNumber.replace(/\D/g, '')
  const isExpiryValid = /^\d{2}\/\d{2}$/.test(payment.cardExpiry)
  const isCvvValid = payment.cardCvv.length === CARD_CVV_LENGTH
  const hasHolder = payment.cardHolder.trim().length >= CARD_HOLDER_MIN_LENGTH

  return digits.length >= CARD_NUMBER_LENGTH && isExpiryValid && isCvvValid && hasHolder
}
