<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiTable from '@/components/table/UiTable.vue'
import { formatCurrency, formatDateTime } from '@/core/utils/format'
import { resolveOrderStatusTone } from '@/core/utils/orderStatusHelpers'
import OrderDetailDrawer from '../detail/OrderDetailDrawer.vue'
import { useOrderDetailAction } from '../detail/useOrderDetailAction'
import { canCancelOrderStatus } from '../orderFormatters'
import { useOrderListAction } from './useOrderListAction'
import { useOrderListStore } from './useOrderListStore'

const { t } = useI18n()
const orderListStore = useOrderListStore()
const orderListAction = useOrderListAction()
const orderDetailAction = useOrderDetailAction()
const { orderColumns } = orderListAction
</script>

<template>
  <div class="mt-8">
    <UiTable
      :columns="orderColumns"
      :rows="orderListStore.orders"
      row-key="orderNumber"
      :empty-text="t('member.noOrders')"
    >
      <template #cell-orderNumber="{ row }">
        <span class="numeric font-medium">{{ row.orderNumber }}</span>
      </template>
      <template #cell-createdAt="{ row }">
        <span class="numeric text-xs text-content-secondary">
          {{ formatDateTime(row.createdAt) }}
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
      <template #cell-action="{ row }">
        <div class="flex justify-end gap-2">
          <UiButton
            size="sm"
            variant="secondary"
            @click="orderDetailAction.openOrderDetail(row)"
          >
            {{ t('member.viewOrderDetail') }}
          </UiButton>
          <UiButton
            v-if="canCancelOrderStatus(row.status)"
            size="sm"
            variant="ghost"
            @click="orderListAction.cancelOrder(row.orderNumber)"
          >
            {{ t('member.cancelOrder') }}
          </UiButton>
        </div>
      </template>
    </UiTable>

    <OrderDetailDrawer />
  </div>
</template>
