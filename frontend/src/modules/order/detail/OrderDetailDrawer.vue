<script setup lang="ts">
import { onMounted, onUnmounted, useId } from 'vue'
import { Check, Package, RotateCcw, Truck, X } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency, formatDateTime } from '@/core/utils/format'
import { useOrderListAction } from '../list/useOrderListAction'
import { useOrderDetailAction } from './useOrderDetailAction'
import { useOrderDetailStore } from './useOrderDetailStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const orderDetailStore = useOrderDetailStore()
const orderDetailAction = useOrderDetailAction()
const orderListAction = useOrderListAction()
const orderDrawerTitleId = useId()

onMounted(() => {
  orderDetailAction.bindOrderDrawerEscape()
})

onUnmounted(() => {
  orderDetailAction.unbindOrderDrawerEscape()
})
</script>

<template>
  <Teleport to="body">
    <div
      v-if="orderDetailStore.selectedOrder"
      class="fixed inset-0 z-50 flex justify-end bg-brand/35 backdrop-blur-[1px]"
      @click.self="orderDetailAction.closeOrderDetail"
    >
      <aside
        role="dialog"
        aria-modal="true"
        :aria-labelledby="orderDrawerTitleId"
        class="flex h-full w-full max-w-xl flex-col border-l border-line bg-surface-card shadow-drawer"
      >
        <header class="flex items-center justify-between border-b border-line px-6 py-5">
          <div>
            <p :id="orderDrawerTitleId" class="gallery-section-title text-content-muted">
              {{ t('member.orderDetailTitle') }}
            </p>
            <p class="numeric mt-1 text-base font-medium text-content-primary">
              {{ orderDetailStore.selectedOrder.orderNumber }}
            </p>
          </div>
          <button
            type="button"
            class="p-1 text-content-muted hover:text-content-primary focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
            :aria-label="t('common.close')"
            @click="orderDetailAction.closeOrderDetail"
          >
            <X class="h-4 w-4" />
          </button>
        </header>

        <div class="flex-1 space-y-6 overflow-y-auto px-6 py-6">
          <!-- Fulfillment Timeline or Return Status Banner -->
          <div class="border border-line bg-surface-base p-5">
            <div class="flex items-center justify-between">
              <span class="numeric text-xs text-content-muted">
                {{ formatDateTime(orderDetailStore.selectedOrder.createdAt) }}
              </span>
              <UiBadge :tone="orderDetailStore.selectedOrderStatusTone">
                {{ t(`orderStatus.${orderDetailStore.selectedOrder.status}`) }}
              </UiBadge>
            </div>

            <div v-if="orderDetailStore.selectedOrderStageIndex >= 0" class="mt-6 grid grid-cols-4 gap-2">
              <div
                v-for="(step, stepIdx) in orderDetailStore.selectedOrderTimelineSteps"
                :key="step.key"
                class="flex flex-col items-center text-center"
              >
                <div
                  class="flex h-7 w-7 items-center justify-center rounded-full border text-xs transition-colors"
                  :class="
                    stepIdx <= orderDetailStore.selectedOrderStageIndex
                      ? 'border-brand bg-brand text-surface-card'
                      : 'border-line-bright bg-surface-card text-content-muted'
                  "
                >
                  <Check v-if="stepIdx < orderDetailStore.selectedOrderStageIndex" class="h-3.5 w-3.5" />
                  <Truck
                    v-else-if="stepIdx === 2 && stepIdx === orderDetailStore.selectedOrderStageIndex"
                    class="h-3.5 w-3.5"
                  />
                  <Package
                    v-else-if="stepIdx === 1 && stepIdx === orderDetailStore.selectedOrderStageIndex"
                    class="h-3.5 w-3.5"
                  />
                  <span v-else class="numeric text-[10px]">{{ stepIdx + 1 }}</span>
                </div>
                <span
                  class="mt-2 text-[11px]"
                  :class="
                    stepIdx <= orderDetailStore.selectedOrderStageIndex
                      ? 'font-medium text-content-primary'
                      : 'text-content-muted'
                  "
                >
                  {{ step.label }}
                </span>
              </div>
            </div>

            <div
              v-if="orderDetailStore.selectedOrder.returnReason"
              class="mt-4 border-t border-line pt-3 text-xs text-content-secondary"
            >
              <p class="font-medium text-content-primary">
                {{ t('member.returnReasonLabel') }}：{{ orderDetailStore.selectedOrder.returnReason }}
              </p>
              <p v-if="orderDetailStore.selectedOrder.returnNote" class="mt-1">
                {{ orderDetailStore.selectedOrder.returnNote }}
              </p>
            </div>
          </div>

          <!-- Inline Return Request Form -->
          <form
            v-if="orderDetailStore.returnForm.isOpen && orderDetailStore.canReturnSelectedOrder"
            class="space-y-4 border border-brand bg-surface-base p-5"
            @submit.prevent="orderDetailAction.submitSelectedOrderReturn"
          >
            <div class="flex items-center justify-between">
              <h3 class="gallery-section-title">{{ t('member.returnTitle') }}</h3>
              <button
                type="button"
                class="text-xs text-content-muted hover:text-content-primary"
                @click="orderDetailAction.closeReturnForm"
              >
                {{ t('admin.cancel') }}
              </button>
            </div>
            <div class="space-y-1.5">
              <label class="block text-xs font-medium text-content-secondary">
                {{ t('member.returnReasonLabel') }}
              </label>
              <select
                v-model="orderDetailStore.returnForm.reason"
                class="w-full border border-line-bright bg-surface-card px-3 py-2 text-sm focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
              >
                <option v-for="option in orderDetailStore.returnReasonOptions" :key="option" :value="option">
                  {{ option }}
                </option>
              </select>
            </div>
            <UiInput v-model="orderDetailStore.returnForm.note" :label="t('member.returnNoteLabel')" />
            <UiButton type="submit" size="sm" is-block>{{ t('member.returnSubmit') }}</UiButton>
          </form>

          <!-- Purchased Items -->
          <div class="space-y-3">
            <h3 class="gallery-section-title">{{ t('member.orderItemsTitle') }}</h3>
            <div class="divide-y divide-line border border-line bg-surface-card">
              <div
                v-for="item in orderDetailStore.selectedOrder.items"
                :key="item.variantId"
                class="flex items-center gap-4 p-4"
              >
                <img
                  :src="item.imageUrl"
                  :alt="tField(item.productNameZh, item.productNameEn)"
                  loading="lazy"
                  decoding="async"
                  class="h-16 w-14 bg-surface-elevated object-cover"
                />
                <div class="min-w-0 flex-1">
                  <p class="truncate text-sm text-content-primary">
                    {{ tField(item.productNameZh, item.productNameEn) }}
                  </p>
                  <p class="mt-0.5 text-xs text-content-muted">
                    {{ item.variantLabelZh }} × {{ item.quantity }}
                  </p>
                </div>
                <span class="numeric text-xs font-medium text-content-primary">
                  {{ formatCurrency(item.lineTotal) }}
                </span>
              </div>
            </div>
          </div>

          <!-- Payment, Invoice & Delivery Info -->
          <div class="space-y-3">
            <h3 class="gallery-section-title">{{ t('member.orderPaymentTitle') }}</h3>
            <div class="divide-y divide-line border border-line bg-surface-base text-xs">
              <div class="flex justify-between gap-4 px-4 py-3">
                <span class="text-content-muted">{{ t('cart.recipientName') }}</span>
                <span class="text-content-primary">
                  {{ orderDetailStore.selectedOrder.recipientName }} · {{ orderDetailStore.selectedOrder.recipientPhone }}
                </span>
              </div>
              <div class="flex justify-between gap-4 px-4 py-3">
                <span class="text-content-muted">{{ t('cart.addressLine') }}</span>
                <span class="text-right text-content-primary">
                  {{ orderDetailStore.selectedOrder.shippingAddressText }}
                </span>
              </div>
              <div class="flex justify-between gap-4 px-4 py-3">
                <span class="text-content-muted">{{ t('cart.paymentMethod') }}</span>
                <span class="text-content-primary">{{ orderDetailStore.selectedOrder.paymentMethod }}</span>
              </div>
              <div class="flex justify-between gap-4 px-4 py-3">
                <span class="text-content-muted">{{ t('cart.invoiceTitle') }}</span>
                <span class="numeric text-right text-content-primary">
                  {{ orderDetailStore.selectedOrderInvoiceText }}
                </span>
              </div>
              <div v-if="orderDetailStore.selectedOrder.note" class="flex justify-between gap-4 px-4 py-3">
                <span class="text-content-muted">{{ t('cart.orderNote') }}</span>
                <span class="text-right text-content-secondary">{{ orderDetailStore.selectedOrder.note }}</span>
              </div>
            </div>
          </div>

          <!-- Price Breakdown -->
          <div class="space-y-2 border-t border-line pt-4 text-sm">
            <div class="flex justify-between">
              <span class="text-content-secondary">{{ t('cart.subtotal') }}</span>
              <span class="numeric">{{ formatCurrency(orderDetailStore.selectedOrder.subtotal) }}</span>
            </div>
            <div v-if="orderDetailStore.selectedOrder.discountAmount > 0" class="flex justify-between text-accent">
              <span>{{ t('cart.discount') }} ({{ orderDetailStore.selectedOrder.appliedCouponCode }})</span>
              <span class="numeric">-{{ formatCurrency(orderDetailStore.selectedOrder.discountAmount) }}</span>
            </div>
            <div class="flex justify-between">
              <span class="text-content-secondary">{{ t('cart.shipping') }}</span>
              <span class="numeric">
                {{
                  orderDetailStore.selectedOrder.shippingFee === 0
                    ? t('cart.free')
                    : formatCurrency(orderDetailStore.selectedOrder.shippingFee)
                }}
              </span>
            </div>
            <div class="flex justify-between border-t border-line pt-3 text-base font-medium">
              <span>{{ t('cart.total') }}</span>
              <span class="numeric">{{ formatCurrency(orderDetailStore.selectedOrder.grandTotal) }}</span>
            </div>
          </div>
        </div>

        <footer
          v-if="orderDetailStore.hasSelectedOrderAction"
          class="flex justify-end gap-3 border-t border-line bg-surface-base px-6 py-4"
        >
          <UiButton variant="secondary" @click="orderDetailAction.closeOrderDetail">
            {{ t('common.close') }}
          </UiButton>
          <UiButton
            v-if="orderDetailStore.canReturnSelectedOrder && !orderDetailStore.returnForm.isOpen"
            variant="secondary"
            @click="orderDetailAction.openReturnForm"
          >
            <RotateCcw class="h-3.5 w-3.5" />
            <span>{{ t('member.returnAction') }}</span>
          </UiButton>
          <UiButton
            v-if="orderDetailStore.canCancelSelectedOrder"
            variant="danger"
            @click="orderListAction.cancelOrder(orderDetailStore.selectedOrder.orderNumber)"
          >
            {{ t('member.cancelOrder') }}
          </UiButton>
        </footer>
      </aside>
    </div>
  </Teleport>
</template>
