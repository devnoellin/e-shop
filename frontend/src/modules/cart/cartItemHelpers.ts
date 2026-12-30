import type { ComputedRef } from 'vue'
import { cartApi, promotionApi } from '@/api'
import { GUEST_CART_STORAGE_KEY } from '@/core/config/appConfig'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import type { useToast } from '@/core/toast/toastService'
import type { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import type {
  CartItemDto,
  CartProductPick,
  CouponPreviewDto,
  EvaluatedCoupon,
  ProductSummaryDto,
  ProductVariantDto,
} from './cart.types'
import type { useCartStore } from './useCartStore'

export type CartStoreInstance = ReturnType<typeof useCartStore>
export type MemberSessionStoreInstance = ReturnType<typeof useMemberSessionStore>
export type ToastInstance = ReturnType<typeof useToast>

export function readStoredGuestCart(): CartItemDto[] {
  try {
    const raw = localStorage.getItem(GUEST_CART_STORAGE_KEY)

    if (!raw) {
      return []
    }

    return JSON.parse(raw) as CartItemDto[]
  } catch {
    return []
  }
}

export function saveGuestCartItems(cartStore: CartStoreInstance, nextItems: CartItemDto[]): void {
  cartStore.items = nextItems
  localStorage.setItem(GUEST_CART_STORAGE_KEY, JSON.stringify(nextItems))
}

export function applyCouponToStore(
  cartStore: CartStoreInstance,
  preview: CouponPreviewDto | null,
): void {
  cartStore.appliedCoupon = preview
  if (preview) {
    cartStore.couponCodeInput = preview.couponCode
  }
}

export function notifyCartError(toast: ToastInstance, error: unknown): void {
  if (error instanceof ApiClientError) {
    toast.error(error.message)

    return
  }
  toast.error(i18n.global.t('common.operationFailed'))
}

function buildUpdatedGuestItems(
  currentItems: CartItemDto[],
  product: CartProductPick,
  variant: ProductVariantDto,
  quantity: number,
): CartItemDto[] {
  const existing = currentItems.find((item) => item.variantId === variant.id)
  const nextQty = Math.min(variant.stockQuantity, (existing?.quantity ?? 0) + quantity)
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

  return existing
    ? currentItems.map((item) => (item.variantId === variant.id ? nextItem : item))
    : [...currentItems, nextItem]
}

function computeNextGuestQuantityItems(
  currentItems: CartItemDto[],
  variantId: string,
  quantity: number,
): CartItemDto[] {
  if (quantity <= 0) {
    return currentItems.filter((item) => item.variantId !== variantId)
  }

  return currentItems.map((item) => {
    if (item.variantId !== variantId) {
      return item
    }
    const clampedQty = Math.min(item.availableStock, quantity)

    return { ...item, quantity: clampedQty, lineTotal: item.unitPrice * clampedQty }
  })
}

async function executeAddToCart(
  cartStore: CartStoreInstance,
  memberStore: MemberSessionStoreInstance,
  toast: ToastInstance,
  onOpenDrawer: () => void,
  product: CartProductPick,
  variant: ProductVariantDto,
  quantity: number,
  shouldOpenDrawer: boolean,
): Promise<void> {
  if (variant.stockQuantity <= 0) {
    toast.error(i18n.global.t('catalog.outOfStock'))

    return
  }
  if (!memberStore.isAuthenticated) {
    const nextItems = buildUpdatedGuestItems(cartStore.items, product, variant, quantity)

    saveGuestCartItems(cartStore, nextItems)
    toast.success(i18n.global.t('catalog.addedToCart'))
    if (shouldOpenDrawer) {
      onOpenDrawer()
    }

    return
  }

  try {
    const summary = await cartApi.addItem({
      productId: product.id,
      variantId: variant.id,
      quantity,
    })

    cartStore.items = summary.items
    applyCouponToStore(cartStore, null)
    toast.success(i18n.global.t('catalog.addedToCart'))
    if (shouldOpenDrawer) {
      onOpenDrawer()
    }
  } catch (error) {
    notifyCartError(toast, error)
  }
}

export function createCartCouponActions(
  cartStore: CartStoreInstance,
  memberStore: MemberSessionStoreInstance,
  bestCouponSuggestion: ComputedRef<EvaluatedCoupon | null>,
  toast: ToastInstance,
) {
  async function applyCouponCode(code: string, isSilent = false): Promise<boolean> {
    if (!memberStore.isAuthenticated) {
      if (!isSilent) {
        toast.info(i18n.global.t('cart.loginRequiredForCheckout'))
      }

      return false
    }
    const trimmed = code.trim().toUpperCase()

    if (!trimmed) {
      return false
    }

    try {
      const preview = await promotionApi.previewDiscount(trimmed)

      applyCouponToStore(cartStore, preview)
      if (!isSilent) {
        toast.success(i18n.global.t('cart.couponAppliedToast', { code: preview.couponCode }))
      }

      return true
    } catch (error) {
      applyCouponToStore(cartStore, null)
      if (!isSilent) {
        notifyCartError(toast, error)
      }

      return false
    }
  }

  async function applyInputCoupon(): Promise<void> {
    await applyCouponCode(cartStore.couponCodeInput)
  }

  async function pickAndApplyCoupon(code: string): Promise<void> {
    cartStore.couponCodeInput = code
    await applyCouponCode(code)
  }

  async function applyRecommendedCoupon(): Promise<void> {
    const suggestion = bestCouponSuggestion.value

    if (!suggestion) {
      return
    }
    await pickAndApplyCoupon(suggestion.coupon.code)
  }

  function clearCoupon(): void {
    applyCouponToStore(cartStore, null)
  }

  return {
    applyCouponCode,
    applyInputCoupon,
    pickAndApplyCoupon,
    applyRecommendedCoupon,
    clearCoupon,
  }
}

export function createCartItemActions(
  cartStore: CartStoreInstance,
  memberStore: MemberSessionStoreInstance,
  toast: ToastInstance,
  onOpenDrawer: () => void,
  applyCouponCode: (code: string, isSilent?: boolean) => Promise<boolean>,
) {
  async function addToCart(
    product: CartProductPick,
    variant: ProductVariantDto,
    quantity = 1,
    shouldOpenDrawer = true,
  ): Promise<void> {
    await executeAddToCart(
      cartStore,
      memberStore,
      toast,
      onOpenDrawer,
      product,
      variant,
      quantity,
      shouldOpenDrawer,
    )
  }

  function quickAddProduct(product: ProductSummaryDto): void {
    const variant = product.variants.find((item) => item.stockQuantity > 0) ?? product.variants[0]

    if (!variant) {
      return
    }
    void addToCart(product, variant, 1, true)
  }

  async function updateQuantity(variantId: string, quantity: number): Promise<void> {
    if (!memberStore.isAuthenticated) {
      saveGuestCartItems(
        cartStore,
        computeNextGuestQuantityItems(cartStore.items, variantId, quantity),
      )

      return
    }

    try {
      const summary = await cartApi.updateItem(variantId, quantity)

      cartStore.items = summary.items
      if (cartStore.appliedCoupon) {
        await applyCouponCode(cartStore.appliedCoupon.couponCode, true)
      }
    } catch (error) {
      notifyCartError(toast, error)
    }
  }

  async function removeItem(variantId: string): Promise<void> {
    if (!memberStore.isAuthenticated) {
      saveGuestCartItems(
        cartStore,
        cartStore.items.filter((item) => item.variantId !== variantId),
      )

      return
    }

    try {
      const summary = await cartApi.removeItem(variantId)

      cartStore.items = summary.items
      applyCouponToStore(cartStore, null)
    } catch (error) {
      notifyCartError(toast, error)
    }
  }

  return {
    addToCart,
    quickAddProduct,
    updateQuantity,
    removeItem,
  }
}
