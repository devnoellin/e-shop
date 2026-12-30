export type {
  CategoryDto,
  ProductDetailDto,
  ProductSummaryDto,
  ProductVariantDto,
} from '@/api/apiTypes'

/** 商品目錄價格篩選區間 */
export type CatalogPriceRange = 'all' | 'under800' | '800to1500' | 'over1500'

/** 商品目錄列表篩選狀態 */
export interface CatalogFilterState {
  selectedCategory: string
  keyword: string
  sortBy: string
  priceRange: CatalogPriceRange
  isInStockOnly: boolean
}

/** 商品詳情頁規格與畫廊選取狀態 */
export interface ProductDetailSelectionState {
  selectedVariantId: string
  activeImageIndex: number
  isLightboxOpen: boolean
  quantity: number
}

/** 商品詳情畫廊圖片項目 */
export interface CatalogGalleryImage {
  url: string
  label: string
}
