import { ref } from 'vue'
import { defineStore } from 'pinia'
import type { AdminOverviewDto } from './adminOverview.types'

/**
 * 後台營運總覽純狀態 Store（零函式、零副作用）。
 */
export const useAdminOverviewStore = defineStore('adminOverview', () => {
  const overview = ref<AdminOverviewDto | null>(null)
  const isLoading = ref(false)

  return {
    overview,
    isLoading,
  }
})
