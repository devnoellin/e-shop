export type { ProductSummaryDto, ProductVariantDto } from '@/api/apiTypes'

/** 後台新增商品表單狀態 */
export interface ProductCreateFormState {
  nameZh: string
  nameEn: string
  slug: string
  categorySlug: string
  basePrice: string
  sku: string
  initialStock: string
}

/** 後台編輯商品草稿狀態 */
export interface ProductEditDraftState {
  nameZh: string
  nameEn: string
  basePrice: string
  isPublished: boolean
  isFeatured: boolean
  variantStockDraft: Record<string, string>
}
