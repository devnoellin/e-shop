import { computed } from 'vue'
import { orderApi } from '@/api'
import type { UiTableColumn } from '@/components/table/UiTable.vue'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { useOrderDetailAction } from '../detail/useOrderDetailAction'
import { useOrderListStore } from './useOrderListStore'

type ToastInstance = ReturnType<typeof useToast>

function notifyOrderListError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('member.loadFailedFallback')

  toast.error(message)
}

/** 會員訂單清單查詢與取消訂單 Action 協調器 */
export function useOrderListAction() {
  const orderListStore = useOrderListStore()
  const orderDetailAction = useOrderDetailAction()
  const toast = useToast()

  const orderColumns = computed<UiTableColumn[]>(() => [
    { key: 'orderNumber', label: i18n.global.t('member.orderNumber') },
    { key: 'createdAt', label: i18n.global.t('member.orderDate') },
    { key: 'status', label: i18n.global.t('member.orderStatus') },
    { key: 'grandTotal', label: i18n.global.t('member.orderTotal'), align: 'right' },
    { key: 'action', label: i18n.global.t('member.orderAction'), align: 'right' },
  ])

  async function loadMyOrders(): Promise<void> {
    orderListStore.isLoading = true

    try {
      orderListStore.orders = await orderApi.getMyOrders()
    } catch (error) {
      notifyOrderListError(toast, error)
    } finally {
      orderListStore.isLoading = false
    }
  }

  async function cancelOrder(orderNumber: string): Promise<void> {
    try {
      await orderApi.cancelOrder(orderNumber)
      const orders = await orderApi.getMyOrders()

      orderListStore.orders = orders
      orderDetailAction.syncSelectedOrderFromList(orders, orderNumber)
      toast.success(i18n.global.t('member.orderCancelled'))
    } catch (error) {
      notifyOrderListError(toast, error)
    }
  }

  function resetOrders(): void {
    orderListStore.orders = []
    orderListStore.isLoading = false
  }

  return {
    orderColumns,
    loadMyOrders,
    cancelOrder,
    resetOrders,
  }
}
