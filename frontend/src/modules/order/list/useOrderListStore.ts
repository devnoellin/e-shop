import { ref } from 'vue'
import { defineStore } from 'pinia'
import type { OrderDto } from '../order.types'

/**
 * 會員訂單清單純狀態 Store（零函式、零副作用）。
 */
export const useOrderListStore = defineStore('order-list', () => {
  const orders = ref<OrderDto[]>([])
  const isLoading = ref(false)

  return {
    orders,
    isLoading,
  }
})
