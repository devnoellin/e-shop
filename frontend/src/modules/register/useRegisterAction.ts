import { registerApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberSessionAction } from '@/modules/member/session/useMemberSessionAction'
import type { RegisterPayload } from './register.types'
import { useRegisterStore } from './useRegisterStore'

export function useRegisterAction() {
  const registerStore = useRegisterStore()
  const memberSessionAction = useMemberSessionAction()
  const cartAction = useCartAction()
  const toast = useToast()

  async function submitRegister(payload: RegisterPayload): Promise<boolean> {
    registerStore.isSubmitting = true
    registerStore.errorMessage = ''

    try {
      const response = await registerApi.register(payload)

      memberSessionAction.setSession(response.accessToken, response.user)
      await cartAction.mergeGuestCartAfterAuth()
      toast.success(i18n.global.t('auth.registerSuccess'))

      return true
    } catch (error) {
      const message =
        error instanceof ApiClientError
          ? error.message
          : i18n.global.t('auth.registerFailedFallback')

      registerStore.errorMessage = message
      toast.error(message)

      return false
    } finally {
      registerStore.isSubmitting = false
    }
  }

  async function submitRegisterForm(): Promise<boolean> {
    registerStore.validationError = ''
    if (registerStore.form.password !== registerStore.form.confirmPassword) {
      registerStore.validationError = i18n.global.t('auth.passwordMismatch')

      return false
    }
    const isSuccess = await submitRegister({
      displayName: registerStore.form.displayName,
      email: registerStore.form.email,
      phone: registerStore.form.phone,
      password: registerStore.form.password,
    })

    if (isSuccess) {
      registerStore.form.displayName = ''
      registerStore.form.email = ''
      registerStore.form.phone = ''
      registerStore.form.password = ''
      registerStore.form.confirmPassword = ''
      registerStore.errorMessage = ''
      registerStore.validationError = ''
      await router.push('/member')
    }

    return isSuccess
  }

  return { submitRegister, submitRegisterForm }
}
