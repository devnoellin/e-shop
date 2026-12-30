import type {
  AdminOverviewDto,
  CouponDto,
  HeroBannerDto,
  MarqueeDto,
  OrderDto,
  ProductDetailDto,
} from '@/api/apiTypes'
import { ApiClientError } from '@/core/http/httpTypes'
import { eshopMockStore } from './eshopMockData'
import { HTTP_STATUS, MS_PER_DAY, requireAdmin, toProductSummary } from './mockHttpHelpers'

const LOW_STOCK_THRESHOLD = 10
const RECENT_ORDER_LIMIT = 6

const ADMIN_MEMBER_ROUTE = /^\/admin\/members\/([^/]+)$/
const ADMIN_PRODUCT_ROUTE = /^\/admin\/products\/([^/]+)$/
const ADMIN_VARIANT_STOCK_ROUTE = /^\/admin\/variants\/([^/]+)\/stock$/
const ADMIN_COUPON_ROUTE = /^\/admin\/coupons\/([^/]+)$/
const ADMIN_ORDER_STATUS_ROUTE = /^\/admin\/orders\/([^/]+)\/status$/
const ADMIN_ORDER_APPROVE_RETURN_ROUTE = /^\/admin\/orders\/([^/]+)\/return\/approve$/
const ADMIN_ORDER_REJECT_RETURN_ROUTE = /^\/admin\/orders\/([^/]+)\/return\/reject$/
const ADMIN_MARQUEE_ROUTE = /^\/admin\/marquees\/([^/]+)$/
const ADMIN_BANNER_ROUTE = /^\/admin\/banners\/([^/]+)$/

interface AdminCreateProductBody {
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

function handleAdminOverviewAndMembers(method: string, url: string, payload?: unknown): unknown {
  if (url === '/admin/overview' && method === 'GET') {
    requireAdmin()
    const lowStockItems = eshopMockStore.products.flatMap((product) =>
      product.variants
        .filter((variant) => variant.stockQuantity <= LOW_STOCK_THRESHOLD)
        .map((variant) => ({
          productId: product.id,
          variantId: variant.id,
          productNameZh: product.nameZh,
          variantLabelZh: variant.labelZh,
          stockQuantity: variant.stockQuantity,
        })),
    )
    const overview: AdminOverviewDto = {
      totalRevenue: eshopMockStore.orders
        .filter((order) => order.status !== 'Cancelled')
        .reduce((sum, order) => sum + order.grandTotal, 0),
      totalOrders: eshopMockStore.orders.length,
      totalMembers: eshopMockStore.users.length,
      lowStockCount: lowStockItems.length,
      recentOrders: eshopMockStore.orders.slice(0, RECENT_ORDER_LIMIT),
      lowStockItems,
    }

    return overview
  }
  if (url === '/admin/members' && method === 'GET') {
    requireAdmin()

    return eshopMockStore.users.map(({ password: _password, ...member }) => {
      void _password

      return member
    })
  }
  const memberMatch = ADMIN_MEMBER_ROUTE.exec(url)

  if (memberMatch?.[1] && method === 'PUT') {
    requireAdmin()
    const user = eshopMockStore.users.find((candidate) => candidate.id === memberMatch[1])

    if (!user) {
      throw new ApiClientError('NOT_FOUND', '找不到會員', HTTP_STATUS.NOT_FOUND)
    }
    const body = payload as { role: 'Member' | 'Admin'; isActive: boolean }

    user.role = body.role
    user.isActive = body.isActive

    return user
  }

  return undefined
}

function handleAdminProductRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/admin/products' && method === 'GET') {
    requireAdmin()

    return eshopMockStore.products.map(toProductSummary)
  }
  if (url === '/admin/products' && method === 'POST') {
    requireAdmin()
    const body = payload as AdminCreateProductBody
    const created: ProductDetailDto = {
      id: `p-${Date.now()}`,
      slug: body.slug,
      nameZh: body.nameZh,
      nameEn: body.nameEn,
      subtitleZh: body.subtitleZh,
      subtitleEn: body.subtitleEn,
      descriptionZh: body.subtitleZh,
      descriptionEn: body.subtitleEn,
      materialZh: '天然選材製作',
      materialEn: 'Crafted from natural materials',
      categorySlug: body.categorySlug,
      basePrice: body.basePrice,
      imageUrl: body.imageUrl || '/images/products/ceramic-cup.jpg',
      isPublished: true,
      isFeatured: true,
      variants: [
        {
          id: `v-${Date.now()}`,
          sku: body.sku,
          labelZh: body.variantLabelZh,
          labelEn: body.variantLabelEn,
          colorHex: '#E8E3D9',
          price: body.basePrice,
          stockQuantity: body.initialStock,
        },
      ],
      relatedProducts: [],
    }

    eshopMockStore.products.unshift(created)

    return toProductSummary(created)
  }
  const productMatch = ADMIN_PRODUCT_ROUTE.exec(url)

  if (productMatch?.[1] && method === 'PUT') {
    requireAdmin()
    const product = eshopMockStore.products.find((item) => item.id === productMatch[1])

    if (!product) {
      throw new ApiClientError('NOT_FOUND', '找不到商品', HTTP_STATUS.NOT_FOUND)
    }
    Object.assign(product, payload)

    return toProductSummary(product)
  }
  const stockMatch = ADMIN_VARIANT_STOCK_ROUTE.exec(url)

  if (stockMatch?.[1] && method === 'PUT') {
    requireAdmin()
    const variant = eshopMockStore.products
      .flatMap((product) => product.variants)
      .find((candidate) => candidate.id === stockMatch[1])

    if (!variant) {
      throw new ApiClientError('NOT_FOUND', '找不到規格', HTTP_STATUS.NOT_FOUND)
    }
    variant.stockQuantity = (payload as { stockQuantity: number }).stockQuantity

    return variant
  }

  return undefined
}

function handleAdminCouponRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/admin/coupons' && method === 'GET') {
    requireAdmin()

    return eshopMockStore.coupons
  }
  if (url === '/admin/coupons' && method === 'POST') {
    requireAdmin()
    const body = payload as Omit<
      CouponDto,
      'id' | 'claimedCount' | 'startsAt' | 'endsAt' | 'isActive' | 'isClaimed'
    > & { validDays: number }
    const created: CouponDto = {
      id: `cp-${Date.now()}`,
      code: body.code.toUpperCase(),
      titleZh: body.titleZh,
      titleEn: body.titleEn,
      descriptionZh: body.descriptionZh,
      descriptionEn: body.descriptionEn,
      discountType: body.discountType,
      discountValue: body.discountValue,
      minOrderAmount: body.minOrderAmount,
      maxDiscountAmount: body.maxDiscountAmount,
      totalLimit: body.totalLimit,
      claimedCount: 0,
      startsAt: new Date().toISOString(),
      endsAt: new Date(Date.now() + body.validDays * MS_PER_DAY).toISOString(),
      isActive: true,
      isClaimed: false,
    }

    eshopMockStore.coupons.unshift(created)

    return created
  }
  const couponMatch = ADMIN_COUPON_ROUTE.exec(url)

  if (couponMatch?.[1] && method === 'PUT') {
    requireAdmin()
    const coupon = eshopMockStore.coupons.find((item) => item.id === couponMatch[1])

    if (!coupon) {
      throw new ApiClientError('NOT_FOUND', '找不到優惠券', HTTP_STATUS.NOT_FOUND)
    }
    Object.assign(coupon, payload)

    return coupon
  }

  return undefined
}

function findOrderOrThrow(encodedOrderNumber: string) {
  const orderNumber = decodeURIComponent(encodedOrderNumber)
  const order = eshopMockStore.orders.find((item) => item.orderNumber === orderNumber)

  if (!order) {
    throw new ApiClientError('NOT_FOUND', '找不到訂單', HTTP_STATUS.NOT_FOUND)
  }

  return order
}

function handleAdminOrderRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/admin/orders' && method === 'GET') {
    requireAdmin()

    return eshopMockStore.orders
  }
  const statusMatch = ADMIN_ORDER_STATUS_ROUTE.exec(url)

  if (statusMatch?.[1] && method === 'PUT') {
    requireAdmin()
    const order = findOrderOrThrow(statusMatch[1])

    order.status = (payload as { status: OrderDto['status'] }).status

    return order
  }
  const approveMatch = ADMIN_ORDER_APPROVE_RETURN_ROUTE.exec(url)

  if (approveMatch?.[1] && method === 'POST') {
    requireAdmin()
    const order = findOrderOrThrow(approveMatch[1])

    order.status = 'Refunded'
    order.refundedAt = new Date().toISOString()
    for (const item of order.items) {
      const variant = eshopMockStore.products
        .flatMap((product) => product.variants)
        .find((candidate) => candidate.id === item.variantId)

      if (variant) {
        variant.stockQuantity += item.quantity
      }
    }

    return order
  }
  const rejectMatch = ADMIN_ORDER_REJECT_RETURN_ROUTE.exec(url)

  if (rejectMatch?.[1] && method === 'POST') {
    requireAdmin()
    const order = findOrderOrThrow(rejectMatch[1])

    order.status = 'Completed'

    return order
  }

  return undefined
}

function handleAdminContentRoutes(method: string, url: string, payload?: unknown): unknown {
  if (url === '/admin/content' && method === 'GET') {
    requireAdmin()

    return { marquees: eshopMockStore.marquees, banners: eshopMockStore.banners }
  }
  if (url === '/admin/marquees' && method === 'POST') {
    requireAdmin()
    const created: MarqueeDto = { id: `mq-${Date.now()}`, ...(payload as Omit<MarqueeDto, 'id'>) }

    eshopMockStore.marquees.push(created)

    return created
  }
  const marqueeMatch = ADMIN_MARQUEE_ROUTE.exec(url)

  if (marqueeMatch?.[1] && method === 'DELETE') {
    requireAdmin()
    eshopMockStore.marquees = eshopMockStore.marquees.filter((item) => item.id !== marqueeMatch[1])

    return true
  }
  if (url === '/admin/banners' && method === 'POST') {
    requireAdmin()
    const created: HeroBannerDto = {
      id: `bn-${Date.now()}`,
      ...(payload as Omit<HeroBannerDto, 'id'>),
    }

    eshopMockStore.banners.push(created)

    return created
  }
  const bannerMatch = ADMIN_BANNER_ROUTE.exec(url)

  if (bannerMatch?.[1] && method === 'DELETE') {
    requireAdmin()
    eshopMockStore.banners = eshopMockStore.banners.filter((item) => item.id !== bannerMatch[1])

    return true
  }

  return undefined
}

export function handleAdminRoutes(method: string, url: string, payload?: unknown): unknown {
  return (
    handleAdminOverviewAndMembers(method, url, payload) ??
    handleAdminProductRoutes(method, url, payload) ??
    handleAdminCouponRoutes(method, url, payload) ??
    handleAdminOrderRoutes(method, url, payload) ??
    handleAdminContentRoutes(method, url, payload)
  )
}
