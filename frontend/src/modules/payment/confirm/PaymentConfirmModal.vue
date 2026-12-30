<script setup lang="ts">
import { onMounted, onUnmounted } from 'vue'
import { Building2, Copy, ShieldCheck, Truck } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiModal from '@/components/dialog/UiModal.vue'
import UiInput from '@/components/input/UiInput.vue'
import { formatCurrency, formatDateTime } from '@/core/utils/format'
import { usePaymentAction } from '../method/usePaymentAction'
import { usePaymentStore } from '../method/usePaymentStore'
import { usePaymentConfirmAction } from './usePaymentConfirmAction'
import { usePaymentConfirmStore } from './usePaymentConfirmStore'

interface PaymentConfirmModalProps {
  grandTotal: number
  recipientSummary: string
  isSubmitting: boolean
}

defineProps<PaymentConfirmModalProps>()

const emit = defineEmits<{
  paymentConfirmed: [paymentMetaNote: string]
}>()

const { t } = useI18n()
const paymentStore = usePaymentStore()
const paymentAction = usePaymentAction()
const paymentConfirmStore = usePaymentConfirmStore()
const paymentConfirmAction = usePaymentConfirmAction()

onMounted(() => {
  paymentConfirmAction.bindConfirmEscape()
})

onUnmounted(() => {
  paymentConfirmAction.unbindConfirmEscape()
})
</script>

