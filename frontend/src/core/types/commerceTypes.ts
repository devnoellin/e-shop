export interface AuthUserDto {
  id: string
  email: string
  displayName: string
  phone: string
  role: 'Member' | 'Admin'
  createdAt: string
}

export interface AuthResponseDto {
  accessToken: string
  expiresAt: string
  user: AuthUserDto
}

export interface SessionStatusDto {
  hasSession: boolean
}

export interface MarqueeDto {
  id: string
  textZh: string
  textEn: string
  linkUrl: string
  sortOrder: number
  isActive: boolean
}

export interface HeroBannerDto {
  id: string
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

export interface CategoryDto {
  slug: string
  nameZh: string
  nameEn: string
  sortOrder: number
}

export interface ProductVariantDto {
  id: string
  sku: string
  labelZh: string
  labelEn: string
  colorHex: string
  price: number
  stockQuantity: number
}

export interface ProductSummaryDto {
  id: string
  slug: string
  nameZh: string
  nameEn: string
  subtitleZh: string
  subtitleEn: string
  categorySlug: string
  basePrice: number
  imageUrl: string
  isPublished: boolean
  isFeatured: boolean
  totalStock: number
  variants: ProductVariantDto[]
}

export interface ProductDetailDto {
  id: string
  slug: string
  nameZh: string
  nameEn: string
  subtitleZh: string
  subtitleEn: string
  descriptionZh: string
  descriptionEn: string
  materialZh: string
  materialEn: string
  categorySlug: string
  basePrice: number
  imageUrl: string
  isPublished: boolean
  isFeatured: boolean
  variants: ProductVariantDto[]
  relatedProducts: ProductSummaryDto[]
}

export interface CouponDto {
  id: string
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
  claimedCount: number
  startsAt: string
  endsAt: string
  isActive: boolean
  isClaimed: boolean
}

export interface MemberCouponDto {
  memberCouponId: string
  code: string
  titleZh: string
  titleEn: string
  descriptionZh: string
  descriptionEn: string
  discountType: 'FixedAmount' | 'Percentage' | 'FreeShipping'
  discountValue: number
  minOrderAmount: number
  maxDiscountAmount: number | null
  endsAt: string
  isUsed: boolean
  isExpired: boolean
  orderNumber: string | null
}

export interface StorefrontHomeDto {
  marquees: MarqueeDto[]
  banners: HeroBannerDto[]
  categories: CategoryDto[]
  featuredProducts: ProductSummaryDto[]
  highlightCoupons: CouponDto[]
}

export interface CartItemDto {
  productId: string
  variantId: string
  slug: string
  productNameZh: string
  productNameEn: string
  variantLabelZh: string
  variantLabelEn: string
  imageUrl: string
  unitPrice: number
  quantity: number
  availableStock: number
  lineTotal: number
}

export interface CartSummaryDto {
  items: CartItemDto[]
  totalQuantity: number
  subtotal: number
  estimatedShippingFee: number
  freeShippingThreshold: number
}

export interface CouponPreviewDto {
  couponCode: string
  titleZh: string
  titleEn: string
  subtotal: number
  discountAmount: number
  shippingFee: number
  grandTotal: number
}

export interface OrderItemDto {
  productId: string
  variantId: string
  productNameZh: string
  productNameEn: string
  variantLabelZh: string
  imageUrl: string
  unitPrice: number
  quantity: number
  lineTotal: number
}

export type InvoiceType = 'CloudCarrier' | 'CompanyTriplicate' | 'Donation'

/** 電子發票表單狀態 */
export interface InvoiceFormState {
  invoiceType: InvoiceType
  invoiceCarrier: string
  companyTaxId: string
  companyTitle: string
  donationCode: string
}

export interface OrderDto {
  id: string
  orderNumber: string
  status: 'Pending' | 'Paid' | 'Shipped' | 'Completed' | 'Cancelled' | 'ReturnRequested' | 'Refunded'
  subtotal: number
  discountAmount: number
  shippingFee: number
  grandTotal: number
  appliedCouponCode: string | null
  recipientName: string
  recipientPhone: string
  shippingAddressText: string
  paymentMethod: string
  note: string
  invoiceType: InvoiceType
  invoiceCarrier: string | null
  companyTaxId: string | null
  companyTitle: string | null
  donationCode: string | null
  returnReason: string | null
  returnNote: string | null
  returnRequestedAt: string | null
  refundedAt: string | null
  createdAt: string
  items: OrderItemDto[]
}

export interface ShippingAddressDto {
  id: string
  recipientName: string
  phone: string
  city: string
  postalCode: string
  addressLine: string
  isDefault: boolean
}

export interface AdminMemberDto {
  id: string
  email: string
  displayName: string
  phone: string
  role: 'Member' | 'Admin'
  isActive: boolean
  createdAt: string
}

export interface LowStockItemDto {
  productId: string
  variantId: string
  productNameZh: string
  variantLabelZh: string
  stockQuantity: number
}

export interface AdminOverviewDto {
  totalRevenue: number
  totalOrders: number
  totalMembers: number
  lowStockCount: number
  recentOrders: OrderDto[]
  lowStockItems: LowStockItemDto[]
}

export interface AdminContentBundleDto {
  marquees: MarqueeDto[]
  banners: HeroBannerDto[]
}
