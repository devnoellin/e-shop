<script setup lang="ts">
import { onMounted, onUnmounted, useId } from 'vue'
import { Minus, Plus, ShoppingBag, Trash2, X } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiButton from '@/components/button/UiButton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency } from '@/core/utils/format'
import { useCartAction } from './useCartAction'
import { useCartStore } from './useCartStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const cartStore = useCartStore()
const cartAction = useCartAction()
const drawerTitleId = useId()

onMounted(() => {
  cartAction.bindDrawerEscape()
})

onUnmounted(() => {
  cartAction.unbindDrawerEscape()
})
</script>

<template>
  <Teleport to="body">
    <div
      v-if="cartStore.isDrawerOpen"
      class="fixed inset-0 z-50 flex justify-end bg-brand/30 backdrop-blur-[1px]"
      @click.self="cartAction.closeDrawer()"
    >
      <aside
        role="dialog"
        aria-modal="true"
        :aria-labelledby="drawerTitleId"
        class="flex h-full w-full max-w-md flex-col border-l border-line bg-surface-card shadow-drawer"
      >
        <header class="flex items-center justify-between border-b border-line px-6 py-5">
          <div class="flex items-center gap-2.5">
            <ShoppingBag class="h-4 w-4 text-content-primary" />
            <h2 :id="drawerTitleId" class="gallery-section-title">{{ t('cart.drawerTitle') }}</h2>
            <span class="numeric text-xs text-content-muted">({{ cartStore.totalQuantity }})</span>
          </div>
          <button
            type="button"
            class="p-1 text-content-muted transition-colors hover:text-content-primary focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
            :aria-label="t('common.close')"
            @click="cartAction.closeDrawer()"
          >
            <X class="h-4 w-4" />
          </button>
        </header>

        <div class="border-b border-line bg-surface-elevated/70 px-6 py-3">
          <p class="text-xs text-content-secondary">
            {{
              cartStore.remainingForFreeShipping > 0
                ? t('cart.freeShippingProgress', {
                    amount: formatCurrency(cartStore.remainingForFreeShipping),
                  })
                : t('cart.freeShippingUnlocked')
            }}
          </p>
          <div class="mt-2 h-1 w-full overflow-hidden bg-line">
            <div
              class="h-full bg-brand transition-all duration-300"
              :style="{ width: `${cartStore.freeShippingPercent}%` }"
            />
          </div>
        </div>

        <div v-if="cartStore.items.length === 0" class="flex flex-1 flex-col items-center justify-center px-8 text-center">
          <p class="font-serif text-xl text-content-primary">{{ t('cart.emptyTitle') }}</p>
          <p class="mt-2 text-xs leading-relaxed text-content-secondary">{{ t('cart.emptyDesc') }}</p>
          <UiButton class="mt-6" variant="secondary" @click="cartAction.navigateAndCloseDrawer('/shop')">
            {{ t('cart.continueShopping') }}
          </UiButton>
        </div>

        <div v-else class="flex-1 divide-y divide-line overflow-y-auto px-6">
          <div
            v-for="item in cartStore.items"
            :key="item.variantId"
            class="flex gap-4 py-5"
          >
            <img
              :src="item.imageUrl"
              :alt="tField(item.productNameZh, item.productNameEn)"
              loading="lazy"
              decoding="async"
              class="h-24 w-20 shrink-0 bg-surface-elevated object-cover"
            />
            <div class="flex flex-1 flex-col justify-between">
              <div class="flex items-start justify-between gap-2">
                <div>
                  <RouterLink
                    :to="`/products/${item.slug}`"
                    class="text-sm text-content-primary hover:text-accent"
                    @click="cartAction.closeDrawer()"
                  >
                    {{ tField(item.productNameZh, item.productNameEn) }}
                  </RouterLink>
                  <p class="mt-0.5 text-xs text-content-muted">
                    {{ tField(item.variantLabelZh, item.variantLabelEn) }}
                  </p>
                </div>
                <button
                  type="button"
                  class="text-content-muted transition-colors hover:text-status-danger focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
                  :aria-label="t('cart.remove')"
                  @click="cartAction.removeItem(item.variantId)"
                >
                  <Trash2 class="h-3.5 w-3.5" />
                </button>
              </div>

              <div class="flex items-center justify-between">
                <div class="inline-flex items-center border border-line">
                  <button
                    type="button"
                    class="px-2 py-1 text-content-secondary hover:bg-surface-elevated focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
                    @click="cartAction.updateQuantity(item.variantId, item.quantity - 1)"
                  >
                    <Minus class="h-3 w-3" />
                  </button>
                  <span class="numeric px-3 text-xs text-content-primary">{{ item.quantity }}</span>
                  <button
                    type="button"
                    class="px-2 py-1 text-content-secondary hover:bg-surface-elevated focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
                    @click="cartAction.updateQuantity(item.variantId, item.quantity + 1)"
                  >
                    <Plus class="h-3 w-3" />
                  </button>
                </div>
                <span class="numeric text-xs font-medium text-content-primary">
                  {{ formatCurrency(item.lineTotal) }}
                </span>
              </div>
            </div>
          </div>
        </div>

        <footer v-if="cartStore.items.length > 0" class="space-y-3 border-t border-line bg-surface-base px-6 py-5">
          <div class="flex items-center justify-between text-sm">
            <span class="text-content-secondary">{{ t('cart.subtotal') }}</span>
            <span class="numeric font-medium text-content-primary">
              {{ formatCurrency(cartStore.subtotal) }}
            </span>
          </div>
          <div class="grid grid-cols-2 gap-2.5 pt-1">
            <UiButton variant="secondary" is-block @click="cartAction.navigateAndCloseDrawer('/cart')">
              {{ t('cart.viewCart') }}
            </UiButton>
            <UiButton variant="primary" is-block @click="cartAction.navigateAndCloseDrawer('/checkout')">
              {{ t('cart.proceedCheckout') }}
            </UiButton>
          </div>
        </footer>
      </aside>
    </div>
  </Teleport>
</template>
