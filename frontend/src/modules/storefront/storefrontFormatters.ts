import type { ProductSummaryDto, StorefrontUiState } from './storefront.types'

const SLIDE_NUMBER_PAD_LENGTH = 2

export const MAX_INSTANT_MATCHES = 4

export function formatSlideNumber(slideNumber: number): string {
  return String(slideNumber).padStart(SLIDE_NUMBER_PAD_LENGTH, '0')
}

export function createInitialStorefrontUiState(): StorefrontUiState {
  return {
    isMobileMenuOpen: false,
    heroSlideIndex: 0,
    heroTouchStartX: 0,
  }
}

export function filterInstantSearchProducts(
  featuredProducts: ProductSummaryDto[],
  keyword: string,
): ProductSummaryDto[] {
  const query = keyword.trim().toLowerCase()

  if (!query) {
    return featuredProducts.slice(0, MAX_INSTANT_MATCHES)
  }

  return featuredProducts
    .filter(
      (item) =>
        item.nameZh.toLowerCase().includes(query) ||
        item.nameEn.toLowerCase().includes(query) ||
        item.subtitleZh.toLowerCase().includes(query) ||
        item.subtitleEn.toLowerCase().includes(query) ||
        item.categorySlug.toLowerCase().includes(query),
    )
    .slice(0, MAX_INSTANT_MATCHES)
}
