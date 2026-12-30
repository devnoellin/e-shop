<script setup lang="ts">
import { Sparkles } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import { formatCurrency } from '@/core/utils/format'
import { useMemberCouponsStore } from '@/modules/member/coupons/useMemberCouponsStore'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import { useCartAction } from './useCartAction'
import { useCartStore } from './useCartStore'

const { t } = useI18n()
const router = useRouter()
const cartStore = useCartStore()
const cartAction = useCartAction()
const { couponRecommendation } = cartAction
const memberSessionStore = useMemberSessionStore()
const memberCouponsStore = useMemberCouponsStore()
</script>

<template>
  <aside class="bg-surface-base p-6 lg:col-span-4 lg:p-10">
    <div class="space-y-6 border border-line bg-surface-card p-6">
      <div>
        <p class="gallery-section-title">{{ t('cart.applyCoupon') }}</p>
        <form class="mt-3 flex gap-2" @submit.prevent="cartAction.applyInputCoupon">
          <input
            v-model="cartStore.couponCodeInput"
            type="text"
            :placeholder="t('cart.couponCodePlaceholder')"
            class="numeric flex-1 border border-line-bright bg-surface-card px-3 py-2 text-xs uppercase placeholder:normal-case focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
          />
          <UiButton type="submit" size="sm" variant="secondary">
            {{ t('cart.applyCoupon') }}
          </UiButton>
        </form>

        <div
          v-if="cartStore.appliedCoupon"
          class="mt-3 flex items-center justify-between border border-accent/25 bg-accent-soft px-3 py-2 text-xs"
        >
          <span class="numeric font-medium text-accent">
            {{ cartStore.appliedCoupon.couponCode }}
          </span>
          <button
            type="button"
            class="text-content-secondary underline hover:text-content-primary focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
            @click="cartAction.clearCoupon()"
          >
            {{ t('cart.clearCoupon') }}
          </button>
        </div>

        <div v-if="memberSessionStore.isAuthenticated && memberCouponsStore.coupons.length > 0" class="mt-4 space-y-3">
          <!-- Smart Best-Value Recommendation Banner -->
          <div
            v-if="
              couponRecommendation.bestEligible &&
              cartStore.appliedCoupon?.couponCode !== couponRecommendation.bestEligible.coupon.code
            "
            class="flex items-center justify-between gap-2 border border-accent/30 bg-accent-soft px-3.5 py-2.5 text-xs"
          >
            <div class="min-w-0">
              <p class="flex items-center gap-1.5 font-medium text-accent">
                <Sparkles class="h-3.5 w-3.5 shrink-0" />
                <span>
                  {{
                    t('cart.bestCouponBadge', {
                      amount: formatCurrency(couponRecommendation.bestEligible.estimatedSavings),
                    })
                  }}
                </span>
              </p>
              <p class="numeric mt-0.5 truncate text-[11px] text-content-secondary">
                {{ couponRecommendation.bestEligible.coupon.code }}
              </p>
            </div>
            <UiButton
              size="sm"
              variant="accent"
              @click="cartAction.pickAndApplyCoupon(couponRecommendation.bestEligible.coupon.code)"
            >
              {{ t('cart.couponApplyRecommended') }}
            </UiButton>
          </div>

          <p
            v-else-if="couponRecommendation.nextUnlockable"
            class="border border-line bg-surface-elevated px-3 py-2 text-[11px] text-content-secondary"
          >
            <span class="numeric font-medium text-content-primary">
              {{ couponRecommendation.nextUnlockable.coupon.code }}
            </span>
            —
            {{
              t('cart.couponGapHint', {
                amount: formatCurrency(couponRecommendation.nextUnlockable.amountNeeded),
              })
            }}
          </p>

          <p class="text-[11px] text-content-muted">{{ t('cart.selectMyCoupon') }}</p>
          <div class="flex flex-wrap gap-2">
            <button
              v-for="item in couponRecommendation.allEvaluated"
              :key="item.coupon.memberCouponId"
              type="button"
              class="numeric border px-2.5 py-1 text-[11px] transition-colors focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
              :class="
                item.isEligible
                  ? 'border-line-bright text-content-primary hover:border-brand'
                  : 'border-line text-content-muted opacity-70'
              "
              @click="cartAction.pickAndApplyCoupon(item.coupon.code)"
            >
              {{ item.coupon.code }}
            </button>
          </div>
        </div>
      </div>

      <div class="space-y-3 border-t border-line pt-5 text-sm">
        <div class="flex justify-between">
          <span class="text-content-secondary">{{ t('cart.subtotal') }}</span>
          <span class="numeric">{{ formatCurrency(cartStore.subtotal) }}</span>
        </div>
        <div v-if="cartStore.discountAmount > 0" class="flex justify-between text-accent">
          <span>{{ t('cart.discount') }}</span>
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

      <div
        v-if="!memberSessionStore.isAuthenticated"
        class="border border-line bg-surface-elevated p-3 text-xs text-content-secondary"
      >
        {{ t('cart.loginRequiredForCheckout') }}
      </div>

      <UiButton size="lg" is-block @click="router.push('/checkout')">
        {{ t('cart.proceedCheckout') }}
      </UiButton>

      <div v-if="cartStore.remainingForFreeShipping <= 0" class="text-center">
        <UiBadge tone="success" class="max-w-full whitespace-normal leading-snug">
          {{ t('cart.freeShippingUnlocked') }}
        </UiBadge>
      </div>
    </div>
  </aside>
</template>
