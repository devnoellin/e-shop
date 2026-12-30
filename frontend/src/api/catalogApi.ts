import { httpClient } from '@/core/http/httpClient'
import type { CategoryDto, ProductDetailDto, ProductSummaryDto } from './apiTypes'

/** 商品目錄查詢條件參數 */
export interface ProductFilterParams {
  category?: string
  keyword?: string
  sort?: string
  minPrice?: number
  maxPrice?: number
}

/** 商品目錄與詳情查詢 API（對應 catalog/list 與 catalog/detail） */
export const catalogApi = {
  getCategories(): Promise<CategoryDto[]> {
    return httpClient.get<CategoryDto[]>('/products/categories')
  },
  queryProducts(params: ProductFilterParams): Promise<ProductSummaryDto[]> {
    return httpClient.get<ProductSummaryDto[]>('/products', params as Record<string, unknown>)
  },
  getBySlug(slug: string): Promise<ProductDetailDto> {
    return httpClient.get<ProductDetailDto>(`/products/${encodeURIComponent(slug)}`)
  },
}
