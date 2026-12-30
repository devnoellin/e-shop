<script setup lang="ts">
import { onMounted } from 'vue'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiTable from '@/components/table/UiTable.vue'
import { formatDateTime } from '@/core/utils/format'
import { useAdminMembersAction } from './useAdminMembersAction'
import { useAdminMembersStore } from './useAdminMembersStore'

const { t } = useI18n()
const adminMembersStore = useAdminMembersStore()
const adminMembersAction = useAdminMembersAction()
const { memberColumns } = adminMembersAction

onMounted(() => {
  void adminMembersAction.loadMembers()
})
</script>

<template>
  <div class="space-y-6">
    <div>
      <h1 class="font-serif text-3xl text-content-primary">{{ t('admin.navMembers') }}</h1>
    </div>

    <UiTable
      :columns="memberColumns"
      :rows="adminMembersStore.members"
      row-key="id"
      :is-loading="adminMembersStore.isLoading"
    >
      <template #cell-role="{ row }">
        <UiBadge :tone="row.role === 'Admin' ? 'accent' : 'neutral'">
          {{ row.role }}
        </UiBadge>
      </template>
      <template #cell-isActive="{ row }">
        <UiBadge :tone="row.isActive ? 'success' : 'danger'">
          {{ row.isActive ? t('admin.statusActive') : t('admin.statusInactive') }}
        </UiBadge>
      </template>
      <template #cell-createdAt="{ row }">
        <span class="numeric text-xs text-content-muted">
          {{ formatDateTime(row.createdAt) }}
        </span>
      </template>
      <template #cell-actions="{ row }">
        <div class="flex justify-end gap-2">
          <UiButton
            size="sm"
            variant="secondary"
            @click="adminMembersAction.toggleMemberRole(row)"
          >
            {{ t('admin.toggleRole') }}
          </UiButton>
          <UiButton
            size="sm"
            variant="secondary"
            @click="adminMembersAction.toggleMemberStatus(row)"
          >
            {{ t('admin.toggleStatus') }}
          </UiButton>
        </div>
      </template>
    </UiTable>
  </div>
</template>
