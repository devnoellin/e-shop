import { memberApi } from '@/api'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { notifyMemberError } from '../memberErrorHelper'
import { useMemberSessionAction } from '../session/useMemberSessionAction'
import { useMemberSessionStore } from '../session/useMemberSessionStore'
import { useMemberProfileStore } from './useMemberProfileStore'

/** 會員個人資料與密碼變更 Action 協調器 */
export function useMemberProfileAction() {
  const memberProfileStore = useMemberProfileStore()
  const memberSessionStore = useMemberSessionStore()
  const memberSessionAction = useMemberSessionAction()
  const toast = useToast()

  function hydrateProfileForm(): void {
    if (!memberSessionStore.currentUser) {
      return
    }
    memberProfileStore.profileForm.displayName = memberSessionStore.currentUser.displayName
    memberProfileStore.profileForm.phone = memberSessionStore.currentUser.phone
  }

  async function loadProfile(): Promise<void> {
    if (!memberSessionStore.isAuthenticated) {
      return
    }

    try {
      const user = await memberApi.getProfile()

      memberSessionAction.setCurrentUser(user)
      hydrateProfileForm()
    } catch (error) {
      notifyMemberError(toast, error)
    }
  }

  async function updateProfile(displayName: string, phone: string): Promise<boolean> {
    try {
      const updatedUser = await memberApi.updateProfile({ displayName, phone })

      memberSessionAction.setCurrentUser(updatedUser)
      toast.success(i18n.global.t('member.profileUpdated'))

      return true
    } catch (error) {
      notifyMemberError(toast, error)

      return false
    }
  }

  async function changePassword(currentPassword: string, newPassword: string): Promise<boolean> {
    try {
      await memberApi.changePassword({ currentPassword, newPassword })
      toast.success(i18n.global.t('member.passwordUpdated'))

      return true
    } catch (error) {
      notifyMemberError(toast, error)

      return false
    }
  }

  async function submitProfileForm(): Promise<void> {
    await updateProfile(
      memberProfileStore.profileForm.displayName,
      memberProfileStore.profileForm.phone,
    )
  }

  async function submitPasswordForm(): Promise<void> {
    const isOk = await changePassword(
      memberProfileStore.passwordForm.currentPassword,
      memberProfileStore.passwordForm.newPassword,
    )

    if (isOk) {
      memberProfileStore.passwordForm.currentPassword = ''
      memberProfileStore.passwordForm.newPassword = ''
    }
  }

  return {
    hydrateProfileForm,
    loadProfile,
    updateProfile,
    changePassword,
    submitProfileForm,
    submitPasswordForm,
  }
}
