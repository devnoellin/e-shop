import { httpClient } from '@/core/http/httpClient'
import type {
  AdminContentBundleDto,
  AdminMemberDto,
  AdminOverviewDto,
  CouponDto,
  HeroBannerDto,
  MarqueeDto,
  OrderDto,
  ProductSummaryDto,
  ProductVariantDto,
} from './apiTypes'

export interface AdminCreateProductPayload {
  slug: string
  nameZh: string
  nameEn: string
  subtitleZh: string
  subtitleEn: string
  categorySlug: string
  basePrice: number
  imageUrl: string
  variantLabelZh: string
  variantLabelEn: string
  sku: string
  initialStock: number
}

export interface AdminUpdateProductPayload {
  nameZh: string
  nameEn: string
  basePrice: number
  isPublished: boolean
  isFeatured: boolean
}

export interface AdminCreateCouponPayload {
  code: string
  titleZh: string
  titleEn: string
  descriptionZh: string
  descriptionEn: string
  discountType: 'FixedAmount' | 'Percentage' | 'FreeShipping'
  discountValue: number
  minOrderAmount: number
  maxDiscountAmount: number | null
  totalLimit: number
  validDays: number
}

export interface AdminUpsertMarqueePayload {
  textZh: string
  textEn: string
  linkUrl: string
  sortOrder: number
  isActive: boolean
}

export interface AdminUpsertBannerPayload {
  titleZh: string
  titleEn: string
  subtitleZh: string
  subtitleEn: string
  ctaLabelZh: string
  ctaLabelEn: string
  ctaLink: string
  imageUrl: string
  sortOrder: number
  isActive: boolean
}

export const adminApi = {
  getOverview(): Promise<AdminOverviewDto> {
    return httpClient.get<AdminOverviewDto>('/admin/overview')
  },
  getMembers(): Promise<AdminMemberDto[]> {
    return httpClient.get<AdminMemberDto[]>('/admin/members')
  },
  updateMember(id: string, role: 'Member' | 'Admin', isActive: boolean): Promise<AdminMemberDto> {
    return httpClient.put<AdminMemberDto>(`/admin/members/${id}`, { role, isActive })
  },
  getProducts(): Promise<ProductSummaryDto[]> {
    return httpClient.get<ProductSummaryDto[]>('/admin/products')
  },
  createProduct(payload: AdminCreateProductPayload): Promise<ProductSummaryDto> {
    return httpClient.post<ProductSummaryDto>('/admin/products', payload)
  },
  updateProduct(id: string, payload: AdminUpdateProductPayload): Promise<ProductSummaryDto> {
    return httpClient.put<ProductSummaryDto>(`/admin/products/${id}`, payload)
  },
  adjustStock(variantId: string, stockQuantity: number): Promise<ProductVariantDto> {
    return httpClient.put<ProductVariantDto>(`/admin/variants/${variantId}/stock`, {
      stockQuantity,
    })
  },
  getCoupons(): Promise<CouponDto[]> {
    return httpClient.get<CouponDto[]>('/admin/coupons')
  },
  createCoupon(payload: AdminCreateCouponPayload): Promise<CouponDto> {
    return httpClient.post<CouponDto>('/admin/coupons', payload)
  },
  updateCoupon(
    id: string,
    payload: { titleZh: string; titleEn: string; isActive: boolean; totalLimit: number },
  ): Promise<CouponDto> {
    return httpClient.put<CouponDto>(`/admin/coupons/${id}`, payload)
  },
  getOrders(): Promise<OrderDto[]> {
    return httpClient.get<OrderDto[]>('/admin/orders')
  },
  updateOrderStatus(orderNumber: string, status: OrderDto['status']): Promise<OrderDto> {
    return httpClient.put<OrderDto>(`/admin/orders/${encodeURIComponent(orderNumber)}/status`, {
      status,
    })
  },
  approveReturn(orderNumber: string): Promise<OrderDto> {
    return httpClient.post<OrderDto>(`/admin/orders/${encodeURIComponent(orderNumber)}/return/approve`)
  },
  rejectReturn(orderNumber: string): Promise<OrderDto> {
    return httpClient.post<OrderDto>(`/admin/orders/${encodeURIComponent(orderNumber)}/return/reject`)
  },
  getContent(): Promise<AdminContentBundleDto> {
    return httpClient.get<AdminContentBundleDto>('/admin/content')
  },
  createMarquee(payload: AdminUpsertMarqueePayload): Promise<MarqueeDto> {
    return httpClient.post<MarqueeDto>('/admin/marquees', payload)
  },
  updateMarquee(id: string, payload: AdminUpsertMarqueePayload): Promise<MarqueeDto> {
    return httpClient.put<MarqueeDto>(`/admin/marquees/${id}`, payload)
  },
  deleteMarquee(id: string): Promise<boolean> {
    return httpClient.delete<boolean>(`/admin/marquees/${id}`)
  },
  createBanner(payload: AdminUpsertBannerPayload): Promise<HeroBannerDto> {
    return httpClient.post<HeroBannerDto>('/admin/banners', payload)
  },
  updateBanner(id: string, payload: AdminUpsertBannerPayload): Promise<HeroBannerDto> {
    return httpClient.put<HeroBannerDto>(`/admin/banners/${id}`, payload)
  },
  deleteBanner(id: string): Promise<boolean> {
    return httpClient.delete<boolean>(`/admin/banners/${id}`)
  },
}
