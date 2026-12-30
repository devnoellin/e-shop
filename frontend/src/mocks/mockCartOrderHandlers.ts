import type { CartItemDto, CouponPreviewDto, OrderDto } from '@/api/apiTypes'
import { ApiClientError } from '@/core/http/httpTypes'
import { eshopMockStore } from './eshopMockData'
import {
  buildCartSummary,
  computeCouponDiscount,
  HTTP_STATUS,
  requireUser,
  resolveCurrentUser,
} from './mockHttpHelpers'

const CART_ITEM_ROUTE = /^\/cart\/items\/([^/]+)$/
const COUPON_CLAIM_ROUTE = /^\/promotions\/coupons\/([^/]+)\/claim$/
const ORDER_CANCEL_ROUTE = /^\/orders\/([^/]+)\/cancel$/
const ORDER_RETURN_ROUTE = /^\/orders\/([^/]+)\/return$/

const ORDER_DATE_SLICE_END = 10
const ORDER_SERIAL_MIN = 10_000
const ORDER_SERIAL_RANGE = 89_999

interface CreateOrderBody {
  recipientName: string
  recipientPhone: string
  city: string
  postalCode: string
  addressLine: string
  paymentMethod: string
  couponCode?: string
  note?: string
  invoiceType?: OrderDto['invoiceType']
  invoiceCarrier?: string
  companyTaxId?: string
  companyTitle?: string
  donationCode?: string
}

function upsertMockCartItem(
  userId: string,
  variantId: string,
  quantityDelta: number,
  isAbsolute = false,
): void {
  const product = eshopMockStore.products.find((item) =>
    item.variants.some((variant) => variant.id === variantId),
  )
  const variant = product?.variants.find((candidate) => candidate.id === variantId)

  if (!product || !variant) {
    throw new ApiClientError('NOT_FOUND', '找不到商品規格', HTTP_STATUS.NOT_FOUND)
  }
  const items = eshopMockStore.carts[userId] ?? []
  const existing = items.find((item) => item.variantId === variantId)
  const nextQty = isAbsolute ? quantityDelta : (existing?.quantity ?? 0) + quantityDelta

  if (nextQty <= 0) {
    eshopMockStore.carts[userId] = items.filter((item) => item.variantId !== variantId)

    return
  }
  if (nextQty > variant.stockQuantity) {
    throw new ApiClientError(
      'INSUFFICIENT_STOCK',
      `庫存上限為 ${variant.stockQuantity} 件`,
      HTTP_STATUS.CONFLICT,
    )
  }
  const nextItem: CartItemDto = {
    productId: product.id,
    variantId: variant.id,
    slug: product.slug,
    productNameZh: product.nameZh,
    productNameEn: product.nameEn,
    variantLabelZh: variant.labelZh,
    variantLabelEn: variant.labelEn,
    imageUrl: product.imageUrl,
    unitPrice: variant.price,
    quantity: nextQty,
    availableStock: variant.stockQuantity,
    lineTotal: variant.price * nextQty,
  }

  eshopMockStore.carts[userId] = existing
    ? items.map((item) => (item.variantId === variantId ? nextItem : item))
    : [...items, nextItem]
}

function handleCartRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/cart' && method === 'GET') {
    return buildCartSummary(requireUser().id)
  }
  if (url === '/cart/items' && method === 'POST') {
    const user = requireUser()
    const body = payload as { variantId: string; quantity: number }

    upsertMockCartItem(user.id, body.variantId, body.quantity)

    return buildCartSummary(user.id)
  }
  if (url === '/cart/merge' && method === 'POST') {
    const user = requireUser()
    const body = payload as { items: { variantId: string; quantity: number }[] }

    for (const item of body.items) {
      upsertMockCartItem(user.id, item.variantId, item.quantity)
    }

    return buildCartSummary(user.id)
  }
  const itemMatch = CART_ITEM_ROUTE.exec(url)

  if (!itemMatch?.[1]) {
    return undefined
  }
  if (method === 'PUT') {
    const user = requireUser()
    const body = payload as { quantity: number }

    upsertMockCartItem(user.id, itemMatch[1], body.quantity, true)

    return buildCartSummary(user.id)
  }
  if (method === 'DELETE') {
    const user = requireUser()

    upsertMockCartItem(user.id, itemMatch[1], 0, true)

    return buildCartSummary(user.id)
  }

  return undefined
}

function handlePromotionRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/promotions/coupons' && method === 'GET') {
    const user = resolveCurrentUser()
    const claimedIds = new Set(
      user
        ? eshopMockStore.memberCoupons
            .filter((record) => record.userId === user.id)
            .map((record) => record.couponId)
        : [],
    )

    return eshopMockStore.coupons
      .filter((coupon) => coupon.isActive)
      .map((coupon) => ({ ...coupon, isClaimed: claimedIds.has(coupon.id) }))
  }
  const claimMatch = COUPON_CLAIM_ROUTE.exec(url)

  if (claimMatch?.[1] && method === 'POST') {
    const user = requireUser()
    const code = decodeURIComponent(claimMatch[1]).toUpperCase()
    const coupon = eshopMockStore.coupons.find((item) => item.code === code)

    if (!coupon) {
      throw new ApiClientError('NOT_FOUND', '找不到優惠碼', HTTP_STATUS.NOT_FOUND)
    }
    const alreadyClaimed = eshopMockStore.memberCoupons.some(
      (record) => record.userId === user.id && record.couponId === coupon.id,
    )

    if (alreadyClaimed) {
      throw new ApiClientError('COUPON_ALREADY_CLAIMED', '您已領取過此優惠券', HTTP_STATUS.CONFLICT)
    }
    coupon.claimedCount += 1
    eshopMockStore.memberCoupons.unshift({
      memberCouponId: `mc-${Date.now()}`,
      userId: user.id,
      couponId: coupon.id,
      usedAt: null,
      orderNumber: null,
    })

    return { ...coupon, isClaimed: true }
  }
  if (url === '/promotions/preview' && method === 'POST') {
    const user = requireUser()
    const cart = buildCartSummary(user.id)
    const code = ((payload as { couponCode: string }).couponCode ?? '').trim().toUpperCase()
    const coupon = eshopMockStore.coupons.find((item) => item.code === code)

    if (!coupon) {
      throw new ApiClientError('COUPON_INVALID', '無效的優惠碼', HTTP_STATUS.NOT_FOUND)
    }
    const calc = computeCouponDiscount(coupon, cart.subtotal, cart.estimatedShippingFee)
    const preview: CouponPreviewDto = {
      couponCode: coupon.code,
      titleZh: coupon.titleZh,
      titleEn: coupon.titleEn,
      subtotal: cart.subtotal,
      discountAmount: calc.discountAmount,
      shippingFee: calc.shippingFee,
      grandTotal: Math.max(0, cart.subtotal - calc.discountAmount + calc.shippingFee),
    }

    return preview
  }

  return undefined
}

