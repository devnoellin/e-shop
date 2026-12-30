import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import {
  copyVirtualAccountNumber,
  sanitizeCardCvv,
  sanitizeTransferLastFive,
} from '../cardFormatters'
import {
  createInitialPaymentState,
  formatCardDigits,
  formatExpiryInput,
  type CodDeliverySlot,
  type CodPayMode,
  type PaymentMethodType,
} from '../payment.types'
import { usePaymentStore } from './usePaymentStore'

const SAMPLE_CARD_NUMBER = '4242 4242 4242 4242'
const SAMPLE_CARD_HOLDER = 'SAMPLE CARDHOLDER'
const SAMPLE_CARD_EXPIRY = '12/29'
const SAMPLE_CARD_CVV = '000'

type PaymentStoreInstance = ReturnType<typeof usePaymentStore>

function createPaymentInputActions(paymentStore: PaymentStoreInstance) {
  function selectPaymentMethod(method: PaymentMethodType): void {
    paymentStore.paymentMethod = method
  }

  function updateCardNumber(rawValue: string): void {
    paymentStore.paymentState.cardNumber = formatCardDigits(rawValue)
  }

  function updateCardHolder(holderName: string): void {
    paymentStore.paymentState.cardHolder = holderName
  }

  function updateCardExpiry(rawValue: string): void {
    paymentStore.paymentState.cardExpiry = formatExpiryInput(rawValue)
  }

  function updateCardCvv(rawValue: string): void {
    paymentStore.paymentState.cardCvv = sanitizeCardCvv(rawValue)
  }

  function updateTransferLastFive(rawValue: string): void {
    paymentStore.bankError = ''
    paymentStore.paymentState.transferLastFive = sanitizeTransferLastFive(rawValue)
  }

  function selectCodDeliverySlot(slot: CodDeliverySlot): void {
    paymentStore.paymentState.codDeliverySlot = slot
  }

  function selectCodPayMode(mode: CodPayMode): void {
    paymentStore.paymentState.codPayMode = mode
  }

  function setCvvFocused(isFocused: boolean): void {
    paymentStore.isCvvFocused = isFocused
  }

  return {
    selectPaymentMethod,
    updateCardNumber,
    updateCardHolder,
    updateCardExpiry,
    updateCardCvv,
    updateTransferLastFive,
    selectCodDeliverySlot,
    selectCodPayMode,
    setCvvFocused,
  }
}

/** 付款方式選擇與表單 Action 協調器（處理付款欄位更新、安全碼翻轉與虛擬帳號複製） */
export function usePaymentAction() {
  const paymentStore = usePaymentStore()
  const toast = useToast()

  function initDefaultCardHolder(holderName: string): void {
    if (!paymentStore.paymentState.cardHolder && holderName) {
      paymentStore.paymentState.cardHolder = holderName
    }
  }

  async function copyVirtualAccount(): Promise<void> {
    const virtualAccount = paymentStore.paymentState.virtualAccountNumber
    const isCopied = await copyVirtualAccountNumber(virtualAccount)

    if (isCopied) {
      toast.success(i18n.global.t('cart.transferCopySuccess'))

      return
    }
    toast.info(virtualAccount)
  }

  function resetPayment(): void {
    paymentStore.paymentMethod = 'CreditCard'
    Object.assign(paymentStore.paymentState, createInitialPaymentState())
    paymentStore.isCvvFocused = false
    paymentStore.bankError = ''
  }

  function fillPreviewSampleCard(): void {
    if (!__APP_PREVIEW_MODE__) {
      return
    }
    paymentStore.paymentState.cardNumber = SAMPLE_CARD_NUMBER
    paymentStore.paymentState.cardHolder = SAMPLE_CARD_HOLDER
    paymentStore.paymentState.cardExpiry = SAMPLE_CARD_EXPIRY
    paymentStore.paymentState.cardCvv = SAMPLE_CARD_CVV
  }

  return {
    isPreviewMode: __APP_PREVIEW_MODE__,
    initDefaultCardHolder,
    fillPreviewSampleCard,
    copyVirtualAccount,
    resetPayment,
    ...createPaymentInputActions(paymentStore),
  }
}
