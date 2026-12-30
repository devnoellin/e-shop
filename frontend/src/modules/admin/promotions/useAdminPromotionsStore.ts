import { reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type {
  CouponCreateFormState,
  CouponDto,
  CouponEditDraftState,
} from './adminPromotions.types'
import {
  createInitialCouponCreateForm,
  createInitialCouponEditDraft,
} from './adminPromotionsFormBuilders'

/**
 * 後台促銷優惠券管理純狀態 Store（零函式、零副作用）。
 */
export const useAdminPromotionsStore = defineStore('adminPromotions', () => {
  const coupons = ref<CouponDto[]>([])
  const isLoading = ref(false)
  const isCouponCreateModalOpen = ref(false)
  const editingCoupon = ref<CouponDto | null>(null)

  const couponCreateForm = reactive<CouponCreateFormState>(createInitialCouponCreateForm())
  const couponEditDraft = reactive<CouponEditDraftState>(createInitialCouponEditDraft())

  return {
    coupons,
    isLoading,
    isCouponCreateModalOpen,
    editingCoupon,
    couponCreateForm,
    couponEditDraft,
  }
})
