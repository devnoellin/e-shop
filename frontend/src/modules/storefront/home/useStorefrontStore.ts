import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type {
  CategoryDto,
  CouponDto,
  HeroBannerDto,
  MarqueeDto,
  ProductSummaryDto,
  StorefrontUiState,
} from '../storefront.types'
import { createInitialStorefrontUiState } from '../storefrontFormatters'

/**
 * 前台首頁輪播、精選商品與行動選單純狀態 Store（零函式、零副作用）。
 */
export const useStorefrontStore = defineStore('storefront', () => {
  const marquees = ref<MarqueeDto[]>([])
  const banners = ref<HeroBannerDto[]>([])
  const categories = ref<CategoryDto[]>([])
  const featuredProducts = ref<ProductSummaryDto[]>([])
  const highlightCoupons = ref<CouponDto[]>([])
  const activeCategorySlug = ref('all')
  const isLoading = ref(false)
  const isLoaded = ref(false)
  const uiState = reactive<StorefrontUiState>(createInitialStorefrontUiState())

  const totalSlides = computed(() => banners.value.length)
  const currentIndex = computed(() => uiState.heroSlideIndex)
  const activeBanner = computed<HeroBannerDto | null>(
    () => banners.value[uiState.heroSlideIndex] ?? null,
  )
  const filteredFeaturedProducts = computed<ProductSummaryDto[]>(() => {
    if (activeCategorySlug.value === 'all') {
      return featuredProducts.value
    }

    return featuredProducts.value.filter(
      (product) => product.categorySlug === activeCategorySlug.value,
    )
  })

  return {
    marquees,
    banners,
    categories,
    featuredProducts,
    highlightCoupons,
    activeCategorySlug,
    isLoading,
    isLoaded,
    uiState,
    totalSlides,
    currentIndex,
    activeBanner,
    filteredFeaturedProducts,
  }
})
