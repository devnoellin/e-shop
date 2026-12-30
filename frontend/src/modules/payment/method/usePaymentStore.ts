import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import { i18n } from '@/core/i18n'
import { formatDateOnly } from '@/core/utils/format'
import {
  computeEstimatedDeliveryIso,
  extractCardLastFour,
  resolveCodSlotLabelKey,
  resolvePaymentConfirmTitleKey,
} from '../cardFormatters'
import {
  createInitialPaymentState,
  detectCardBrand,
  type PaymentFormState,
  type PaymentMethodType,
} from '../payment.types'
import { isCardFormValid as validateCardForm } from '../paymentValidators'

/**
 * 付款方式選擇與表單純狀態 Store（零函式、零副作用）。
 */
export const usePaymentStore = defineStore('payment', () => {
  const paymentMethod = ref<PaymentMethodType>('CreditCard')
  const paymentState = reactive<PaymentFormState>(createInitialPaymentState())
  const isCvvFocused = ref(false)
  const bankError = ref('')

  const cardBrand = computed(() => detectCardBrand(paymentState.cardNumber))
  const maskedCardLastFour = computed(() => extractCardLastFour(paymentState.cardNumber))
  const isCardFormValid = computed(() => validateCardForm(paymentState))
  const bankAccountLastFive = computed(() => paymentState.transferLastFive)
  const paymentConfirmModalTitle = computed(() =>
    i18n.global.t(resolvePaymentConfirmTitleKey(paymentMethod.value)),
  )
  const codSlotText = computed(() =>
    i18n.global.t(resolveCodSlotLabelKey(paymentState.codDeliverySlot)),
  )
  const codModeText = computed(() =>
    paymentState.codPayMode === 'terminal'
      ? i18n.global.t('cart.codPayTerminal')
      : i18n.global.t('cart.codPayCash'),
  )
  const estimatedDeliveryDate = computed(() => formatDateOnly(computeEstimatedDeliveryIso()))

  return {
    paymentMethod,
    paymentState,
    isCvvFocused,
    bankError,
    cardBrand,
    maskedCardLastFour,
    isCardFormValid,
    bankAccountLastFive,
    paymentConfirmModalTitle,
    codSlotText,
    codModeText,
    estimatedDeliveryDate,
  }
})
