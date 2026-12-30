import { watch } from 'vue'
import { useRoute } from 'vue-router'
import { catalogApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useCartAction } from '@/modules/cart/useCartAction'
import type { ProductDetailDto } from '../catalog.types'
import { useCatalogDetailStore } from './useCatalogDetailStore'

type CatalogDetailStoreInstance = ReturnType<typeof useCatalogDetailStore>
type CartActionInstance = ReturnType<typeof useCartAction>

function applyActiveDetailToStore(
  catalogDetailStore: CatalogDetailStoreInstance,
  detail: ProductDetailDto | null,
): void {
  catalogDetailStore.activeDetail = detail
  catalogDetailStore.detailSelection.selectedVariantId = detail?.variants[0]?.id ?? ''
  catalogDetailStore.detailSelection.activeImageIndex = 0
  catalogDetailStore.detailSelection.isLightboxOpen = false
  catalogDetailStore.detailSelection.quantity = 1
}

function createCatalogDetailSelectionActions(
  catalogDetailStore: CatalogDetailStoreInstance,
  cartAction: CartActionInstance,
) {
  function selectVariant(variantId: string): void {
    catalogDetailStore.detailSelection.selectedVariantId = variantId
  }

  function selectGalleryImage(index: number): void {
    catalogDetailStore.detailSelection.activeImageIndex = index
  }

  function openLightbox(): void {
    catalogDetailStore.detailSelection.isLightboxOpen = true
  }

  function closeLightbox(): void {
    catalogDetailStore.detailSelection.isLightboxOpen = false
  }

  function decrementQuantity(): void {
    catalogDetailStore.detailSelection.quantity = Math.max(
      1,
      catalogDetailStore.detailSelection.quantity - 1,
    )
  }

  function incrementQuantity(): void {
    const maxStock = catalogDetailStore.activeVariant?.stockQuantity ?? 1

    catalogDetailStore.detailSelection.quantity = Math.min(
      maxStock,
      catalogDetailStore.detailSelection.quantity + 1,
    )
  }

  function addActiveDetailToCart(): void {
    if (!catalogDetailStore.activeDetail || !catalogDetailStore.activeVariant) {
      return
    }
    void cartAction.addToCart(
      catalogDetailStore.activeDetail,
      catalogDetailStore.activeVariant,
      catalogDetailStore.detailSelection.quantity,
      true,
    )
  }

  return {
    selectVariant,
    selectGalleryImage,
    openLightbox,
    closeLightbox,
    decrementQuantity,
    incrementQuantity,
    addActiveDetailToCart,
  }
}

/** 商品詳情載入、規格選擇與加入購物車 Action 協調器 */
export function useCatalogDetailAction() {
  const catalogDetailStore = useCatalogDetailStore()
  const cartAction = useCartAction()
  const toast = useToast()

  async function loadProductDetail(slug: string): Promise<void> {
    if (!slug) {
      return
    }
    catalogDetailStore.isLoading = true
    applyActiveDetailToStore(catalogDetailStore, null)

    try {
      const detail = await catalogApi.getBySlug(slug)

      applyActiveDetailToStore(catalogDetailStore, detail)
    } catch (error) {
      const message =
        error instanceof ApiClientError ? error.message : i18n.global.t('catalog.loadDetailFailed')

      toast.error(message)
    } finally {
      catalogDetailStore.isLoading = false
    }
  }

  function bindProductDetailRouteSync(): void {
    const route = useRoute()

    watch(
      () => route.params.slug,
      (slug) => {
        void loadProductDetail(String(slug ?? ''))
      },
    )
  }

  async function openProduct(slug: string): Promise<void> {
    await router.push(`/products/${slug}`)
  }

  return {
    loadProductDetail,
    bindProductDetailRouteSync,
    openProduct,
    ...createCatalogDetailSelectionActions(catalogDetailStore, cartAction),
  }
}
