import { ref } from 'vue'
import { defineStore } from 'pinia'
import { DEFAULT_EXPECTED_OTP } from '../cardFormatters'

/**
 * 付款確認與 3D Secure 授權彈窗純狀態 Store（零函式、零副作用）。
 */
export const usePaymentConfirmStore = defineStore('paymentConfirm', () => {
  const isConfirmModalOpen = ref(false)
  const otpCode = ref('')
  const expectedOtp = ref(DEFAULT_EXPECTED_OTP)
  const otpError = ref('')
  const isAuthorizingCard = ref(false)

  return {
    isConfirmModalOpen,
    otpCode,
    expectedOtp,
    otpError,
    isAuthorizingCard,
  }
})
