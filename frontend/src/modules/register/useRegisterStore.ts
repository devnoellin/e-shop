import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type { RegisterFormState } from './register.types'

/**
 * 會員註冊表單純狀態 Store（零函式、零副作用）。
 */
export const useRegisterStore = defineStore('register', () => {
  const isSubmitting = ref(false)
  const errorMessage = ref('')
  const validationError = ref('')
  const form = reactive<RegisterFormState>({
    displayName: '',
    email: '',
    phone: '',
    password: '',
    confirmPassword: '',
  })

  const displayError = computed(() => validationError.value || errorMessage.value)

  return {
    isSubmitting,
    errorMessage,
    validationError,
    displayError,
    form,
  }
})
