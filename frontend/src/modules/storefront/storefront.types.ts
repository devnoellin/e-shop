import type {
  CategoryDto,
  CouponDto,
  HeroBannerDto,
  MarqueeDto,
  ProductSummaryDto,
} from '@/api/apiTypes'

export type {
  CategoryDto,
  CouponDto,
  HeroBannerDto,
  MarqueeDto,
  ProductSummaryDto,
  StorefrontHomeDto,
} from '@/api/apiTypes'

/** 首頁策展聚合載入資料 */
export interface StorefrontHomePayload {
  marquees: MarqueeDto[]
  banners: HeroBannerDto[]
  categories: CategoryDto[]
  featuredProducts: ProductSummaryDto[]
  highlightCoupons: CouponDto[]
}

/** 前台導覽列與首頁輪播互動狀態 */
export interface StorefrontUiState {
  isMobileMenuOpen: boolean
  heroSlideIndex: number
  heroTouchStartX: number
}
