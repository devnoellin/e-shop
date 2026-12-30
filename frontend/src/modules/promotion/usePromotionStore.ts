import { ref } from 'vue'
import { defineStore } from 'pinia'
import type { CouponDto } from './promotion.types'

/**
 * 優惠券活動中心純狀態 Store（零函式、零副作用）。
 */
export const usePromotionStore = defineStore('promotion', () => {
  const coupons = ref<CouponDto[]>([])
  const isLoading = ref(false)
  const claimingCode = ref<string | null>(null)

  return {
    coupons,
    isLoading,
    claimingCode,
  }
})
