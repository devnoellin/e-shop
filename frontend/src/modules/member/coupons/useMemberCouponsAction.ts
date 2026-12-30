import { memberApi } from '@/api'
import { useToast } from '@/core/toast/toastService'
import { notifyMemberError } from '../memberErrorHelper'
import { useMemberSessionStore } from '../session/useMemberSessionStore'
import { useMemberCouponsStore } from './useMemberCouponsStore'

/** 會員優惠券錢包 Action 協調器 */
export function useMemberCouponsAction() {
  const memberCouponsStore = useMemberCouponsStore()
  const memberSessionStore = useMemberSessionStore()
  const toast = useToast()

  async function loadCoupons(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }

    try {
      memberCouponsStore.coupons = await memberApi.getCoupons()
    } catch (error) {
      notifyMemberError(toast, error)
    }
  }

  function resetCoupons(): void {
    memberCouponsStore.coupons = []
  }

  return {
    loadCoupons,
    resetCoupons,
  }
}
