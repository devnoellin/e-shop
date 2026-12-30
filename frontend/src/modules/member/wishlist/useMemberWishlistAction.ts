import { memberApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import type { ProductSummaryDto } from '../member.types'
import { notifyMemberError } from '../memberErrorHelper'
import { useMemberSessionStore } from '../session/useMemberSessionStore'
import { useMemberWishlistStore } from './useMemberWishlistStore'

/** 會員商品收藏清單 Action 協調器 */
export function useMemberWishlistAction() {
  const memberWishlistStore = useMemberWishlistStore()
  const memberSessionStore = useMemberSessionStore()
  const toast = useToast()

  function setWishlist(wishlistItems: ProductSummaryDto[]): void {
    memberWishlistStore.wishlist = wishlistItems
  }

  async function loadWishlist(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }

    try {
      memberWishlistStore.wishlist = await memberApi.getWishlist()
    } catch (error) {
      notifyMemberError(toast, error)
    }
  }

  async function toggleWishlist(productId: string): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      toast.info(i18n.global.t('catalog.loginToWishlist'))

      return
    }

    try {
      const result = await memberApi.toggleWishlist(productId)
      const wishlistItems = await memberApi.getWishlist()

      setWishlist(wishlistItems)
      toast.success(
        result.isWishlisted
          ? i18n.global.t('catalog.wishlistAdd')
          : i18n.global.t('catalog.wishlistRemove'),
      )
    } catch (error) {
      const message =
        error instanceof ApiClientError
          ? error.message
          : i18n.global.t('home.wishlistFailedFallback')

      toast.error(message)
    }
  }

  function resetWishlist(): void {
    memberWishlistStore.wishlist = []
  }

  async function openProduct(slug: string): Promise<void> {
    await router.push(`/products/${slug}`)
  }

  return {
    setWishlist,
    loadWishlist,
    toggleWishlist,
    resetWishlist,
    openProduct,
  }
}
