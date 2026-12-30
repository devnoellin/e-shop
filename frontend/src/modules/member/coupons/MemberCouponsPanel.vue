<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiEmptyState from '@/components/state/UiEmptyState.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatDateOnly } from '@/core/utils/format'
import { resolveCouponLabel, resolveCouponTone } from './memberCouponFormatters'
import { useMemberCouponsStore } from './useMemberCouponsStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const router = useRouter()
const memberCouponsStore = useMemberCouponsStore()
</script>

<template>
  <div class="mt-8">
    <UiEmptyState v-if="memberCouponsStore.coupons.length === 0" :title="t('member.noCoupons')">
      <template #action>
        <UiButton @click="router.push('/offers')">{{ t('member.goClaimCoupons') }}</UiButton>
      </template>
    </UiEmptyState>
    <div v-else class="grid grid-cols-1 gap-4 md:grid-cols-2">
      <div
        v-for="coupon in memberCouponsStore.coupons"
        :key="coupon.memberCouponId"
        class="flex items-center justify-between border border-line bg-surface-card p-6"
      >
        <div>
          <div class="flex items-center gap-2.5">
            <span class="numeric text-sm font-medium text-accent">{{ coupon.code }}</span>
            <UiBadge :tone="resolveCouponTone(coupon.isUsed, coupon.isExpired)">
              {{ resolveCouponLabel(coupon.isUsed, coupon.isExpired, t) }}
            </UiBadge>
          </div>
          <p class="mt-2 font-serif text-lg text-content-primary">
            {{ tField(coupon.titleZh, coupon.titleEn) }}
          </p>
          <p class="mt-1 text-xs text-content-muted">
            {{ t('promotion.validUntil', { date: formatDateOnly(coupon.endsAt) }) }}
          </p>
        </div>
        <UiButton
          v-if="!coupon.isUsed && !coupon.isExpired"
          size="sm"
          variant="secondary"
          @click="router.push('/cart')"
        >
          {{ t('promotion.useNow') }}
        </UiButton>
      </div>
    </div>
  </div>
</template>
