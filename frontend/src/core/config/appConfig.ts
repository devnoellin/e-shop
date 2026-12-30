export const DEFAULT_LOCALE = 'zh-TW'
export const LOCALE_STORAGE_KEY = 'eshop_locale'
export const GUEST_CART_STORAGE_KEY = 'eshop_guest_cart'
export const FREE_SHIPPING_THRESHOLD = 1500
export const DEFAULT_SHIPPING_FEE = 80

export function isDevMockEnabled(): boolean {
  return Boolean((import.meta.env.DEV || __APP_PREVIEW_MODE__) && __APP_ENABLE_MOCK__)
}
