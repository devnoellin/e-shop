import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type { CatalogFilterState, CategoryDto, ProductSummaryDto } from '../catalog.types'
import { matchesCatalogFilter } from '../catalogFormatters'

/**
 * 商品目錄清單與篩選純狀態 Store（零函式、零副作用）。
 */
export const useCatalogListStore = defineStore('catalog-list', () => {
  const categories = ref<CategoryDto[]>([])
  const products = ref<ProductSummaryDto[]>([])
  const isLoading = ref(false)
  const filterState = reactive<CatalogFilterState>({
    selectedCategory: 'all',
    keyword: '',
    sortBy: 'newest',
    priceRange: 'all',
    isInStockOnly: false,
  })

  const displayedProducts = computed<ProductSummaryDto[]>(() =>
    products.value.filter((product) => matchesCatalogFilter(product, filterState)),
  )
  const routeFilterQuery = computed<Record<string, string>>(() => ({
    ...(filterState.selectedCategory !== 'all' ? { category: filterState.selectedCategory } : {}),
    ...(filterState.keyword.trim() ? { keyword: filterState.keyword.trim() } : {}),
    ...(filterState.sortBy !== 'newest' ? { sort: filterState.sortBy } : {}),
  }))

  return {
    categories,
    products,
    isLoading,
    filterState,
    displayedProducts,
    routeFilterQuery,
  }
})
