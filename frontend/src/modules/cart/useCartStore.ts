import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { DEFAULT_SHIPPING_FEE, FREE_SHIPPING_THRESHOLD } from '@/core/config/appConfig'
import type { CartItemDto, CouponPreviewDto } from './cart.types'

/**
 * 購物車商品、側邊抽屜、折扣與運費試算純狀態 Store（零函式、零副作用）。
 */
export const useCartStore = defineStore('cart', () => {
  const items = ref<CartItemDto[]>([])
  const isLoading = ref(false)
  const isDrawerOpen = ref(false)
  const appliedCoupon = ref<CouponPreviewDto | null>(null)
  const couponCodeInput = ref('')

  const totalQuantity = computed(() => items.value.reduce((sum, item) => sum + item.quantity, 0))
  const subtotal = computed(() => items.value.reduce((sum, item) => sum + item.lineTotal, 0))
  const estimatedShippingFee = computed(() => {
    if (subtotal.value === 0 || subtotal.value >= FREE_SHIPPING_THRESHOLD) {
      return 0
    }

    return DEFAULT_SHIPPING_FEE
  })
  const finalShippingFee = computed(() =>
    appliedCoupon.value ? appliedCoupon.value.shippingFee : estimatedShippingFee.value,
  )
  const discountAmount = computed(() => appliedCoupon.value?.discountAmount ?? 0)
  const grandTotal = computed(() =>
    Math.max(0, subtotal.value - discountAmount.value + finalShippingFee.value),
  )
  const remainingForFreeShipping = computed(() =>
    Math.max(0, FREE_SHIPPING_THRESHOLD - subtotal.value),
  )
  const freeShippingPercent = computed(() =>
    Math.min(100, Math.round((subtotal.value / FREE_SHIPPING_THRESHOLD) * 100)),
  )

  return {
    items,
    isLoading,
    isDrawerOpen,
    appliedCoupon,
    couponCodeInput,
    totalQuantity,
    subtotal,
    estimatedShippingFee,
    finalShippingFee,
    discountAmount,
    grandTotal,
    remainingForFreeShipping,
    freeShippingPercent,
  }
})
