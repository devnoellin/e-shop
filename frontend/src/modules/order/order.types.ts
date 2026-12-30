export type { OrderDto } from '@/api/apiTypes'

/** 訂單退貨申請表單狀態 */
export interface OrderReturnFormState {
  isOpen: boolean
  reason: string
  note: string
}

/** 訂單履約進度時間軸節點 */
export interface OrderTimelineStep {
  key: string
  label: string
}
