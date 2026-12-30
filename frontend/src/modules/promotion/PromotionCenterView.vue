<script setup lang="ts">
import { onMounted } from 'vue'
import { Ticket } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency, formatDateOnly } from '@/core/utils/format'
import { formatBenefitValue, resolveTypeLabel } from './promotionFormatters'
import { usePromotionAction } from './usePromotionAction'
import { usePromotionStore } from './usePromotionStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const router = useRouter()
const promotionStore = usePromotionStore()
const promotionAction = usePromotionAction()

onMounted(() => {
  void promotionAction.loadCoupons()
})
</script>

<template>
  <div class="mx-auto max-w-[1440px]">
    <section class="border-b border-line bg-surface-card px-6 py-12 lg:px-10">
      <p class="gallery-section-title text-accent">SEASONAL VOUCHERS</p>
      <h1 class="mt-2 font-serif text-4xl font-normal text-content-primary">
        {{ t('promotion.title') }}
      </h1>
      <p class="mt-2 max-w-xl text-sm text-content-secondary">
        {{ t('promotion.subtitle') }}
      </p>
    </section>

    <section class="grid grid-cols-1 gap-6 px-6 py-10 pb-20 md:grid-cols-2 lg:px-10 lg:py-12 lg:pb-24">
      <article
        v-for="coupon in promotionStore.coupons"
        :key="coupon.id"
        class="grid grid-cols-1 border border-line bg-surface-card sm:grid-cols-12"
      >
        <div
          class="flex flex-col justify-between border-b border-dashed border-line-bright bg-surface-elevated p-6 sm:col-span-4 sm:border-b-0 sm:border-r"
        >
          <div class="flex items-center gap-2 text-accent">
            <Ticket class="h-4 w-4" />
            <span class="text-[11px] font-medium uppercase tracking-[0.14em]">
              {{ resolveTypeLabel(coupon, t) }}
            </span>
          </div>
          <p class="numeric mt-5 text-2xl font-medium text-content-primary">
            {{ formatBenefitValue(coupon, t) }}
          </p>
          <p class="numeric mt-3 text-[11px] tracking-[0.14em] text-content-muted">
            {{ coupon.code }}
          </p>
        </div>

        <div class="flex flex-col justify-between p-6 sm:col-span-8">
          <div>
            <div class="flex items-start justify-between gap-2">
              <h2 class="font-serif text-xl text-content-primary">
                {{ tField(coupon.titleZh, coupon.titleEn) }}
              </h2>
              <UiBadge v-if="coupon.isClaimed" tone="success">{{ t('promotion.claimed') }}</UiBadge>
            </div>
            <p class="mt-2 text-xs leading-relaxed text-content-secondary">
              {{ tField(coupon.descriptionZh, coupon.descriptionEn) }}
            </p>
            <div class="mt-4 flex flex-wrap gap-x-4 gap-y-1 text-[11px] text-content-muted">
              <span>{{ t('promotion.minSpend', { amount: formatCurrency(coupon.minOrderAmount) }) }}</span>
              <span v-if="coupon.maxDiscountAmount">
                {{ t('promotion.maxDiscount', { amount: formatCurrency(coupon.maxDiscountAmount) }) }}
              </span>
              <span>{{ t('promotion.validUntil', { date: formatDateOnly(coupon.endsAt) }) }}</span>
            </div>
          </div>

          <div class="mt-6 flex items-center justify-between border-t border-line pt-4">
            <span class="numeric text-[11px] text-content-muted">
              {{ coupon.claimedCount }} / {{ coupon.totalLimit }}
            </span>
            <UiButton
              v-if="!coupon.isClaimed"
              size="sm"
              :is-disabled="coupon.claimedCount >= coupon.totalLimit"
              :is-loading="promotionStore.claimingCode === coupon.code"
              @click="promotionAction.claimCouponWithAuthGuard(coupon.code)"
            >
              {{ coupon.claimedCount >= coupon.totalLimit ? t('promotion.soldOut') : t('promotion.claim') }}
            </UiButton>
            <UiButton v-else size="sm" variant="secondary" @click="router.push('/shop')">
              {{ t('promotion.useNow') }}
            </UiButton>
          </div>
        </div>
      </article>
    </section>
  </div>
</template>
