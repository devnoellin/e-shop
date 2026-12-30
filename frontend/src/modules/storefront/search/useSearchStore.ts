import { ref } from 'vue'
import { defineStore } from 'pinia'

/**
 * 全站即時搜尋浮層純狀態 Store（零函式、零副作用）。
 */
export const useSearchStore = defineStore('storefrontSearch', () => {
  const isSearchOpen = ref(false)
  const searchKeyword = ref('')

  return {
    isSearchOpen,
    searchKeyword,
  }
})
