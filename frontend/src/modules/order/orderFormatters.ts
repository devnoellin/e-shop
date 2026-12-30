import type { OrderDto } from './order.types'

type TranslatorFn = (key: string, params?: Record<string, unknown>) => string

const ORDER_STAGE_CANCELLED = -1
const ORDER_STAGE_PENDING = 0
const ORDER_STAGE_PAID = 1
const ORDER_STAGE_SHIPPED = 2
const ORDER_STAGE_COMPLETED = 3

export const ORDER_STAGE_INDEX_MAP: Record<OrderDto['status'], number> = {
  Pending: ORDER_STAGE_PENDING,
  Paid: ORDER_STAGE_PAID,
  Shipped: ORDER_STAGE_SHIPPED,
  Completed: ORDER_STAGE_COMPLETED,
  Cancelled: ORDER_STAGE_CANCELLED,
  ReturnRequested: ORDER_STAGE_CANCELLED,
  Refunded: ORDER_STAGE_CANCELLED,
}

export function canCancelOrderStatus(status: OrderDto['status']): boolean {
  return status === 'Pending' || status === 'Paid'
}

export function canRequestReturnStatus(status: OrderDto['status']): boolean {
  return status === 'Shipped' || status === 'Completed'
}

export function formatOrderInvoiceDetail(order: OrderDto | null, translate: TranslatorFn): string {
  if (!order) {
    return '-'
  }
  if (order.invoiceType === 'CompanyTriplicate') {
    return `${translate('cart.invoiceCompany')} · ${order.companyTaxId ?? ''} ${order.companyTitle ?? ''}`.trim()
  }
  if (order.invoiceType === 'Donation') {
    return `${translate('cart.invoiceDonation')} · ${order.donationCode ?? ''}`
  }
  if (order.invoiceCarrier) {
    return `${translate('cart.invoiceCloud')} · ${order.invoiceCarrier}`
  }

  return translate('cart.invoiceCloud')
}
