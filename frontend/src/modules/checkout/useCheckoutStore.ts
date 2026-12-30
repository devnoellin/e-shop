import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import {
  createInitialInvoiceState,
  createInitialShippingForm,
  type CheckoutShippingFormState,
  type InvoiceFormState,
} from './checkout.types'

/**
 * 結帳流程純狀態 Store（管理收件資料、電子發票與送單中狀態，零函式、零副作用）。
 */
export const useCheckoutStore = defineStore('checkout', () => {
  const isSubmittingOrder = ref(false)
  const shippingForm = reactive<CheckoutShippingFormState>(createInitialShippingForm())
  const invoiceState = reactive<InvoiceFormState>(createInitialInvoiceState())

  const shippingAddress = computed(() =>
    `${shippingForm.postalCode} ${shippingForm.city}${shippingForm.addressLine}`.trim(),
  )
  const recipientSummary = computed(() => `${shippingForm.recipientName} · ${shippingAddress.value}`)

  return {
    isSubmittingOrder,
    shippingForm,
    invoiceState,
    shippingAddress,
    recipientSummary,
  }
})
