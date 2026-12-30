import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import type { ProductSummaryDto } from '../member.types'

/**
 * 會員商品收藏清單純狀態 Store（零函式、零副作用）。
 */
export const useMemberWishlistStore = defineStore('member-wishlist', () => {
  const wishlist = ref<ProductSummaryDto[]>([])

  const wishlistIdSet = computed(() => new Set(wishlist.value.map((item) => item.id)))

  return {
    wishlist,
    wishlistIdSet,
  }
})
