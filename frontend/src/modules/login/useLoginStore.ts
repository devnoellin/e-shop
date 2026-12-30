import { reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type { LoginFormState } from './login.types'

/**
 * 會員登入表單純狀態 Store（零函式、零副作用）。
 */
export const useLoginStore = defineStore('login', () => {
  const isSubmitting = ref(false)
  const errorMessage = ref('')
  const form = reactive<LoginFormState>({
    email: '',
    password: '',
  })

  return {
    isSubmitting,
    errorMessage,
    form,
  }
})
