<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import UiButton from '@/components/button/UiButton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency } from '@/core/utils/format'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useCartStore } from '@/modules/cart/useCartStore'
import { useCheckoutAction } from './useCheckoutAction'

const { t } = useI18n()
const { tField } = useLocalizedField()
const checkoutAction = useCheckoutAction()
const { bestCouponSuggestion } = checkoutAction
const cartStore = useCartStore()
const cartAction = useCartAction()
</script>

<template>
  <aside class="bg-surface-base p-6 lg:col-span-5 lg:p-10">
    <div class="sticky top-24 space-y-5 border border-line bg-surface-card p-6">
      <h2 class="gallery-section-title">{{ t('cart.drawerTitle') }}</h2>

      <div class="divide-y divide-line">
        <div
          v-for="item in cartStore.items"
          :key="item.variantId"
          class="flex items-center justify-between gap-3 py-3 text-xs"
        >
          <div class="flex items-center gap-3">
            <img
              :src="item.imageUrl"
              :alt="tField(item.productNameZh, item.productNameEn)"
              loading="lazy"
              decoding="async"
              class="h-14 w-12 bg-surface-elevated object-cover"
            />
            <div>
              <p class="text-content-primary">
                {{ tField(item.productNameZh, item.productNameEn) }}
              </p>
              <p class="text-content-muted">
                {{ tField(item.variantLabelZh, item.variantLabelEn) }} × {{ item.quantity }}
              </p>
            </div>
          </div>
          <span class="numeric font-medium">{{ formatCurrency(item.lineTotal) }}</span>
        </div>
      </div>

      <div class="space-y-2.5 border-t border-line pt-4">
        <div
          v-if="
            bestCouponSuggestion &&
            cartStore.appliedCoupon?.couponCode !== bestCouponSuggestion.coupon.code
          "
          class="flex items-center justify-between gap-2 border border-accent/30 bg-accent-soft px-3 py-2 text-xs"
        >
          <span class="text-accent">
            {{
              t('cart.bestCouponBadge', {
                amount: formatCurrency(bestCouponSuggestion.estimatedSavings),
              })
            }}
            (<strong class="numeric">{{ bestCouponSuggestion.coupon.code }}</strong>)
          </span>
          <button
            type="button"
            class="font-medium text-accent underline underline-offset-4 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
            @click="cartAction.applyRecommendedCoupon"
          >
            {{ t('cart.couponApplyRecommended') }}
          </button>
        </div>
        <div class="flex gap-2">
          <input
            v-model="cartStore.couponCodeInput"
            type="text"
            :placeholder="t('cart.couponCodePlaceholder')"
            class="numeric flex-1 border border-line-bright px-3 py-2 text-xs uppercase placeholder:normal-case focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
          />
          <UiButton type="button" size="sm" variant="secondary" @click="cartAction.applyInputCoupon">
            {{ t('cart.applyCoupon') }}
          </UiButton>
        </div>
      </div>

      <div class="space-y-2.5 border-t border-line pt-4 text-sm">
        <div class="flex justify-between">
          <span class="text-content-secondary">{{ t('cart.subtotal') }}</span>
          <span class="numeric">{{ formatCurrency(cartStore.subtotal) }}</span>
        </div>
        <div v-if="cartStore.discountAmount > 0" class="flex justify-between text-accent">
          <span>{{ t('cart.discount') }} ({{ cartStore.appliedCoupon?.couponCode }})</span>
          <span class="numeric">-{{ formatCurrency(cartStore.discountAmount) }}</span>
        </div>
        <div class="flex justify-between">
          <span class="text-content-secondary">{{ t('cart.shipping') }}</span>
          <span class="numeric">
            {{ cartStore.finalShippingFee === 0 ? t('cart.free') : formatCurrency(cartStore.finalShippingFee) }}
          </span>
        </div>
        <div class="flex justify-between border-t border-line pt-3 text-base font-medium">
          <span>{{ t('cart.total') }}</span>
          <span class="numeric">{{ formatCurrency(cartStore.grandTotal) }}</span>
        </div>
      </div>

      <UiButton
        type="submit"
        size="lg"
        is-block
        :is-loading="checkoutAction.isCheckoutBusy.value"
        :is-disabled="cartStore.items.length === 0"
      >
        {{ t('cart.placeOrder') }}
      </UiButton>
    </div>
  </aside>
</template>
