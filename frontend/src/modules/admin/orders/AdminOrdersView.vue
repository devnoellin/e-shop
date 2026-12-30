<script setup lang="ts">
import { onMounted } from 'vue'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiTable from '@/components/table/UiTable.vue'
import { formatCurrency, formatDateTime } from '@/core/utils/format'
import { resolveNextOrderStatus, resolveOrderStatusTone } from '@/core/utils/orderStatusHelpers'
import { formatOrderInvoiceSummary } from './adminOrdersFormatters'
import { useAdminOrdersAction } from './useAdminOrdersAction'
import { useAdminOrdersStore } from './useAdminOrdersStore'

const { t } = useI18n()
const adminOrdersStore = useAdminOrdersStore()
const adminOrdersAction = useAdminOrdersAction()
const { orderColumns } = adminOrdersAction

onMounted(() => {
  void adminOrdersAction.loadOrders()
})
</script>

<template>
  <div class="space-y-6">
    <h1 class="font-serif text-3xl text-content-primary">{{ t('admin.navOrders') }}</h1>

    <UiTable
      :columns="orderColumns"
      :rows="adminOrdersStore.orders"
      row-key="orderNumber"
      :is-loading="adminOrdersStore.isLoading"
      :empty-text="t('member.noOrders')"
    >
      <template #cell-orderNumber="{ row }">
        <div>
          <p class="numeric font-medium">{{ row.orderNumber }}</p>
          <p
            v-if="row.returnReason"
            class="mt-0.5 text-[11px] text-status-warning"
          >
            {{ row.returnReason }}
          </p>
        </div>
      </template>
      <template #cell-invoice="{ row }">
        <span class="numeric text-xs text-content-secondary">
          {{ formatOrderInvoiceSummary(row, t) }}
        </span>
      </template>
      <template #cell-status="{ row }">
        <UiBadge :tone="resolveOrderStatusTone(row.status)">
          {{ t(`orderStatus.${row.status}`) }}
        </UiBadge>
      </template>
      <template #cell-grandTotal="{ row }">
        <span class="numeric font-medium">
          {{ formatCurrency(row.grandTotal) }}
        </span>
      </template>
      <template #cell-createdAt="{ row }">
        <span class="numeric text-xs text-content-muted">
          {{ formatDateTime(row.createdAt) }}
        </span>
      </template>
      <template #cell-actions="{ row }">
        <div class="flex justify-end gap-2">
          <template v-if="row.status === 'ReturnRequested'">
            <UiButton
              size="sm"
              variant="accent"
              @click="adminOrdersAction.approveReturn(row.orderNumber)"
            >
              {{ t('admin.approveReturn') }}
            </UiButton>
            <UiButton
              size="sm"
              variant="secondary"
              @click="adminOrdersAction.rejectReturn(row.orderNumber)"
            >
              {{ t('admin.rejectReturn') }}
            </UiButton>
          </template>
          <UiButton
            v-else-if="resolveNextOrderStatus(row.status)"
            size="sm"
            variant="secondary"
            @click="adminOrdersAction.advanceOrderStatus(row)"
          >
            {{ t('admin.advanceStatus') }}
          </UiButton>
        </div>
      </template>
    </UiTable>
  </div>
</template>
