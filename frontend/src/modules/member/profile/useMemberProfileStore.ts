import { reactive } from 'vue'
import { defineStore } from 'pinia'
import type { MemberPasswordFormState, MemberProfileFormState } from '../member.types'

/**
 * 會員個人資料與密碼變更表單純狀態 Store（零函式、零副作用）。
 */
export const useMemberProfileStore = defineStore('member-profile', () => {
  const profileForm = reactive<MemberProfileFormState>({ displayName: '', phone: '' })
  const passwordForm = reactive<MemberPasswordFormState>({ currentPassword: '', newPassword: '' })

  return {
    profileForm,
    passwordForm,
  }
})
