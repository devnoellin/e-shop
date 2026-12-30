import { loginApi, memberApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberSessionAction } from '@/modules/member/session/useMemberSessionAction'
import { useMemberWishlistAction } from '@/modules/member/wishlist/useMemberWishlistAction'
import { useLoginStore } from './useLoginStore'

export function useLoginAction() {
  const loginStore = useLoginStore()
  const memberSessionAction = useMemberSessionAction()
  const memberWishlistAction = useMemberWishlistAction()
  const cartAction = useCartAction()
  const toast = useToast()

  async function submitLogin(email: string, password: string): Promise<boolean> {
    loginStore.isSubmitting = true
    loginStore.errorMessage = ''

    try {
      const response = await loginApi.login({ email, password })

      memberSessionAction.setSession(response.accessToken, response.user)
      await cartAction.mergeGuestCartAfterAuth()
      const wishlist = await memberApi.getWishlist()

      memberWishlistAction.setWishlist(wishlist)
      toast.success(i18n.global.t('auth.loginSuccess', { name: response.user.displayName }))

      return true
    } catch (error) {
      const message =
        error instanceof ApiClientError ? error.message : i18n.global.t('auth.loginFailedFallback')

      loginStore.errorMessage = message
      toast.error(message)

      return false
    } finally {
      loginStore.isSubmitting = false
    }
  }

  async function logout(): Promise<void> {
    try {
      await loginApi.logout()
    } catch {
      memberSessionAction.clearSession()
    } finally {
      memberSessionAction.clearSession()
      toast.info(i18n.global.t('auth.logoutSuccess'))
    }
  }

  async function submitLoginForm(): Promise<boolean> {
    const isSuccess = await submitLogin(loginStore.form.email, loginStore.form.password)

    if (!isSuccess) {
      return false
    }
    loginStore.form.email = ''
    loginStore.form.password = ''
    loginStore.errorMessage = ''
    const rawRedirect = router.currentRoute.value.query.redirect
    const redirectTarget = typeof rawRedirect === 'string' && rawRedirect ? rawRedirect : '/member'

    await router.push(redirectTarget)

    return true
  }

  async function signInPreviewRole(role: 'member' | 'admin'): Promise<boolean> {
    if (!__APP_PREVIEW_MODE__) {
      return false
    }
    const email = role === 'admin' ? 'admin@example.com' : 'member@example.com'
    const isSuccess = await submitLogin(email, 'preview-session')

    if (!isSuccess) {
      return false
    }
    const rawRedirect = router.currentRoute.value.query.redirect
    const defaultTarget = role === 'admin' ? '/admin' : '/member'
    const redirectTarget =
      typeof rawRedirect === 'string' && rawRedirect ? rawRedirect : defaultTarget

    await router.push(redirectTarget)

    return true
  }

  return {
    isPreviewMode: __APP_PREVIEW_MODE__,
    submitLogin,
    submitLoginForm,
    signInPreviewRole,
    logout,
  }
}
