import { computed, watch } from 'vue'
import { useRoute } from 'vue-router'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useStorefrontStore } from '../home/useStorefrontStore'
import type { ProductSummaryDto } from '../storefront.types'
import { filterInstantSearchProducts } from '../storefrontFormatters'
import { useSearchStore } from './useSearchStore'

/** 全站即時搜尋浮層開關、熱門詞、即時商品比對與送出導覽 Action 協調器 */
export function useSearchAction() {
  const searchStore = useSearchStore()
  const storefrontStore = useStorefrontStore()

  const popularKeywords = computed(() =>
    i18n.global
      .t('nav.searchPopularKeywords')
      .split(',')
      .map((word) => word.trim())
      .filter(Boolean),
  )

  const instantSearchMatches = computed<ProductSummaryDto[]>(() =>
    filterInstantSearchProducts(storefrontStore.featuredProducts, searchStore.searchKeyword),
  )

  function toggleSearch(): void {
    searchStore.isSearchOpen = !searchStore.isSearchOpen
  }

  function closeSearch(): void {
    searchStore.isSearchOpen = false
  }

  function setSearchKeyword(keyword: string): void {
    searchStore.searchKeyword = keyword
  }

  function bindSearchRouteSync(): void {
    const route = useRoute()

    watch(
      () => route.fullPath,
      () => {
        closeSearch()
      },
    )
  }

  async function submitSearch(): Promise<void> {
    const trimmed = searchStore.searchKeyword.trim()

    searchStore.isSearchOpen = false
    await router.push({ path: '/shop', query: trimmed ? { keyword: trimmed } : {} })
  }

  async function selectProduct(slug: string): Promise<void> {
    searchStore.isSearchOpen = false
    await router.push(`/products/${slug}`)
  }

  return {
    popularKeywords,
    instantSearchMatches,
    toggleSearch,
    closeSearch,
    setSearchKeyword,
    bindSearchRouteSync,
    submitSearch,
    selectProduct,
  }
}
