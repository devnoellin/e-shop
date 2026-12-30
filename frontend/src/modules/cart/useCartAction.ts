import { computed } from 'vue'
import { cartApi } from '@/api'
import { GUEST_CART_STORAGE_KEY } from '@/core/config/appConfig'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useMemberCouponsAction } from '@/modules/member/coupons/useMemberCouponsAction'
import { useMemberCouponsStore } from '@/modules/member/coupons/useMemberCouponsStore'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import { evaluateMemberCoupons } from '@/modules/promotion/couponRecommender'
import {
  applyCouponToStore,
  createCartCouponActions,
  createCartItemActions,
  notifyCartError,
  readStoredGuestCart,
} from './cartItemHelpers'
import { useCartStore } from './useCartStore'

let drawerKeydownListener: ((event: KeyboardEvent) => void) | null = null

function createCartDrawerActions(cartStore: ReturnType<typeof useCartStore>) {
  function openDrawer(): void {
    cartStore.isDrawerOpen = true
  }

  function closeDrawer(): void {
    cartStore.isDrawerOpen = false
  }

  function bindDrawerEscape(): void {
    if (drawerKeydownListener !== null) {
      window.removeEventListener('keydown', drawerKeydownListener)
    }
    drawerKeydownListener = (event: KeyboardEvent): void => {
      if (event.key === 'Escape' && cartStore.isDrawerOpen) {
        closeDrawer()
      }
    }
    window.addEventListener('keydown', drawerKeydownListener)
  }

  function unbindDrawerEscape(): void {
    if (drawerKeydownListener !== null) {
      window.removeEventListener('keydown', drawerKeydownListener)
      drawerKeydownListener = null
    }
  }

  async function navigateAndCloseDrawer(path: string): Promise<void> {
    cartStore.isDrawerOpen = false
    await router.push(path)
  }

  return {
    openDrawer,
    closeDrawer,
    bindDrawerEscape,
    unbindDrawerEscape,
    navigateAndCloseDrawer,
  }
}

function createCartLoaderActions(
  cartStore: ReturnType<typeof useCartStore>,
  memberSessionStore: ReturnType<typeof useMemberSessionStore>,
  memberCouponsAction: ReturnType<typeof useMemberCouponsAction>,
  toast: ReturnType<typeof useToast>,
) {
  function hydrateGuestCart(): void {
    cartStore.items = readStoredGuestCart()
  }

  function clearCartAfterOrder(): void {
    applyCouponToStore(cartStore, null)
    cartStore.items = []
  }

  async function loadCart(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }
    cartStore.isLoading = true

    try {
      const summary = await cartApi.getCart()

      cartStore.items = summary.items
    } catch (error) {
      notifyCartError(toast, error)
    } finally {
      cartStore.isLoading = false
    }
  }

  async function initializeCartPage(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }
    await Promise.all([loadCart(), memberCouponsAction.loadCoupons()])
  }

  async function mergeGuestCartAfterAuth(): Promise<void> {
    const guestItems = [...cartStore.items]

    if (guestItems.length > 0) {
      const merged = await cartApi.mergeItems(
        guestItems.map((item) => ({
          productId: item.productId,
          variantId: item.variantId,
          quantity: item.quantity,
        })),
      )

      cartStore.items = merged.items
      localStorage.removeItem(GUEST_CART_STORAGE_KEY)

      return
    }
    await loadCart()
  }

  return {
    hydrateGuestCart,
    clearCartAfterOrder,
    loadCart,
    initializeCartPage,
    mergeGuestCartAfterAuth,
  }
}

export function useCartAction() {
  const cartStore = useCartStore()
  const memberSessionStore = useMemberSessionStore()
  const memberCouponsStore = useMemberCouponsStore()
  const memberCouponsAction = useMemberCouponsAction()
  const toast = useToast()

  const drawerActions = createCartDrawerActions(cartStore)
  const loaderActions = createCartLoaderActions(
    cartStore,
    memberSessionStore,
    memberCouponsAction,
    toast,
  )

  const couponRecommendation = computed(() =>
    evaluateMemberCoupons(
      memberCouponsStore.coupons,
      cartStore.subtotal,
      cartStore.estimatedShippingFee,
    ),
  )
  const bestCouponSuggestion = computed(() => couponRecommendation.value.bestEligible)

  const couponActions = createCartCouponActions(
    cartStore,
    memberSessionStore,
    bestCouponSuggestion,
    toast,
  )
  const itemActions = createCartItemActions(
    cartStore,
    memberSessionStore,
    toast,
    drawerActions.openDrawer,
    couponActions.applyCouponCode,
  )

  return {
    couponRecommendation,
    bestCouponSuggestion,
    ...drawerActions,
    ...loaderActions,
    ...itemActions,
    ...couponActions,
  }
}
