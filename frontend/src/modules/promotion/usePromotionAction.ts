import { promotionApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import { usePromotionStore } from './usePromotionStore'

export function usePromotionAction() {
  const promotionStore = usePromotionStore()
  const memberSessionStore = useMemberSessionStore()
  const toast = useToast()

  async function loadCoupons(): Promise<void> {
    promotionStore.isLoading = true

    try {
      promotionStore.coupons = await promotionApi.getCoupons()
    } catch (error) {
      const message =
        error instanceof ApiClientError
          ? error.message
          : i18n.global.t('promotion.loadFailedFallback')

      toast.error(message)
    } finally {
      promotionStore.isLoading = false
    }
  }

  async function claimCoupon(code: string): Promise<boolean> {
    if (!memberSessionStore.isAuthenticated) {
      toast.info(i18n.global.t('promotion.loginToClaim'))

      return false
    }

    promotionStore.claimingCode = code

    try {
      const updated = await promotionApi.claimCoupon(code)

      promotionStore.coupons = promotionStore.coupons.map((item) =>
        item.code === updated.code ? updated : item,
      )
      toast.success(i18n.global.t('promotion.claimSuccess'))

      return true
    } catch (error) {
      const message =
        error instanceof ApiClientError
          ? error.message
          : i18n.global.t('promotion.claimFailedFallback')

      toast.error(message)

      return false
    } finally {
      promotionStore.claimingCode = null
    }
  }

  async function claimCouponWithAuthGuard(code: string): Promise<boolean> {
    if (!memberSessionStore.isAuthenticated) {
      await router.push({ path: '/login', query: { redirect: '/offers' } })

      return false
    }

    return claimCoupon(code)
  }

  return {
    loadCoupons,
    claimCoupon,
    claimCouponWithAuthGuard,
  }
}