function createOrderRecord(userId: string, body: CreateOrderBody) {
  const cart = buildCartSummary(userId)

  if (cart.items.length === 0) {
    throw new ApiClientError('VALIDATION_ERROR', '購物車不可為空', HTTP_STATUS.BAD_REQUEST)
  }
  let discountAmount = 0
  let shippingFee = cart.estimatedShippingFee
  let appliedCouponCode: string | null = null

  if (body.couponCode) {
    const coupon = eshopMockStore.coupons.find(
      (item) => item.code === body.couponCode?.trim().toUpperCase(),
    )

    if (coupon) {
      const calc = computeCouponDiscount(coupon, cart.subtotal, cart.estimatedShippingFee)

      discountAmount = calc.discountAmount
      shippingFee = calc.shippingFee
      appliedCouponCode = coupon.code
    }
  }
  const datePart = new Date().toISOString().slice(0, ORDER_DATE_SLICE_END).replace(/-/g, '')
  const serial = Math.floor(ORDER_SERIAL_MIN + Math.random() * ORDER_SERIAL_RANGE)
  const orderNumber = `ES${datePart}-${serial}`
  const order: OrderDto & { userId: string } = {
    id: `ord-${Date.now()}`,
    userId,
    orderNumber,
    status: 'Paid',
    subtotal: cart.subtotal,
    discountAmount,
    shippingFee,
    grandTotal: Math.max(0, cart.subtotal - discountAmount + shippingFee),
    appliedCouponCode,
    recipientName: body.recipientName,
    recipientPhone: body.recipientPhone,
    shippingAddressText: `${body.postalCode} ${body.city}${body.addressLine}`.trim(),
    paymentMethod: body.paymentMethod,
    note: body.note ?? '',
    invoiceType: body.invoiceType ?? 'CloudCarrier',
    invoiceCarrier: body.invoiceCarrier ?? null,
    companyTaxId: body.companyTaxId ?? null,
    companyTitle: body.companyTitle ?? null,
    donationCode: body.donationCode ?? null,
    returnReason: null,
    returnNote: null,
    returnRequestedAt: null,
    refundedAt: null,
    createdAt: new Date().toISOString(),
    items: cart.items.map((item) => ({
      productId: item.productId,
      variantId: item.variantId,
      productNameZh: item.productNameZh,
      productNameEn: item.productNameEn,
      variantLabelZh: item.variantLabelZh,
      imageUrl: item.imageUrl,
      unitPrice: item.unitPrice,
      quantity: item.quantity,
      lineTotal: item.lineTotal,
    })),
  }

  eshopMockStore.orders.unshift(order)
  eshopMockStore.carts[userId] = []
  markMemberCouponUsed(userId, appliedCouponCode, orderNumber)

  return order
}

function markMemberCouponUsed(
  userId: string,
  appliedCouponCode: string | null,
  orderNumber: string,
): void {
  if (!appliedCouponCode) {
    return
  }
  const coupon = eshopMockStore.coupons.find((item) => item.code === appliedCouponCode)
  const record =
    coupon &&
    eshopMockStore.memberCoupons.find(
      (entry) => entry.userId === userId && entry.couponId === coupon.id,
    )

  if (record) {
    record.usedAt = new Date().toISOString()
    record.orderNumber = orderNumber
  }
}

function handleOrderRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/orders' && method === 'GET') {
    const user = requireUser()

    return eshopMockStore.orders.filter((order) => !order.userId || order.userId === user.id)
  }
  if (url === '/orders' && method === 'POST') {
    return createOrderRecord(requireUser().id, payload as CreateOrderBody)
  }
  const cancelMatch = ORDER_CANCEL_ROUTE.exec(url)

  if (cancelMatch?.[1] && method === 'POST') {
    requireUser()
    const orderNumber = decodeURIComponent(cancelMatch[1])
    const order = eshopMockStore.orders.find((item) => item.orderNumber === orderNumber)

    if (!order) {
      throw new ApiClientError('NOT_FOUND', '找不到訂單', HTTP_STATUS.NOT_FOUND)
    }
    order.status = 'Cancelled'

    return order
  }
  const returnMatch = ORDER_RETURN_ROUTE.exec(url)

  if (returnMatch?.[1] && method === 'POST') {
    requireUser()
    const orderNumber = decodeURIComponent(returnMatch[1])
    const order = eshopMockStore.orders.find((item) => item.orderNumber === orderNumber)

    if (!order) {
      throw new ApiClientError('NOT_FOUND', '找不到訂單', HTTP_STATUS.NOT_FOUND)
    }
    const body = payload as { reason: string; note?: string }

    order.status = 'ReturnRequested'
    order.returnReason = body.reason
    order.returnNote = body.note ?? ''
    order.returnRequestedAt = new Date().toISOString()

    return order
  }

  return undefined
}

export function handleCartOrderRoutes(method: string, url: string, payload?: unknown): unknown {
  return (
    handleCartRoutes(method, url, payload) ??
    handlePromotionRoutes(method, url, payload) ??
    handleOrderRoutes(method, url, payload)
  )
}
