import { onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { getNextLocale, setAppLocale } from '@/core/i18n'
import { router } from '@/core/router'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import { useStorefrontAction } from '@/modules/storefront/home/useStorefrontAction'

const PREVIEW_NOTICE_STORAGE_KEY = 'eshop_preview_notice_dismissed'

function readInitialPreviewNoticeOpen(): boolean {
  if (!__APP_PREVIEW_MODE__) {
    return false
  }

  try {
    return sessionStorage.getItem(PREVIEW_NOTICE_STORAGE_KEY) !== '1'
  } catch {
    return true
  }
}

const isPreviewNoticeOpen = ref(readInitialPreviewNoticeOpen())

/**
 * 前台商店外框版面協調：管理語系切換、預覽提示彈窗與初始首頁／購物車資料載入生命週期。
 */
export function useStorefrontLayout() {
  const { locale } = useI18n()
  const storefrontAction = useStorefrontAction()
  const memberSessionStore = useMemberSessionStore()
  const cartAction = useCartAction()

  function toggleLocale(): void {
    const nextLocale = getNextLocale(locale.value)

    setAppLocale(nextLocale)
  }

  function navigateToMarquee(linkUrl: string): void {
    void router.push(linkUrl || '/offers')
  }

  function dismissPreviewNotice(): void {
    isPreviewNoticeOpen.value = false

    try {
      sessionStorage.setItem(PREVIEW_NOTICE_STORAGE_KEY, '1')
    } catch {
      return
    }
  }

  function bindStorefrontLayoutLifecycle(): void {
    onMounted(() => {
      void storefrontAction.loadHome()
      if (memberSessionStore.isAuthenticated) {
        void cartAction.loadCart()
      }
    })
  }

  return {
    isPreviewMode: __APP_PREVIEW_MODE__,
    isPreviewNoticeOpen,
    dismissPreviewNotice,
    toggleLocale,
    navigateToMarquee,
    bindStorefrontLayoutLifecycle,
  }
}
