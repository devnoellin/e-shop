import { httpClient } from '@/core/http/httpClient'
import type { CouponDto, CouponPreviewDto } from './apiTypes'

export const promotionApi = {
  getCoupons(): Promise<CouponDto[]> {
    return httpClient.get<CouponDto[]>('/promotions/coupons')
  },
  claimCoupon(code: string): Promise<CouponDto> {
    return httpClient.post<CouponDto>(`/promotions/coupons/${encodeURIComponent(code)}/claim`)
  },
  previewDiscount(couponCode: string): Promise<CouponPreviewDto> {
    return httpClient.post<CouponPreviewDto>('/promotions/preview', { couponCode })
  },
}
