import { computed, reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import { i18n } from '@/core/i18n'
import { resolveOrderStatusTone } from '@/core/utils/orderStatusHelpers'
import type { OrderDto, OrderReturnFormState, OrderTimelineStep } from '../order.types'
import {
  canCancelOrderStatus,
  canRequestReturnStatus,
  formatOrderInvoiceDetail,
  ORDER_STAGE_INDEX_MAP,
} from '../orderFormatters'

/**
 * 會員訂單明細抽屜與退貨售後純狀態 Store（零函式、零副作用）。
 */
export const useOrderDetailStore = defineStore('order-detail', () => {
  const selectedOrder = ref<OrderDto | null>(null)
  const returnForm = reactive<OrderReturnFormState>({ isOpen: false, reason: '', note: '' })

  const selectedOrderStageIndex = computed(() =>
    selectedOrder.value ? ORDER_STAGE_INDEX_MAP[selectedOrder.value.status] : 0,
  )
  const selectedOrderStatusTone = computed(() =>
    selectedOrder.value ? resolveOrderStatusTone(selectedOrder.value.status) : ('neutral' as const),
  )
  const selectedOrderTimelineSteps = computed<OrderTimelineStep[]>(() => [
    { key: 'placed', label: i18n.global.t('member.orderTimelinePlaced') },
    { key: 'preparing', label: i18n.global.t('member.orderTimelinePreparing') },
    { key: 'shipped', label: i18n.global.t('member.orderTimelineShipped') },
    { key: 'completed', label: i18n.global.t('member.orderTimelineCompleted') },
  ])
  const selectedOrderInvoiceText = computed(() =>
    formatOrderInvoiceDetail(selectedOrder.value, i18n.global.t),
  )
  const canCancelSelectedOrder = computed(() =>
    Boolean(selectedOrder.value && canCancelOrderStatus(selectedOrder.value.status)),
  )
  const canReturnSelectedOrder = computed(() =>
    Boolean(selectedOrder.value && canRequestReturnStatus(selectedOrder.value.status)),
  )
  const hasSelectedOrderAction = computed(
    () => canCancelSelectedOrder.value || canReturnSelectedOrder.value,
  )
  const returnReasonOptions = computed(() => [
    i18n.global.t('member.returnReasonSize'),
    i18n.global.t('member.returnReasonDefect'),
    i18n.global.t('member.returnReasonWrong'),
    i18n.global.t('member.returnReasonOther'),
  ])

  return {
    selectedOrder,
    returnForm,
    selectedOrderStageIndex,
    selectedOrderStatusTone,
    selectedOrderTimelineSteps,
    selectedOrderInvoiceText,
    canCancelSelectedOrder,
    canReturnSelectedOrder,
    hasSelectedOrderAction,
    returnReasonOptions,
  }
})
