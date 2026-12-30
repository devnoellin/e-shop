import { computed, watch } from 'vue'
import { useRoute } from 'vue-router'
import type { UiTabItem } from '@/components/tab/UiTabs.vue'
import { i18n } from '@/core/i18n'
import { useOrderDetailAction } from '@/modules/order/detail/useOrderDetailAction'
import { useOrderListAction } from '@/modules/order/list/useOrderListAction'
import { useOrderListStore } from '@/modules/order/list/useOrderListStore'
import { useMemberAddressesAction } from '../addresses/useMemberAddressesAction'
import { useMemberAddressesStore } from '../addresses/useMemberAddressesStore'
import { useMemberCouponsAction } from '../coupons/useMemberCouponsAction'
import { useMemberCouponsStore } from '../coupons/useMemberCouponsStore'
import { useMemberProfileAction } from '../profile/useMemberProfileAction'
import { useMemberSessionStore } from '../session/useMemberSessionStore'
import { useMemberWishlistAction } from '../wishlist/useMemberWishlistAction'
import { useMemberWishlistStore } from '../wishlist/useMemberWishlistStore'
import { useMemberCenterStore } from './useMemberCenterStore'

/** 會員中心頁籤協調與子能力批次載入 Action */
export function useMemberCenterAction() {
  const memberCenterStore = useMemberCenterStore()
  const memberSessionStore = useMemberSessionStore()
  const memberProfileAction = useMemberProfileAction()
  const memberCouponsStore = useMemberCouponsStore()
  const memberCouponsAction = useMemberCouponsAction()
  const memberAddressesStore = useMemberAddressesStore()
  const memberAddressesAction = useMemberAddressesAction()
  const memberWishlistStore = useMemberWishlistStore()
  const memberWishlistAction = useMemberWishlistAction()
  const orderListStore = useOrderListStore()
  const orderListAction = useOrderListAction()
  const orderDetailAction = useOrderDetailAction()

  const memberTabs = computed<UiTabItem[]>(() => [
    { key: 'profile', label: i18n.global.t('member.tabProfile') },
    { key: 'orders', label: i18n.global.t('member.tabOrders'), count: orderListStore.orders.length },
    {
      key: 'coupons',
      label: i18n.global.t('member.tabCoupons'),
      count: memberCouponsStore.coupons.length,
    },
    {
      key: 'addresses',
      label: i18n.global.t('member.tabAddresses'),
      count: memberAddressesStore.addresses.length,
    },
    {
      key: 'wishlist',
      label: i18n.global.t('member.tabWishlist'),
      count: memberWishlistStore.wishlist.length,
    },
  ])

  function selectTab(tab: string): void {
    memberCenterStore.activeTab = tab
    if (tab !== 'orders') {
      orderDetailAction.closeOrderDetail()
    }
  }

  function bindMemberCenterTabSync(): void {
    const route = useRoute()

    watch(
      () => route.query.tab,
      (tab) => {
        if (typeof tab === 'string') {
          selectTab(tab)
        }
      },
      { immediate: true },
    )
  }

  async function initializeMemberCenter(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }
    memberCenterStore.isLoading = true

    try {
      await Promise.all([
        memberProfileAction.loadProfile(),
        memberCouponsAction.loadCoupons(),
        memberAddressesAction.loadAddresses(),
        memberWishlistAction.loadWishlist(),
        orderListAction.loadMyOrders(),
      ])
      memberProfileAction.hydrateProfileForm()
      memberAddressesAction.hydrateAddressForm(i18n.global.t('cart.defaultCity'))
    } finally {
      memberCenterStore.isLoading = false
    }
  }

  return {
    memberTabs,
    selectTab,
    bindMemberCenterTabSync,
    initializeMemberCenter,
  }
}
