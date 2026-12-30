import type {
  AuthResponseDto,
  AuthUserDto,
  CartSummaryDto,
  CouponDto,
  ProductDetailDto,
  ProductSummaryDto,
} from '@/api/apiTypes'
import { DEFAULT_SHIPPING_FEE, FREE_SHIPPING_THRESHOLD } from '@/core/config/appConfig'
import { getAccessToken } from '@/core/http/httpClient'
import { ApiClientError } from '@/core/http/httpTypes'
import { eshopMockStore, type MockUserRecord } from './eshopMockData'

export const HTTP_STATUS = {
  BAD_REQUEST: 400,
  UNAUTHORIZED: 401,
  FORBIDDEN: 403,
  NOT_FOUND: 404,
  CONFLICT: 409,
} as const

export const MOCK_LATENCY_MS = 60
const SESSION_TTL_HOURS = 8
const SECONDS_PER_HOUR = 3600
const SECONDS_PER_DAY = 86_400
const MS_PER_SECOND = 1000

export const SESSION_TTL_MS = SESSION_TTL_HOURS * SECONDS_PER_HOUR * MS_PER_SECOND
export const MS_PER_DAY = SECONDS_PER_DAY * MS_PER_SECOND
const MOCK_TOKEN_PREFIX = 'mock-token:'

export function toProductSummary(product: ProductDetailDto): ProductSummaryDto {
  return {
    id: product.id,
    slug: product.slug,
    nameZh: product.nameZh,
    nameEn: product.nameEn,
    subtitleZh: product.subtitleZh,
    subtitleEn: product.subtitleEn,
    categorySlug: product.categorySlug,
    basePrice: product.basePrice,
    imageUrl: product.imageUrl,
    isPublished: product.isPublished,
    isFeatured: product.isFeatured,
    totalStock: product.variants.reduce((sum, variant) => sum + variant.stockQuantity, 0),
    variants: product.variants,
  }
}

export function toPublicUserDto(user: MockUserRecord): AuthUserDto {
  return {
    id: user.id,
    email: user.email,
    displayName: user.displayName,
    phone: user.phone,
    role: user.role,
    createdAt: user.createdAt,
  }
}

export function resolveCurrentUser(): MockUserRecord | null {
  const token = getAccessToken()

  if (token?.startsWith(MOCK_TOKEN_PREFIX)) {
    const userId = token.slice(MOCK_TOKEN_PREFIX.length)

    return eshopMockStore.users.find((candidate) => candidate.id === userId) ?? null
  }

  return null
}

export function requireUser(): MockUserRecord {
  const user = resolveCurrentUser()

  if (!user) {
    throw new ApiClientError('UNAUTHORIZED', '請先登入會員帳號', HTTP_STATUS.UNAUTHORIZED)
  }

  return user
}

export function requireAdmin(): MockUserRecord {
  const user = requireUser()

  if (user.role !== 'Admin') {
    throw new ApiClientError('FORBIDDEN', '此頁面僅限管理員操作', HTTP_STATUS.FORBIDDEN)
  }

  return user
}

export function buildCartSummary(userId: string): CartSummaryDto {
  const items = eshopMockStore.carts[userId] ?? []
  const subtotal = items.reduce((sum, item) => sum + item.lineTotal, 0)
  const shipping = subtotal === 0 || subtotal >= FREE_SHIPPING_THRESHOLD ? 0 : DEFAULT_SHIPPING_FEE

  return {
    items: [...items],
    totalQuantity: items.reduce((sum, item) => sum + item.quantity, 0),
    subtotal,
    estimatedShippingFee: shipping,
    freeShippingThreshold: FREE_SHIPPING_THRESHOLD,
  }
}

export function computeCouponDiscount(
  coupon: CouponDto,
  subtotal: number,
  baseShipping: number,
): { discountAmount: number; shippingFee: number } {
  if (!coupon.isActive) {
    throw new ApiClientError('COUPON_INVALID', '此優惠券已停用', HTTP_STATUS.BAD_REQUEST)
  }
  if (subtotal < coupon.minOrderAmount) {
    throw new ApiClientError(
      'COUPON_INVALID',
      `消費需滿 NT$ ${coupon.minOrderAmount.toLocaleString()} 方可使用`,
      HTTP_STATUS.BAD_REQUEST,
    )
  }
  if (coupon.discountType === 'FreeShipping') {
    return { discountAmount: 0, shippingFee: 0 }
  }
  let discount =
    coupon.discountType === 'Percentage'
      ? Math.floor(subtotal * (coupon.discountValue / 100))
      : coupon.discountValue

  if (coupon.maxDiscountAmount && discount > coupon.maxDiscountAmount) {
    discount = coupon.maxDiscountAmount
  }

  return { discountAmount: Math.min(subtotal, discount), shippingFee: baseShipping }
}

export function issueAuthResponse(user: MockUserRecord): AuthResponseDto {
  eshopMockStore.activeUserId = user.id

  return {
    accessToken: `${MOCK_TOKEN_PREFIX}${user.id}`,
    expiresAt: new Date(Date.now() + SESSION_TTL_MS).toISOString(),
    user: toPublicUserDto(user),
  }
}
