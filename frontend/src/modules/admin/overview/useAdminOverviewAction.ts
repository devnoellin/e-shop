import { computed } from 'vue'
import { adminApi } from '@/api'
import type { UiTableColumn } from '@/components/table/UiTable.vue'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { useAdminOverviewStore } from './useAdminOverviewStore'

export function useAdminOverviewAction() {
  const overviewStore = useAdminOverviewStore()
  const toast = useToast()

  const overviewOrderColumns = computed<UiTableColumn[]>(() => [
    { key: 'orderNumber', label: i18n.global.t('member.orderNumber') },
    { key: 'recipientName', label: i18n.global.t('cart.recipientName') },
    { key: 'status', label: i18n.global.t('member.orderStatus') },
    { key: 'grandTotal', label: i18n.global.t('member.orderTotal'), align: 'right' },
    { key: 'createdAt', label: i18n.global.t('member.orderDate'), align: 'right' },
  ])

  const overviewStockColumns = computed<UiTableColumn[]>(() => [
    { key: 'productNameZh', label: i18n.global.t('admin.productName') },
    { key: 'variantLabelZh', label: i18n.global.t('catalog.selectVariant') },
    { key: 'stockQuantity', label: i18n.global.t('admin.productStock'), align: 'right' },
  ])

  async function loadOverview(): Promise<void> {
    overviewStore.isLoading = true

    try {
      overviewStore.overview = await adminApi.getOverview()
    } catch (error) {
      const message =
        error instanceof ApiClientError ? error.message : i18n.global.t('admin.actionFailed')

      toast.error(message)
    } finally {
      overviewStore.isLoading = false
    }
  }

  return {
    loadOverview,
    overviewOrderColumns,
    overviewStockColumns,
  }
}
