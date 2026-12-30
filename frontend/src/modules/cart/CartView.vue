<script setup lang="ts">
import { onMounted } from 'vue'
import { Minus, Plus, Trash2 } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import UiButton from '@/components/button/UiButton.vue'
import UiEmptyState from '@/components/state/UiEmptyState.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency } from '@/core/utils/format'
import CartSummarySidebar from './CartSummarySidebar.vue'
import { useCartAction } from './useCartAction'
import { useCartStore } from './useCartStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const router = useRouter()
const cartStore = useCartStore()
const cartAction = useCartAction()

onMounted(() => {
  void cartAction.initializeCartPage()
})
</script>

<template>
  <div class="mx-auto max-w-[1440px]">
    <section class="border-b border-line bg-surface-card px-6 py-10 lg:px-10">
      <p class="gallery-section-title text-content-muted">SHOPPING BAG</p>
      <h1 class="mt-2 font-serif text-4xl font-normal text-content-primary">{{ t('cart.title') }}</h1>
    </section>

    <section v-if="cartStore.items.length === 0" class="p-8 lg:p-12">
      <UiEmptyState :title="t('cart.emptyTitle')" :description="t('cart.emptyDesc')">
        <template #action>
          <UiButton @click="router.push('/shop')">{{ t('cart.continueShopping') }}</UiButton>
        </template>
      </UiEmptyState>
    </section>

    <section v-else class="grid grid-cols-1 pb-16 lg:grid-cols-12 lg:pb-24">
      <!-- Left: Cart Items -->
      <div class="divide-y divide-line border-b border-line bg-surface-card lg:col-span-8 lg:border-b-0 lg:border-r">
        <div
          v-for="item in cartStore.items"
          :key="item.variantId"
          class="flex flex-col gap-5 p-6 sm:flex-row sm:items-center lg:px-10"
        >
          <img
            :src="item.imageUrl"
            :alt="tField(item.productNameZh, item.productNameEn)"
            loading="lazy"
            decoding="async"
            class="h-28 w-24 shrink-0 bg-surface-elevated object-cover"
          />

          <div class="flex flex-1 flex-col gap-1">
            <RouterLink
              :to="`/products/${item.slug}`"
              class="font-serif text-lg text-content-primary hover:text-accent"
            >
              {{ tField(item.productNameZh, item.productNameEn) }}
            </RouterLink>
            <p class="text-xs text-content-muted">
              {{ tField(item.variantLabelZh, item.variantLabelEn) }}
            </p>
            <p class="numeric mt-1 text-xs text-content-secondary">
              {{ formatCurrency(item.unitPrice) }}
            </p>
          </div>

          <div class="flex items-center justify-between gap-6 sm:justify-end">
            <div class="inline-flex items-center border border-line">
              <button
                type="button"
                class="px-2.5 py-2 text-content-secondary hover:bg-surface-elevated focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
                @click="cartAction.updateQuantity(item.variantId, item.quantity - 1)"
              >
                <Minus class="h-3.5 w-3.5" />
              </button>
              <span class="numeric w-9 text-center text-xs">{{ item.quantity }}</span>
              <button
                type="button"
                class="px-2.5 py-2 text-content-secondary hover:bg-surface-elevated focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
                @click="cartAction.updateQuantity(item.variantId, item.quantity + 1)"
              >
                <Plus class="h-3.5 w-3.5" />
              </button>
            </div>

            <span class="numeric w-24 text-right text-sm font-medium text-content-primary">
              {{ formatCurrency(item.lineTotal) }}
            </span>

            <button
              type="button"
              class="text-content-muted transition-colors hover:text-status-danger focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
              :aria-label="t('cart.remove')"
              @click="cartAction.removeItem(item.variantId)"
            >
              <Trash2 class="h-4 w-4" />
            </button>
          </div>
        </div>
      </div>

      <!-- Right: Coupon & Summary -->
      <CartSummarySidebar />
    </section>
  </div>
</template>
