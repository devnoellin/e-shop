import { ApiClientError } from '@/core/http/httpTypes'
import { eshopMockStore } from './eshopMockData'
import { HTTP_STATUS, resolveCurrentUser, toProductSummary } from './mockHttpHelpers'

const HOME_HIGHLIGHT_COUPON_LIMIT = 3
const RELATED_PRODUCT_LIMIT = 4
const PRODUCT_DETAIL_ROUTE = /^\/products\/([^/]+)$/

function handleStorefrontHome() {
  const user = resolveCurrentUser()
  const claimedIds = new Set(
    user
      ? eshopMockStore.memberCoupons
          .filter((record) => record.userId === user.id)
          .map((record) => record.couponId)
      : [],
  )

  return {
    marquees: eshopMockStore.marquees
      .filter((item) => item.isActive)
      .sort((left, right) => left.sortOrder - right.sortOrder),
    banners: eshopMockStore.banners
      .filter((item) => item.isActive)
      .sort((left, right) => left.sortOrder - right.sortOrder),
    categories: eshopMockStore.categories,
    featuredProducts: eshopMockStore.products
      .filter((item) => item.isPublished && item.isFeatured)
      .map(toProductSummary),
    highlightCoupons: eshopMockStore.coupons
      .filter((coupon) => coupon.isActive)
      .slice(0, HOME_HIGHLIGHT_COUPON_LIMIT)
      .map((coupon) => ({ ...coupon, isClaimed: claimedIds.has(coupon.id) })),
  }
}

function handleQueryProducts(params?: Record<string, unknown>) {
  const category = String(params?.category ?? '').toLowerCase()
  const keyword = String(params?.keyword ?? '').trim().toLowerCase()
  const sort = String(params?.sort ?? 'newest')
  let filteredProducts = eshopMockStore.products
    .filter((item) => item.isPublished)
    .map(toProductSummary)

  if (category && category !== 'all') {
    filteredProducts = filteredProducts.filter((item) => item.categorySlug === category)
  }
  if (keyword) {
    filteredProducts = filteredProducts.filter(
      (item) =>
        item.nameZh.toLowerCase().includes(keyword) ||
        item.nameEn.toLowerCase().includes(keyword) ||
        item.subtitleZh.toLowerCase().includes(keyword),
    )
  }
  if (sort === 'price_asc') {
    filteredProducts.sort((left, right) => left.basePrice - right.basePrice)
  }
  if (sort === 'price_desc') {
    filteredProducts.sort((left, right) => right.basePrice - left.basePrice)
  }

  return filteredProducts
}

function handleProductDetail(slugParam: string) {
  const slug = decodeURIComponent(slugParam)
  const found = eshopMockStore.products.find((item) => item.slug === slug && item.isPublished)

  if (!found) {
    throw new ApiClientError('NOT_FOUND', '找不到此商品', HTTP_STATUS.NOT_FOUND)
  }
  const related = eshopMockStore.products
    .filter((item) => item.isPublished && item.id !== found.id)
    .slice(0, RELATED_PRODUCT_LIMIT)
    .map(toProductSummary)

  return { ...found, relatedProducts: related }
}

export function handleCatalogRoutes(
  method: string,
  url: string,
  params?: Record<string, unknown>,
): unknown {
  if (method !== 'GET') {
    return undefined
  }
  if (url === '/storefront/home') {
    return handleStorefrontHome()
  }
  if (url === '/products/categories') {
    return eshopMockStore.categories
  }
  if (url === '/products') {
    return handleQueryProducts(params)
  }
  const detailMatch = PRODUCT_DETAIL_ROUTE.exec(url)

  if (detailMatch?.[1]) {
    return handleProductDetail(detailMatch[1])
  }

  return undefined
}
