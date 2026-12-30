import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { DEFAULT_EXPECTED_OTP } from '../cardFormatters'
import { usePaymentStore } from '../method/usePaymentStore'
import { usePaymentConfirmStore } from './usePaymentConfirmStore'

const OTP_LENGTH = 6
const OTP_MIN_CODE = 100_000
const OTP_CODE_RANGE = 899_999
const CARD_AUTH_DELAY_MS = 650

let confirmKeydownListener: ((event: KeyboardEvent) => void) | null = null

type PaymentStoreInstance = ReturnType<typeof usePaymentStore>
type PaymentConfirmStoreInstance = ReturnType<typeof usePaymentConfirmStore>

async function authorizeCardPayment(
  paymentStore: PaymentStoreInstance,
  confirmStore: PaymentConfirmStoreInstance,
): Promise<string | null> {
  if (confirmStore.otpCode.trim().length !== OTP_LENGTH) {
    confirmStore.otpError = i18n.global.t('cart.modalCardOtpLabel')

    return null
  }
  confirmStore.otpError = ''
  confirmStore.isAuthorizingCard = true
  await new Promise((resolve) => window.setTimeout(resolve, CARD_AUTH_DELAY_MS))
  confirmStore.isAuthorizingCard = false

  return `${paymentStore.cardBrand} •••• ${paymentStore.maskedCardLastFour}`
}

function buildBankTransferSummary(paymentStore: PaymentStoreInstance): string {
  paymentStore.bankError = ''
  const lastFive = paymentStore.bankAccountLastFive
  const transferLastFiveSuffix = lastFive
    ? i18n.global.t('cart.transferLastFiveMeta', { lastFive })
    : ''

  return i18n.global.t('cart.transferMetaSummary', {
    account: paymentStore.paymentState.virtualAccountNumber,
    lastFiveSuffix: transferLastFiveSuffix,
  })
}

function buildCodSummary(paymentStore: PaymentStoreInstance): string {
  return i18n.global.t('cart.codMetaSummary', {
    slot: paymentStore.codSlotText,
    payMode: paymentStore.codModeText,
  })
}

/** 付款確認彈窗、3D Secure 授權驗證與 Escape 關閉 Action 協調器 */
export function usePaymentConfirmAction() {
  const paymentStore = usePaymentStore()
  const confirmStore = usePaymentConfirmStore()
  const toast = useToast()

  function openPaymentConfirm(): boolean {
    if (paymentStore.paymentMethod === 'CreditCard' && !paymentStore.isCardFormValid) {
      toast.error(i18n.global.t('cart.cardValidationError'))

      return false
    }
    const generatedOtp = String(Math.floor(OTP_MIN_CODE + Math.random() * OTP_CODE_RANGE))

    confirmStore.expectedOtp = generatedOtp
    confirmStore.otpCode = generatedOtp
    confirmStore.otpError = ''
    confirmStore.isAuthorizingCard = false
    confirmStore.isConfirmModalOpen = true

    return true
  }

  function closePaymentConfirm(): void {
    confirmStore.isConfirmModalOpen = false
  }

  function updateOtpCode(code: string): void {
    confirmStore.otpCode = code
  }

  function resetConfirmState(): void {
    confirmStore.isConfirmModalOpen = false
    confirmStore.otpCode = ''
    confirmStore.expectedOtp = DEFAULT_EXPECTED_OTP
    confirmStore.otpError = ''
    confirmStore.isAuthorizingCard = false
  }

  async function authorizeAndConfirm(
    onConfirmed?: (summary: string) => void,
  ): Promise<string | null> {
    let summary: string | null = null

    if (paymentStore.paymentMethod === 'CreditCard') {
      summary = await authorizeCardPayment(paymentStore, confirmStore)
    } else if (paymentStore.paymentMethod === 'BankTransfer') {
      summary = buildBankTransferSummary(paymentStore)
    } else {
      summary = buildCodSummary(paymentStore)
    }

    if (summary && onConfirmed) {
      onConfirmed(summary)
    }

    return summary
  }

  function bindConfirmEscape(): void {
    if (confirmKeydownListener !== null) {
      window.removeEventListener('keydown', confirmKeydownListener)
    }
    confirmKeydownListener = (event: KeyboardEvent): void => {
      if (
        event.key === 'Escape' &&
        confirmStore.isConfirmModalOpen &&
        !confirmStore.isAuthorizingCard
      ) {
        closePaymentConfirm()
      }
    }
    window.addEventListener('keydown', confirmKeydownListener)
  }

  function unbindConfirmEscape(): void {
    if (confirmKeydownListener !== null) {
      window.removeEventListener('keydown', confirmKeydownListener)
      confirmKeydownListener = null
    }
  }

  return {
    openPaymentConfirm,
    closePaymentConfirm,
    updateOtpCode,
    authorizeAndConfirm,
    resetConfirmState,
    bindConfirmEscape,
    unbindConfirmEscape,
  }
}
