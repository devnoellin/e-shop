import { computed } from 'vue'
import {
  adminApi,
  type AdminCreateProductPayload,
  type AdminUpdateProductPayload,
} from '@/api'
import type { UiTableColumn } from '@/components/table/UiTable.vue'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import type { ProductSummaryDto } from './adminProducts.types'
import { buildCreateProductPayload } from './adminProductsFormBuilders'
import { useAdminProductsStore } from './useAdminProductsStore'

type AdminProductsStoreInstance = ReturnType<typeof useAdminProductsStore>
type ToastInstance = ReturnType<typeof useToast>

function notifyAdminProductsError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('admin.actionFailed')

  toast.error(message)
}

function createAdminProductApiActions(
  productsStore: AdminProductsStoreInstance,
  toast: ToastInstance,
) {
  async function loadProducts(): Promise<void> {
    productsStore.isLoading = true

    try {
      productsStore.products = await adminApi.getProducts()
    } catch (error) {
      notifyAdminProductsError(toast, error)
    } finally {
      productsStore.isLoading = false
    }
  }

  async function createProduct(payload: AdminCreateProductPayload): Promise<boolean> {
    try {
      await adminApi.createProduct(payload)
      await loadProducts()
      toast.success(i18n.global.t('admin.savedSuccess'))

      return true
    } catch (error) {
      notifyAdminProductsError(toast, error)

      return false
    }
  }

  async function updateProduct(id: string, payload: AdminUpdateProductPayload): Promise<void> {
    try {
      await adminApi.updateProduct(id, payload)
      await loadProducts()
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminProductsError(toast, error)
    }
  }

  async function adjustStock(variantId: string, stockQuantity: number): Promise<void> {
    try {
      await adminApi.adjustStock(variantId, stockQuantity)
      await loadProducts()
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminProductsError(toast, error)
    }
  }

  return { loadProducts, createProduct, updateProduct, adjustStock }
}

function populateProductEditDraft(
  productsStore: AdminProductsStoreInstance,
  product: ProductSummaryDto,
): void {
  productsStore.editingProduct = product
  productsStore.productEditDraft.nameZh = product.nameZh
  productsStore.productEditDraft.nameEn = product.nameEn
  productsStore.productEditDraft.basePrice = String(product.basePrice)
  productsStore.productEditDraft.isPublished = product.isPublished
  productsStore.productEditDraft.isFeatured = product.isFeatured
  const nextDraft: Record<string, string> = {}

  for (const variant of product.variants) {
    nextDraft[variant.id] = String(variant.stockQuantity)
  }
  productsStore.productEditDraft.variantStockDraft = nextDraft
}

function createAdminProductUiActions(
  productsStore: AdminProductsStoreInstance,
  productApiActions: ReturnType<typeof createAdminProductApiActions>,
) {
  function openProductCreateModal(): void {
    productsStore.isProductCreateModalOpen = true
  }

  function closeProductCreateModal(): void {
    productsStore.isProductCreateModalOpen = false
  }

  function openProductEditModal(product: ProductSummaryDto): void {
    populateProductEditDraft(productsStore, product)
  }

  function closeProductEditModal(): void {
    productsStore.editingProduct = null
  }

  async function submitCreateProduct(): Promise<void> {
    const isOk = await productApiActions.createProduct(
      buildCreateProductPayload(productsStore.productCreateForm),
    )

    if (isOk) {
      productsStore.isProductCreateModalOpen = false
      productsStore.productCreateForm.nameZh = ''
      productsStore.productCreateForm.nameEn = ''
      productsStore.productCreateForm.slug = ''
      productsStore.productCreateForm.sku = ''
    }
  }

  async function submitProductEdit(): Promise<void> {
    const target = productsStore.editingProduct

    if (!target) {
      return
    }
    const draft = productsStore.productEditDraft

    await productApiActions.updateProduct(target.id, {
      nameZh: draft.nameZh,
      nameEn: draft.nameEn,
      basePrice: Number(draft.basePrice) || target.basePrice,
      isPublished: draft.isPublished,
      isFeatured: draft.isFeatured,
    })
    for (const variant of target.variants) {
      const nextStock = Number(draft.variantStockDraft[variant.id])

      if (Number.isFinite(nextStock) && nextStock >= 0 && nextStock !== variant.stockQuantity) {
        await productApiActions.adjustStock(variant.id, nextStock)
      }
    }
    productsStore.editingProduct = null
  }

  function toggleProductPublish(product: ProductSummaryDto): void {
    void productApiActions.updateProduct(product.id, {
      nameZh: product.nameZh,
      nameEn: product.nameEn,
      basePrice: product.basePrice,
      isPublished: !product.isPublished,
      isFeatured: product.isFeatured,
    })
  }

  return {
    openProductCreateModal,
    closeProductCreateModal,
    openProductEditModal,
    closeProductEditModal,
    submitCreateProduct,
    submitProductEdit,
    toggleProductPublish,
  }
}

export function useAdminProductsAction() {
  const productsStore = useAdminProductsStore()
  const toast = useToast()

  const productColumns = computed<UiTableColumn[]>(() => [
    { key: 'nameZh', label: i18n.global.t('admin.productName') },
    { key: 'categorySlug', label: i18n.global.t('admin.productCategory') },
    { key: 'basePrice', label: i18n.global.t('admin.productPrice'), align: 'right' },
    { key: 'totalStock', label: i18n.global.t('admin.productStock'), align: 'right' },
    { key: 'isPublished', label: i18n.global.t('admin.productPublished') },
    { key: 'actions', label: i18n.global.t('member.orderAction'), align: 'right' },
  ])

  const productApiActions = createAdminProductApiActions(productsStore, toast)

  return {
    productColumns,
    ...productApiActions,
    ...createAdminProductUiActions(productsStore, productApiActions),
  }
}
