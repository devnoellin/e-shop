import { computed } from 'vue'
import { adminApi } from '@/api'
import type { UiTableColumn } from '@/components/table/UiTable.vue'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { resolveNextOrderStatus } from '@/core/utils/orderStatusHelpers'
import type { OrderDto } from './adminOrders.types'
import { useAdminOrdersStore } from './useAdminOrdersStore'

type ToastInstance = ReturnType<typeof useToast>

function notifyAdminOrdersError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('admin.actionFailed')

  toast.error(message)
}

export function useAdminOrdersAction() {
  const ordersStore = useAdminOrdersStore()
  const toast = useToast()

  const orderColumns = computed<UiTableColumn[]>(() => [
    { key: 'orderNumber', label: i18n.global.t('member.orderNumber') },
    { key: 'recipientName', label: i18n.global.t('cart.recipientName') },
    { key: 'invoice', label: i18n.global.t('cart.invoiceTitle') },
    { key: 'status', label: i18n.global.t('member.orderStatus') },
    { key: 'grandTotal', label: i18n.global.t('member.orderTotal'), align: 'right' },
    { key: 'createdAt', label: i18n.global.t('member.orderDate') },
    { key: 'actions', label: i18n.global.t('member.orderAction'), align: 'right' },
  ])

  async function loadOrders(): Promise<void> {
    ordersStore.isLoading = true

    try {
      ordersStore.orders = await adminApi.getOrders()
    } catch (error) {
      notifyAdminOrdersError(toast, error)
    } finally {
      ordersStore.isLoading = false
    }
  }

  async function updateOrderStatus(orderNumber: string, status: OrderDto['status']): Promise<void> {
    try {
      await adminApi.updateOrderStatus(orderNumber, status)
      await loadOrders()
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminOrdersError(toast, error)
    }
  }

  function advanceOrderStatus(order: OrderDto): void {
    const nextStatus = resolveNextOrderStatus(order.status)

    if (!nextStatus) {
      return
    }
    void updateOrderStatus(order.orderNumber, nextStatus)
  }

  async function approveReturn(orderNumber: string): Promise<void> {
    try {
      await adminApi.approveReturn(orderNumber)
      await loadOrders()
      toast.success(i18n.global.t('admin.returnApproved'))
    } catch (error) {
      notifyAdminOrdersError(toast, error)
    }
  }

  async function rejectReturn(orderNumber: string): Promise<void> {
    try {
      await adminApi.rejectReturn(orderNumber)
      await loadOrders()
      toast.info(i18n.global.t('admin.returnRejected'))
    } catch (error) {
      notifyAdminOrdersError(toast, error)
    }
  }

  return {
    orderColumns,
    loadOrders,
    updateOrderStatus,
    advanceOrderStatus,
    approveReturn,
    rejectReturn,
  }
}
