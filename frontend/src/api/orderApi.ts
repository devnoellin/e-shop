import { httpClient } from '@/core/http/httpClient'
import type { InvoiceType, OrderDto } from './apiTypes'

export interface CreateOrderPayload {
  recipientName: string
  recipientPhone: string
  city: string
  postalCode: string
  addressLine: string
  paymentMethod: string
  couponCode?: string
  note?: string
  invoiceType: InvoiceType
  invoiceCarrier?: string
  companyTaxId?: string
  companyTitle?: string
  donationCode?: string
}

export interface RequestReturnPayload {
  reason: string
  note?: string
}

export const orderApi = {
  placeOrder(payload: CreateOrderPayload, idempotencyKey: string): Promise<OrderDto> {
    return httpClient.post<OrderDto>('/orders', payload, { 'Idempotency-Key': idempotencyKey })
  },
  getMyOrders(): Promise<OrderDto[]> {
    return httpClient.get<OrderDto[]>('/orders')
  },
  getOrderDetail(orderNumber: string): Promise<OrderDto> {
    return httpClient.get<OrderDto>(`/orders/${encodeURIComponent(orderNumber)}`)
  },
  cancelOrder(orderNumber: string): Promise<OrderDto> {
    return httpClient.post<OrderDto>(`/orders/${encodeURIComponent(orderNumber)}/cancel`)
  },
  requestReturn(orderNumber: string, payload: RequestReturnPayload): Promise<OrderDto> {
    return httpClient.post<OrderDto>(`/orders/${encodeURIComponent(orderNumber)}/return`, payload)
  },
}