<template>
  <UiModal
    :is-open="paymentConfirmStore.isConfirmModalOpen"
    :title="paymentStore.paymentConfirmModalTitle"
    max-width-class="max-w-lg"
    @close="paymentConfirmAction.closePaymentConfirm"
  >
    <!-- 1. 信用卡 3D Secure 授權驗證 -->
    <div v-if="paymentStore.paymentMethod === 'CreditCard'" class="space-y-5">
      <div class="flex items-center justify-between border border-line bg-surface-elevated p-4">
        <div class="flex items-center gap-2.5">
          <ShieldCheck class="h-5 w-5 text-status-success" />
          <div>
            <p class="text-xs font-medium text-content-primary">
              {{ paymentStore.cardBrand }} •••• {{ paymentStore.maskedCardLastFour }}
            </p>
            <p class="text-[11px] text-content-muted">
              {{ paymentStore.paymentState.cardHolder }}
            </p>
          </div>
        </div>
        <span class="numeric text-base font-medium text-content-primary">
          {{ formatCurrency(grandTotal) }}
        </span>
      </div>

      <p class="text-xs leading-relaxed text-content-secondary">{{ t('cart.modalCardDesc') }}</p>

      <div class="space-y-2">
        <UiInput
          :model-value="paymentConfirmStore.otpCode"
          :label="t('cart.modalCardOtpLabel')"
          :error-text="paymentConfirmStore.otpError"
          placeholder="628491"
          is-required
          @update:model-value="paymentConfirmAction.updateOtpCode"
        />
        <p class="numeric text-[11px] text-content-muted">
          {{ t('cart.modalCardOtpHint', { code: paymentConfirmStore.expectedOtp }) }}
        </p>
      </div>

      <div
        v-if="paymentConfirmStore.isAuthorizingCard"
        class="flex items-center gap-3 border border-line bg-surface-base px-4 py-3 text-xs text-content-secondary"
      >
        <span class="h-3.5 w-3.5 animate-spin rounded-full border border-brand border-t-transparent" />
        <span>{{ t('cart.modalCardProcessing') }}</span>
      </div>
    </div>

    <!-- 2. 銀行轉帳確認視窗 -->
    <div v-else-if="paymentStore.paymentMethod === 'BankTransfer'" class="space-y-5">
      <p class="text-xs leading-relaxed text-content-secondary">{{ t('cart.modalTransferDesc') }}</p>

      <div class="divide-y divide-line border border-line bg-surface-base text-xs">
        <div class="flex items-center justify-between px-4 py-3">
          <span class="flex items-center gap-2 text-content-muted">
            <Building2 class="h-3.5 w-3.5" />
            {{ t('cart.transferBankLabel') }}
          </span>
          <span class="font-medium text-content-primary">{{ t('cart.transferBankName') }}</span>
        </div>
        <div class="flex items-center justify-between px-4 py-3">
          <span class="text-content-muted">{{ t('cart.transferAccountLabel') }}</span>
          <div class="flex items-center gap-2">
            <span class="numeric font-medium text-content-primary">
              {{ paymentStore.paymentState.virtualAccountNumber }}
            </span>
            <button
              type="button"
              class="text-content-secondary hover:text-content-primary"
              :aria-label="t('cart.transferCopyAction')"
              @click="paymentAction.copyVirtualAccount"
            >
              <Copy class="h-3.5 w-3.5" />
            </button>
          </div>
        </div>
        <div class="flex items-center justify-between px-4 py-3">
          <span class="text-content-muted">{{ t('cart.transferAmountLabel') }}</span>
          <span class="numeric text-sm font-medium text-accent">
            {{ formatCurrency(grandTotal) }}
          </span>
        </div>
        <div class="flex items-center justify-between px-4 py-3">
          <span class="text-content-muted">{{ t('cart.transferDeadlineLabel') }}</span>
          <span class="numeric text-content-primary">
            {{ formatDateTime(paymentStore.paymentState.transferDeadlineIso) }}
          </span>
        </div>
      </div>
    </div>

    <!-- 3. 貨到付款確認視窗 -->
    <div v-else class="space-y-5">
      <p class="text-xs leading-relaxed text-content-secondary">{{ t('cart.modalCodDesc') }}</p>

      <div class="divide-y divide-line border border-line bg-surface-base text-xs">
        <div class="flex items-center justify-between px-4 py-3">
          <span class="flex items-center gap-2 text-content-muted">
            <Truck class="h-3.5 w-3.5" />
            {{ t('cart.codCarrierLabel') }}
          </span>
          <UiBadge tone="success">{{ t('cart.codCarrierName') }}</UiBadge>
        </div>
        <div class="flex items-center justify-between gap-4 px-4 py-3">
          <span class="shrink-0 text-content-muted">{{ t('cart.shippingInfo') }}</span>
          <span class="text-right text-content-primary">{{ recipientSummary }}</span>
        </div>
        <div class="flex items-center justify-between px-4 py-3">
          <span class="text-content-muted">{{ t('cart.codSlotLabel') }}</span>
          <span class="font-medium text-content-primary">{{ paymentStore.codSlotText }}</span>
        </div>
        <div class="flex items-center justify-between px-4 py-3">
          <span class="text-content-muted">{{ t('cart.codPayTypeLabel') }}</span>
          <span class="font-medium text-content-primary">{{ paymentStore.codModeText }}</span>
        </div>
        <div class="flex items-center justify-between px-4 py-3">
          <span class="text-content-muted">{{ t('cart.codPayableLabel') }}</span>
          <span class="numeric text-sm font-medium text-accent">
            {{ formatCurrency(grandTotal) }}
          </span>
        </div>
      </div>
    </div>

    <template #footer>
      <UiButton
        variant="secondary"
        :is-disabled="isSubmitting || paymentConfirmStore.isAuthorizingCard"
        @click="paymentConfirmAction.closePaymentConfirm"
      >
        {{ t('admin.cancel') }}
      </UiButton>
      <UiButton
        v-if="paymentStore.paymentMethod === 'CreditCard'"
        :is-loading="paymentConfirmStore.isAuthorizingCard || isSubmitting"
        @click="paymentConfirmAction.authorizeAndConfirm((summary) => emit('paymentConfirmed', summary))"
      >
        {{ t('cart.modalCardConfirm') }}
      </UiButton>
      <UiButton
        v-else-if="paymentStore.paymentMethod === 'BankTransfer'"
        :is-loading="isSubmitting"
        @click="paymentConfirmAction.authorizeAndConfirm((summary) => emit('paymentConfirmed', summary))"
      >
        {{ t('cart.modalTransferConfirm') }}
      </UiButton>
      <UiButton
        v-else
        :is-loading="isSubmitting"
        @click="paymentConfirmAction.authorizeAndConfirm((summary) => emit('paymentConfirmed', summary))"
      >
        {{ t('cart.modalCodConfirm') }}
      </UiButton>
    </template>
  </UiModal>
</template>
