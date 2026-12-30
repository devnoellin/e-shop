import type { OrderDto } from '@/core/types/commerceTypes'

export type OrderStatusTone = 'neutral' | 'success' | 'warning' | 'danger'

const NEXT_ORDER_STATUS_MAP: Partial<Record<OrderDto['status'], OrderDto['status']>> = {
  Pending: 'Paid',
  Paid: 'Shipped',
  Shipped: 'Completed',
}

export function resolveNextOrderStatus(current: OrderDto['status']): OrderDto['status'] | null {
  return NEXT_ORDER_STATUS_MAP[current] ?? null
}

export function resolveOrderStatusTone(status: OrderDto['status']): OrderStatusTone {
  if (status === 'Completed' || status === 'Shipped') {
    return 'success'
  }
  if (status === 'Cancelled' || status === 'Refunded') {
    return 'danger'
  }
  if (status === 'ReturnRequested' || status === 'Paid') {
    return 'warning'
  }

  return 'neutral'
}
