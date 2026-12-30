<script setup lang="ts">
import { onMounted } from 'vue'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiTable from '@/components/table/UiTable.vue'
import { formatCurrency, formatDateTime } from '@/core/utils/format'
import { useAdminOverviewAction } from './useAdminOverviewAction'
import { useAdminOverviewStore } from './useAdminOverviewStore'

const { t } = useI18n()
const adminOverviewStore = useAdminOverviewStore()
const adminOverviewAction = useAdminOverviewAction()
const { overviewOrderColumns, overviewStockColumns } = adminOverviewAction

onMounted(() => {
  void adminOverviewAction.loadOverview()
})
</script>

<template>
  <div class="space-y-8">
    <div>
      <h1 class="font-serif text-3xl text-content-primary">{{ t('admin.navOverview') }}</h1>
      <p class="mt-1 text-xs text-content-secondary">{{ t('admin.subtitle') }}</p>
    </div>

    <!-- KPI Cards -->
    <div v-if="adminOverviewStore.overview" class="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
      <div class="border border-line bg-surface-card p-6">
        <p class="text-[11px] uppercase tracking-[0.14em] text-content-muted">{{ t('admin.kpiRevenue') }}</p>
        <p class="numeric mt-3 text-2xl font-medium text-content-primary">
          {{ formatCurrency(adminOverviewStore.overview.totalRevenue) }}
        </p>
      </div>
      <div class="border border-line bg-surface-card p-6">
        <p class="text-[11px] uppercase tracking-[0.14em] text-content-muted">{{ t('admin.kpiOrders') }}</p>
        <p class="numeric mt-3 text-2xl font-medium text-content-primary">
          {{ adminOverviewStore.overview.totalOrders }}
        </p>
      </div>
      <div class="border border-line bg-surface-card p-6">
        <p class="text-[11px] uppercase tracking-[0.14em] text-content-muted">{{ t('admin.kpiMembers') }}</p>
        <p class="numeric mt-3 text-2xl font-medium text-content-primary">
          {{ adminOverviewStore.overview.totalMembers }}
        </p>
      </div>
      <div class="border border-line bg-surface-card p-6">
        <p class="text-[11px] uppercase tracking-[0.14em] text-content-muted">{{ t('admin.kpiLowStock') }}</p>
        <p class="numeric mt-3 text-2xl font-medium text-accent">
          {{ adminOverviewStore.overview.lowStockCount }}
        </p>
      </div>
    </div>

    <div v-if="adminOverviewStore.overview" class="grid grid-cols-1 gap-8 xl:grid-cols-12">
      <div class="space-y-3 xl:col-span-7">
        <h2 class="gallery-section-title">{{ t('admin.recentOrders') }}</h2>
        <UiTable
          :columns="overviewOrderColumns"
          :rows="adminOverviewStore.overview.recentOrders"
          row-key="orderNumber"
          :empty-text="t('member.noOrders')"
        >
          <template #cell-orderNumber="{ row }">
            <span class="numeric font-medium">{{ row.orderNumber }}</span>
          </template>
          <template #cell-status="{ row }">
            <UiBadge tone="neutral">{{ t(`orderStatus.${row.status}`) }}</UiBadge>
          </template>
          <template #cell-grandTotal="{ row }">
            <span class="numeric">{{ formatCurrency(row.grandTotal) }}</span>
          </template>
          <template #cell-createdAt="{ row }">
            <span class="numeric text-xs text-content-muted">
              {{ formatDateTime(row.createdAt) }}
            </span>
          </template>
        </UiTable>
      </div>

      <div class="space-y-3 xl:col-span-5">
        <h2 class="gallery-section-title">{{ t('admin.lowStockAlerts') }}</h2>
        <UiTable
          :columns="overviewStockColumns"
          :rows="adminOverviewStore.overview.lowStockItems"
          row-key="variantId"
          empty-text="—"
        >
          <template #cell-stockQuantity="{ row }">
            <UiBadge tone="warning">
              <span class="numeric">{{ row.stockQuantity }}</span>
            </UiBadge>
          </template>
        </UiTable>
      </div>
    </div>
  </div>
</template>
