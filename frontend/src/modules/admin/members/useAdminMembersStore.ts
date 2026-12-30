import { ref } from 'vue'
import { defineStore } from 'pinia'
import type { AdminMemberDto } from './adminMembers.types'

/**
 * 後台會員管理純狀態 Store（零函式、零副作用）。
 */
export const useAdminMembersStore = defineStore('adminMembers', () => {
  const members = ref<AdminMemberDto[]>([])
  const isLoading = ref(false)

  return {
    members,
    isLoading,
  }
})
