import { ref } from 'vue'
import { defineStore } from 'pinia'
import type { MemberCouponDto } from '../member.types'

/**
 * 會員優惠券錢包純狀態 Store（零函式、零副作用）。
 */
export const useMemberCouponsStore = defineStore('member-coupons', () => {
  const coupons = ref<MemberCouponDto[]>([])

  return {
    coupons,
  }
})
