import { reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type {
  ProductCreateFormState,
  ProductEditDraftState,
  ProductSummaryDto,
} from './adminProducts.types'
import {
  createInitialProductCreateForm,
  createInitialProductEditDraft,
} from './adminProductsFormBuilders'

/**
 * 後台商品與庫存管理純狀態 Store（零函式、零副作用）。
 */
export const useAdminProductsStore = defineStore('adminProducts', () => {
  const products = ref<ProductSummaryDto[]>([])
  const isLoading = ref(false)
  const isProductCreateModalOpen = ref(false)
  const editingProduct = ref<ProductSummaryDto | null>(null)

  const productCreateForm = reactive<ProductCreateFormState>(createInitialProductCreateForm())
  const productEditDraft = reactive<ProductEditDraftState>(createInitialProductEditDraft())

  return {
    products,
    isLoading,
    isProductCreateModalOpen,
    editingProduct,
    productCreateForm,
    productEditDraft,
  }
})
