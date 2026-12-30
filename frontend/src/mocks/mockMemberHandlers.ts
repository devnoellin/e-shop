import type { MemberCouponDto } from '@/api/apiTypes'
import { ApiClientError } from '@/core/http/httpTypes'
import { eshopMockStore } from './eshopMockData'
import { HTTP_STATUS, requireUser, toProductSummary, toPublicUserDto } from './mockHttpHelpers'

const MEMBER_ADDRESS_ROUTE = /^\/members\/addresses\/([^/]+)$/
const MEMBER_WISHLIST_TOGGLE_ROUTE = /^\/members\/wishlist\/([^/]+)\/toggle$/

interface CreateAddressBody {
  recipientName: string
  phone: string
  city: string
  postalCode: string
  addressLine: string
  isDefault: boolean
}

function handleProfileAndPassword(method: string, url: string, payload?: unknown): unknown {
  if (url === '/members/profile' && method === 'PUT') {
    const user = requireUser()
    const body = payload as { displayName: string; phone: string }

    user.displayName = body.displayName
    user.phone = body.phone

    return toPublicUserDto(user)
  }
  if (url === '/members/password' && method === 'POST') {
    const user = requireUser()
    const body = payload as { currentPassword: string; newPassword: string }

    if (user.password && body.currentPassword !== user.password) {
      throw new ApiClientError('INVALID_CREDENTIALS', '目前密碼不正確', HTTP_STATUS.BAD_REQUEST)
    }
    user.password = body.newPassword

    return true
  }

  return undefined
}

function handleAddressRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/members/addresses' && method === 'GET') {
    return eshopMockStore.addresses[requireUser().id] ?? []
  }
  if (url === '/members/addresses' && method === 'POST') {
    const user = requireUser()
    const body = payload as CreateAddressBody
    const addressItems = eshopMockStore.addresses[user.id] ?? []

    if (body.isDefault) {
      addressItems.forEach((address) => {
        address.isDefault = false
      })
    }
    const created = { id: `addr-${Date.now()}`, ...body }

    eshopMockStore.addresses[user.id] = [created, ...addressItems]

    return created
  }
  const deleteMatch = MEMBER_ADDRESS_ROUTE.exec(url)

  if (deleteMatch?.[1] && method === 'DELETE') {
    const user = requireUser()

    eshopMockStore.addresses[user.id] = (eshopMockStore.addresses[user.id] ?? []).filter(
      (address) => address.id !== deleteMatch[1],
    )

    return true
  }

  return undefined
}

function handleCouponsAndWishlist(method: string, url: string): unknown {
  if (url === '/members/coupons' && method === 'GET') {
    const user = requireUser()

    return eshopMockStore.memberCoupons
      .filter((record) => record.userId === user.id)
      .map((record) => {
        const coupon = eshopMockStore.coupons.find((item) => item.id === record.couponId)!
        const dto: MemberCouponDto = {
          memberCouponId: record.memberCouponId,
          code: coupon.code,
          titleZh: coupon.titleZh,
          titleEn: coupon.titleEn,
          descriptionZh: coupon.descriptionZh,
          descriptionEn: coupon.descriptionEn,
          discountType: coupon.discountType,
          discountValue: coupon.discountValue,
          minOrderAmount: coupon.minOrderAmount,
          maxDiscountAmount: coupon.maxDiscountAmount,
          endsAt: coupon.endsAt,
          isUsed: Boolean(record.usedAt),
          isExpired: !record.usedAt && !coupon.isActive,
          orderNumber: record.orderNumber,
        }

        return dto
      })
  }
  if (url === '/members/wishlist' && method === 'GET') {
    const ids = new Set(eshopMockStore.wishlist[requireUser().id] ?? [])

    return eshopMockStore.products
      .filter((product) => ids.has(product.id))
      .map(toProductSummary)
  }
  const toggleMatch = MEMBER_WISHLIST_TOGGLE_ROUTE.exec(url)

  if (toggleMatch?.[1] && method === 'POST') {
    const user = requireUser()
    const productId = toggleMatch[1]
    const wishlistIds = eshopMockStore.wishlist[user.id] ?? []
    const isWishlisted = !wishlistIds.includes(productId)

    eshopMockStore.wishlist[user.id] = isWishlisted
      ? [...wishlistIds, productId]
      : wishlistIds.filter((id) => id !== productId)

    return { productId, isWishlisted }
  }

  return undefined
}

export function handleMemberRoutes(method: string, url: string, payload?: unknown): unknown {
  return (
    handleProfileAndPassword(method, url, payload) ??
    handleAddressRoutes(method, url, payload) ??
    handleCouponsAndWishlist(method, url)
  )
}
