import { httpClient } from '@/core/http/httpClient'
import type {
  AuthUserDto,
  MemberCouponDto,
  ProductSummaryDto,
  ShippingAddressDto,
} from './apiTypes'

export interface UpdateProfilePayload {
  displayName: string
  phone: string
}

export interface ChangePasswordPayload {
  currentPassword: string
  newPassword: string
}

export interface CreateAddressPayload {
  recipientName: string
  phone: string
  city: string
  postalCode: string
  addressLine: string
  isDefault: boolean
}

export const memberApi = {
  getProfile(): Promise<AuthUserDto> {
    return httpClient.get<AuthUserDto>('/auth/me')
  },
  updateProfile(payload: UpdateProfilePayload): Promise<AuthUserDto> {
    return httpClient.put<AuthUserDto>('/members/profile', payload)
  },
  changePassword(payload: ChangePasswordPayload): Promise<boolean> {
    return httpClient.post<boolean>('/members/password', payload)
  },
  getAddresses(): Promise<ShippingAddressDto[]> {
    return httpClient.get<ShippingAddressDto[]>('/members/addresses')
  },
  addAddress(payload: CreateAddressPayload): Promise<ShippingAddressDto> {
    return httpClient.post<ShippingAddressDto>('/members/addresses', payload)
  },
  deleteAddress(addressId: string): Promise<boolean> {
    return httpClient.delete<boolean>(`/members/addresses/${addressId}`)
  },
  getCoupons(): Promise<MemberCouponDto[]> {
    return httpClient.get<MemberCouponDto[]>('/members/coupons')
  },
  getWishlist(): Promise<ProductSummaryDto[]> {
    return httpClient.get<ProductSummaryDto[]>('/members/wishlist')
  },
  toggleWishlist(productId: string): Promise<{ productId: string; isWishlisted: boolean }> {
    return httpClient.post<{ productId: string; isWishlisted: boolean }>(
      `/members/wishlist/${productId}/toggle`,
    )
  },
}
