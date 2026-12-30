import { computed } from 'vue'
import { adminApi } from '@/api'
import type { UiTableColumn } from '@/components/table/UiTable.vue'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import type { AdminMemberDto } from './adminMembers.types'
import { useAdminMembersStore } from './useAdminMembersStore'

type ToastInstance = ReturnType<typeof useToast>

function notifyAdminMembersError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('admin.actionFailed')

  toast.error(message)
}

export function useAdminMembersAction() {
  const membersStore = useAdminMembersStore()
  const toast = useToast()

  const memberColumns = computed<UiTableColumn[]>(() => [
    { key: 'displayName', label: i18n.global.t('admin.memberName') },
    { key: 'email', label: i18n.global.t('admin.memberEmail') },
    { key: 'role', label: i18n.global.t('admin.memberRole') },
    { key: 'isActive', label: i18n.global.t('admin.memberStatus') },
    { key: 'createdAt', label: i18n.global.t('admin.memberJoined') },
    { key: 'actions', label: i18n.global.t('member.orderAction'), align: 'right' },
  ])

  async function loadMembers(): Promise<void> {
    membersStore.isLoading = true

    try {
      membersStore.members = await adminApi.getMembers()
    } catch (error) {
      notifyAdminMembersError(toast, error)
    } finally {
      membersStore.isLoading = false
    }
  }

  async function updateMember(
    id: string,
    role: 'Member' | 'Admin',
    isActive: boolean,
  ): Promise<void> {
    try {
      await adminApi.updateMember(id, role, isActive)
      await loadMembers()
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminMembersError(toast, error)
    }
  }

  function toggleMemberStatus(member: AdminMemberDto): void {
    void updateMember(member.id, member.role, !member.isActive)
  }

  function toggleMemberRole(member: AdminMemberDto): void {
    const nextRole = member.role === 'Admin' ? 'Member' : 'Admin'

    void updateMember(member.id, nextRole, member.isActive)
  }

  return {
    memberColumns,
    loadMembers,
    updateMember,
    toggleMemberStatus,
    toggleMemberRole,
  }
}
