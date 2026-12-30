import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import { i18n } from '@/core/i18n'
import type {
  CatalogGalleryImage,
  ProductDetailDto,
  ProductDetailSelectionState,
} from '../catalog.types'
import {
  resolveCategorySceneImage,
  resolveStockBadgeLabel,
  resolveStockBadgeTone,
} from '../catalogFormatters'

/**
 * 商品詳情規格選擇與畫廊純狀態 Store（零函式、零副作用）。
 */
export const useCatalogDetailStore = defineStore('catalog-detail', () => {
  const activeDetail = ref<ProductDetailDto | null>(null)
  const isLoading = ref(false)
  const detailSelection = reactive<ProductDetailSelectionState>({
    selectedVariantId: '',
    activeImageIndex: 0,
    isLightboxOpen: false,
    quantity: 1,
  })

  const activeVariant = computed(() => {
    if (!activeDetail.value) {
      return null
    }

    return (
      activeDetail.value.variants.find(
        (variant) => variant.id === detailSelection.selectedVariantId,
      ) ??
      activeDetail.value.variants[0] ??
      null
    )
  })
  const galleryImages = computed<CatalogGalleryImage[]>(() => {
    if (!activeDetail.value) {
      return []
    }
    const sceneImage = resolveCategorySceneImage(activeDetail.value.categorySlug)

    return [
      { url: activeDetail.value.imageUrl, label: i18n.global.t('catalog.galleryStudio') },
      { url: sceneImage, label: i18n.global.t('catalog.galleryLifestyle') },
    ]
  })
  const activeGalleryImage = computed(
    () => galleryImages.value[detailSelection.activeImageIndex] ?? galleryImages.value[0] ?? null,
  )
  const activeVariantStockTone = computed<'success' | 'warning' | 'danger'>(() =>
    resolveStockBadgeTone(activeVariant.value?.stockQuantity ?? 0),
  )
  const activeVariantStockLabel = computed(() =>
    resolveStockBadgeLabel(activeVariant.value?.stockQuantity ?? 0, i18n.global.t),
  )
  const canAddActiveVariantToCart = computed(() =>
    Boolean(activeVariant.value && activeVariant.value.stockQuantity > 0),
  )

  return {
    activeDetail,
    isLoading,
    detailSelection,
    activeVariant,
    galleryImages,
    activeGalleryImage,
    activeVariantStockTone,
    activeVariantStockLabel,
    canAddActiveVariantToCart,
  }
})
