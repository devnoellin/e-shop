import { watch } from 'vue'
import { useRoute } from 'vue-router'
import { catalogApi, type ProductFilterParams } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useCatalogListStore } from './useCatalogListStore'

type CatalogListStoreInstance = ReturnType<typeof useCatalogListStore>

function createCatalogFilterRouteActions(catalogListStore: CatalogListStoreInstance) {
  async function applyFilters(): Promise<void> {
    await router.replace({ path: '/shop', query: catalogListStore.routeFilterQuery })
  }

  async function selectCategory(slug: string): Promise<void> {
    catalogListStore.filterState.selectedCategory = slug
    await router.replace({ path: '/shop', query: catalogListStore.routeFilterQuery })
  }

  async function resetFilters(): Promise<void> {
    catalogListStore.filterState.selectedCategory = 'all'
    catalogListStore.filterState.keyword = ''
    catalogListStore.filterState.sortBy = 'newest'
    catalogListStore.filterState.priceRange = 'all'
    catalogListStore.filterState.isInStockOnly = false
    await router.replace({ path: '/shop' })
  }

  async function openProduct(slug: string): Promise<void> {
    await router.push(`/products/${slug}`)
  }

  return {
    applyFilters,
    selectCategory,
    resetFilters,
    openProduct,
  }
}

/** 商品目錄清單篩選與查詢 Action 協調器 */
export function useCatalogListAction() {
  const catalogListStore = useCatalogListStore()
  const toast = useToast()

  async function loadCategories(): Promise<void> {
    if (catalogListStore.categories.length > 0) {
      return
    }

    try {
      catalogListStore.categories = await catalogApi.getCategories()
    } catch (error) {
      const message =
        error instanceof ApiClientError
          ? error.message
          : i18n.global.t('catalog.loadCategoriesFailed')

      toast.error(message)
    }
  }

  async function queryProducts(params: ProductFilterParams): Promise<void> {
    catalogListStore.isLoading = true

    try {
      catalogListStore.products = await catalogApi.queryProducts(params)
    } catch (error) {
      const message =
        error instanceof ApiClientError
          ? error.message
          : i18n.global.t('catalog.loadProductsFailed')

      toast.error(message)
    } finally {
      catalogListStore.isLoading = false
    }
  }

  async function syncFromRouteAndFetch(query: Record<string, unknown>): Promise<void> {
    const category = typeof query.category === 'string' ? query.category : 'all'
    const keyword = typeof query.keyword === 'string' ? query.keyword : ''
    const sortBy = typeof query.sort === 'string' ? query.sort : 'newest'

    catalogListStore.filterState.selectedCategory = category
    catalogListStore.filterState.keyword = keyword
    catalogListStore.filterState.sortBy = sortBy
    await queryProducts({
      category: catalogListStore.filterState.selectedCategory,
      keyword: catalogListStore.filterState.keyword,
      sort: catalogListStore.filterState.sortBy,
    })
  }

  async function initializeProductList(query: Record<string, unknown>): Promise<void> {
    await loadCategories()
    await syncFromRouteAndFetch(query)
  }

  function bindProductListRouteSync(): void {
    const route = useRoute()

    watch(
      () => route.query,
      (query) => {
        void syncFromRouteAndFetch(query)
      },
    )
  }

  return {
    loadCategories,
    queryProducts,
    syncFromRouteAndFetch,
    initializeProductList,
    bindProductListRouteSync,
    ...createCatalogFilterRouteActions(catalogListStore),
  }
}
