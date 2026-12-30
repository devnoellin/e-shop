import { ref } from 'vue'
import { defineStore } from 'pinia'

/**
 * 會員中心頁籤外殼純狀態 Store（零函式、零副作用）。
 */
export const useMemberCenterStore = defineStore('member-center', () => {
  const activeTab = ref('profile')
  const isLoading = ref(false)

  return {
    activeTab,
    isLoading,
  }
})
