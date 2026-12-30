import { httpClient } from '@/core/http/httpClient'
import type { CartSummaryDto } from './apiTypes'

export interface AddCartItemPayload {
  productId: string
  variantId: string
  quantity: number
}

export const cartApi = {
  getCart(): Promise<CartSummaryDto> {
    return httpClient.get<CartSummaryDto>('/cart')
  },
  addItem(payload: AddCartItemPayload): Promise<CartSummaryDto> {
    return httpClient.post<CartSummaryDto>('/cart/items', payload)
  },
  updateItem(variantId: string, quantity: number): Promise<CartSummaryDto> {
    return httpClient.put<CartSummaryDto>(`/cart/items/${variantId}`, { quantity })
  },
  removeItem(variantId: string): Promise<CartSummaryDto> {
    return httpClient.delete<CartSummaryDto>(`/cart/items/${variantId}`)
  },
  mergeItems(items: AddCartItemPayload[]): Promise<CartSummaryDto> {
    return httpClient.post<CartSummaryDto>('/cart/merge', { items })
  },
}
