import { orderApi } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { useOrderListStore } from '../list/useOrderListStore'
import type { OrderDto } from '../order.types'
import { useOrderDetailStore } from './useOrderDetailStore'

type OrderDetailStoreInstance = ReturnType<typeof useOrderDetailStore>
type ToastInstance = ReturnType<typeof useToast>

function notifyOrderDetailError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('member.loadFailedFallback')

  toast.error(message)
}

function createOrderDetailDrawerControls(orderDetailStore: OrderDetailStoreInstance) {
  function openOrderDetail(order: OrderDto): void {
    orderDetailStore.selectedOrder = order
    orderDetailStore.returnForm.isOpen = false
    orderDetailStore.returnForm.reason = orderDetailStore.returnReasonOptions[0] ?? ''
    orderDetailStore.returnForm.note = ''
  }

  function closeOrderDetail(): void {
    orderDetailStore.selectedOrder = null
    orderDetailStore.returnForm.isOpen = false
    orderDetailStore.returnForm.reason = ''
    orderDetailStore.returnForm.note = ''
  }

  function openReturnForm(): void {
    orderDetailStore.returnForm.isOpen = true
  }

  function closeReturnForm(): void {
    orderDetailStore.returnForm.isOpen = false
  }

  const handleOrderDrawerKeydown = (event: KeyboardEvent): void => {
    if (event.key === 'Escape' && orderDetailStore.selectedOrder) {
      closeOrderDetail()
    }
  }

  function bindOrderDrawerEscape(): void {
    window.addEventListener('keydown', handleOrderDrawerKeydown)
  }

  function unbindOrderDrawerEscape(): void {
    window.removeEventListener('keydown', handleOrderDrawerKeydown)
  }

  return {
    openOrderDetail,
    closeOrderDetail,
    openReturnForm,
    closeReturnForm,
    bindOrderDrawerEscape,
    unbindOrderDrawerEscape,
  }
}

/** 會員訂單明細抽屜與退貨售後 Action 協調器 */
export function useOrderDetailAction() {
  const orderDetailStore = useOrderDetailStore()
  const orderListStore = useOrderListStore()
  const toast = useToast()
  const drawerControls = createOrderDetailDrawerControls(orderDetailStore)

  function syncSelectedOrderFromList(orders: OrderDto[], orderNumber: string): void {
    if (orderDetailStore.selectedOrder?.orderNumber !== orderNumber) {
      return
    }
    orderDetailStore.selectedOrder = orders.find((item) => item.orderNumber === orderNumber) ?? null
  }

  async function requestReturn(orderNumber: string, reason: string, note: string): Promise<boolean> {
    try {
      await orderApi.requestReturn(orderNumber, { reason, note })
      const orders = await orderApi.getMyOrders()

      orderListStore.orders = orders
      syncSelectedOrderFromList(orders, orderNumber)
      toast.success(i18n.global.t('member.returnSubmitted'))

      return true
    } catch (error) {
      notifyOrderDetailError(toast, error)

      return false
    }
  }

  async function submitSelectedOrderReturn(): Promise<void> {
    const order = orderDetailStore.selectedOrder

    if (!order) {
      return
    }
    const reason =
      orderDetailStore.returnForm.reason || orderDetailStore.returnReasonOptions[0] || ''
    const isOk = await requestReturn(order.orderNumber, reason, orderDetailStore.returnForm.note)

    if (isOk) {
      orderDetailStore.returnForm.isOpen = false
    }
  }

  return {
    ...drawerControls,
    syncSelectedOrderFromList,
    requestReturn,
    submitSelectedOrderReturn,
  }
}
