import { ref } from 'vue'
import { defineStore } from 'pinia'
import type { OrderDto } from './adminOrders.types'

/**
 * 後台訂單管理純狀態 Store（零函式、零副作用）。
 */
export const useAdminOrdersStore = defineStore('adminOrders', () => {
  const orders = ref<OrderDto[]>([])
  const isLoading = ref(false)

  return {
    orders,
    isLoading,
  }
})
