import type { Component } from 'vue'
import { LayoutDashboard, Megaphone, Package, ShoppingBag, Tag, Users } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { getNextLocale, setAppLocale } from '@/core/i18n'

export interface AdminNavItem {
  to: string
  labelKey: string
  icon: Component
  isExact: boolean
}

const ADMIN_NAV_ITEMS: readonly AdminNavItem[] = [
  { to: '/admin', labelKey: 'admin.navOverview', icon: LayoutDashboard, isExact: true },
  { to: '/admin/members', labelKey: 'admin.navMembers', icon: Users, isExact: false },
  { to: '/admin/products', labelKey: 'admin.navProducts', icon: Package, isExact: false },
  { to: '/admin/promotions', labelKey: 'admin.navPromotions', icon: Tag, isExact: false },
  { to: '/admin/content', labelKey: 'admin.navContent', icon: Megaphone, isExact: false },
  { to: '/admin/orders', labelKey: 'admin.navOrders', icon: ShoppingBag, isExact: false },
]

/**
 * 後台外框版面協調：管理側欄導覽項目、路徑啟用判定與語系切換。
 */
export function useAdminLayout() {
  const { locale } = useI18n()
  const route = useRoute()

  function isNavActive(to: string, isExact: boolean): boolean {
    if (isExact) {
      return route.path === to
    }

    return route.path === to || route.path.startsWith(`${to}/`)
  }

  function toggleLocale(): void {
    const nextLocale = getNextLocale(locale.value)

    setAppLocale(nextLocale)
  }

  return {
    isPreviewMode: __APP_PREVIEW_MODE__,
    navItems: ADMIN_NAV_ITEMS,
    isNavActive,
    toggleLocale,
  }
}
