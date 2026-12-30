import { loginApi } from '@/api'
import {
  clearAccessToken,
  registerSessionLifecycleHandlers,
  setAccessToken,
} from '@/core/http/httpClient'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useOrderDetailAction } from '@/modules/order/detail/useOrderDetailAction'
import { useOrderListAction } from '@/modules/order/list/useOrderListAction'
import { useMemberAddressesAction } from '../addresses/useMemberAddressesAction'
import { useMemberCouponsAction } from '../coupons/useMemberCouponsAction'
import type { AuthUserDto } from '../member.types'
import { useMemberProfileStore } from '../profile/useMemberProfileStore'
import { useMemberWishlistAction } from '../wishlist/useMemberWishlistAction'
import { useMemberSessionStore } from './useMemberSessionStore'

type MemberSessionStoreInstance = ReturnType<typeof useMemberSessionStore>
type MemberProfileStoreInstance = ReturnType<typeof useMemberProfileStore>

interface SessionCleanupDeps {
  memberSessionStore: MemberSessionStoreInstance
  memberProfileStore: MemberProfileStoreInstance
  resetCoupons: () => void
  resetAddresses: () => void
  resetWishlist: () => void
  resetOrders: () => void
  closeOrderDetail: () => void
}

let hydrationPromise: Promise<void> | null = null
let isSessionHydrated = false

function applyMemberSession(
  memberSessionStore: MemberSessionStoreInstance,
  accessToken: string,
  user: AuthUserDto,
): void {
  setAccessToken(accessToken)
  memberSessionStore.accessToken = accessToken
  memberSessionStore.currentUser = user
}

function clearAllMemberSessionState(deps: SessionCleanupDeps): void {
  clearAccessToken()
  deps.memberSessionStore.accessToken = null
  deps.memberSessionStore.currentUser = null
  deps.memberProfileStore.profileForm.displayName = ''
  deps.memberProfileStore.profileForm.phone = ''
  deps.memberProfileStore.passwordForm.currentPassword = ''
  deps.memberProfileStore.passwordForm.newPassword = ''
  deps.resetCoupons()
  deps.resetAddresses()
  deps.resetWishlist()
  deps.resetOrders()
  deps.closeOrderDetail()
}

async function runSessionHydration(deps: SessionCleanupDeps): Promise<void> {
  try {
    const status = await loginApi.getSessionStatus()

    if (!status.hasSession) {
      clearAllMemberSessionState(deps)

      return
    }

    const session = await loginApi.refreshSession()

    applyMemberSession(deps.memberSessionStore, session.accessToken, session.user)
  } catch {
    clearAllMemberSessionState(deps)
  } finally {
    isSessionHydrated = true
    hydrationPromise = null
  }
}

/** 會員登入工作階段、靜默續約與登出 Action 協調器 */
export function useMemberSessionAction() {
  const memberSessionStore = useMemberSessionStore()
  const memberProfileStore = useMemberProfileStore()
  const memberCouponsAction = useMemberCouponsAction()
  const memberAddressesAction = useMemberAddressesAction()
  const memberWishlistAction = useMemberWishlistAction()
  const orderListAction = useOrderListAction()
  const orderDetailAction = useOrderDetailAction()
  const toast = useToast()

  const cleanupDeps: SessionCleanupDeps = {
    memberSessionStore,
    memberProfileStore,
    resetCoupons: memberCouponsAction.resetCoupons,
    resetAddresses: memberAddressesAction.resetAddresses,
    resetWishlist: memberWishlistAction.resetWishlist,
    resetOrders: orderListAction.resetOrders,
    closeOrderDetail: orderDetailAction.closeOrderDetail,
  }

  function hydrateSession(): Promise<void> {
    registerSessionLifecycleHandlers({
      onTokenRefreshed: (nextToken: string) => {
        memberSessionStore.accessToken = nextToken
      },
      onSessionCleared: () => {
        clearAllMemberSessionState(cleanupDeps)
      },
    })

    if (isSessionHydrated) {
      return Promise.resolve()
    }

    if (!hydrationPromise) {
      hydrationPromise = runSessionHydration(cleanupDeps)
    }

    return hydrationPromise
  }

  function setSession(accessToken: string, user: AuthUserDto): void {
    applyMemberSession(memberSessionStore, accessToken, user)
    isSessionHydrated = true
  }

  function setCurrentUser(user: AuthUserDto): void {
    memberSessionStore.currentUser = user
  }

  function clearSession(): void {
    clearAllMemberSessionState(cleanupDeps)
  }

  async function logoutAndRedirect(): Promise<void> {
    try {
      await loginApi.logout()
    } catch {
      clearAllMemberSessionState(cleanupDeps)
    } finally {
      clearAllMemberSessionState(cleanupDeps)
      toast.info(i18n.global.t('auth.logoutSuccess'))
    }

    await router.push('/')
  }

  return {
    hydrateSession,
    setSession,
    setCurrentUser,
    clearSession,
    logoutAndRedirect,
  }
}
