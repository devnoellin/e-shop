import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import type { useToast } from '@/core/toast/toastService'

export type MemberToastInstance = ReturnType<typeof useToast>

export function notifyMemberError(toast: MemberToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('member.loadFailedFallback')

  toast.error(message)
}
