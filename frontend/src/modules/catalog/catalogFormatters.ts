import type { ProductSummaryDto, ProductVariantDto } from '@/core/types/commerceTypes'
import type { CatalogFilterState } from './catalog.types'

type TranslatorFn = (key: string, params?: Record<string, unknown>) => string

const LOW_STOCK_THRESHOLD = 10
const PRICE_TIER_LOW_THRESHOLD = 800
const PRICE_TIER_HIGH_THRESHOLD = 1500
const DEFAULT_SCENE_IMAGE = '/images/hero/bento-linen.jpg'

export function matchesCatalogFilter(
  product: ProductSummaryDto,
  filterState: CatalogFilterState,
): boolean {
  if (filterState.isInStockOnly && product.totalStock <= 0) {
    return false
  }
  if (filterState.priceRange === 'under800' && product.basePrice >= PRICE_TIER_LOW_THRESHOLD) {
    return false
  }
  if (
    filterState.priceRange === '800to1500' &&
    (product.basePrice < PRICE_TIER_LOW_THRESHOLD || product.basePrice > PRICE_TIER_HIGH_THRESHOLD)
  ) {
    return false
  }
  if (filterState.priceRange === 'over1500' && product.basePrice <= PRICE_TIER_HIGH_THRESHOLD) {
    return false
  }

  return true
}

const SCENE_IMAGE_BY_CATEGORY: Record<string, string> = {
  kitchen: '/images/hero/kv-morning-oak.jpg',
  living: '/images/hero/kv-linen-living.jpg',
  storage: '/images/hero/kv-modular-desk.jpg',
  desk: '/images/hero/kv-modular-desk.jpg',
  aroma: '/images/hero/bento-aroma.jpg',
}

export function resolveCategorySceneImage(categorySlug: string): string {
  return SCENE_IMAGE_BY_CATEGORY[categorySlug] ?? DEFAULT_SCENE_IMAGE
}

export function resolveStockBadgeTone(stockQuantity: number): 'success' | 'warning' | 'danger' {
  if (stockQuantity <= 0) {
    return 'danger'
  }
  if (stockQuantity <= LOW_STOCK_THRESHOLD) {
    return 'warning'
  }

  return 'success'
}

export function resolveStockBadgeLabel(stockQuantity: number, translate: TranslatorFn): string {
  if (stockQuantity <= 0) {
    return translate('catalog.outOfStock')
  }
  if (stockQuantity <= LOW_STOCK_THRESHOLD) {
    return translate('catalog.lowStock', { count: stockQuantity })
  }

  return translate('catalog.inStock')
}

export function resolveQuickAddVariant(product: ProductSummaryDto): ProductVariantDto | null {
  return (
    product.variants.find((candidate) => candidate.stockQuantity > 0) ?? product.variants[0] ?? null
  )
}
