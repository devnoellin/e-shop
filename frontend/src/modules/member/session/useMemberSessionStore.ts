import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import type { AuthUserDto } from '../member.types'

/**
 * 會員登入工作階段與權限純狀態 Store（零函式、零副作用）。
 */
export const useMemberSessionStore = defineStore('member-session', () => {
  const accessToken = ref<string | null>(null)
  const currentUser = ref<AuthUserDto | null>(null)

  const isAuthenticated = computed(() => Boolean(currentUser.value && accessToken.value))
  const isAdmin = computed(() => currentUser.value?.role === 'Admin')

  return {
    accessToken,
    currentUser,
    isAuthenticated,
    isAdmin,
  }
})
