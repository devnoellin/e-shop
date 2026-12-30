<script setup lang="ts">
import { Building2, Check, Copy, Lock, Truck } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import { formatCurrency, formatDateTime } from '@/core/utils/format'
import CreditCardPreview from './CreditCardPreview.vue'
import { usePaymentAction } from './usePaymentAction'
import { usePaymentStore } from './usePaymentStore'

interface PaymentMethodPanelProps {
  grandTotal: number
}

defineProps<PaymentMethodPanelProps>()

const { t } = useI18n()
const paymentStore = usePaymentStore()
const paymentAction = usePaymentAction()
</script>

<template>
  <!-- 1. 信用卡互動預覽與表單面板 -->
  <div
    v-if="paymentStore.paymentMethod === 'CreditCard'"
    class="space-y-7 border border-line bg-surface-base p-6 sm:p-8"
  >
    <div class="py-1">
      <CreditCardPreview
        :card-number="paymentStore.paymentState.cardNumber"
        :card-holder="paymentStore.paymentState.cardHolder"
        :card-expiry="paymentStore.paymentState.cardExpiry"
        :card-cvv="paymentStore.paymentState.cardCvv"
        :is-flipped="paymentStore.isCvvFocused"
      />
    </div>

    <!-- 預覽模式防誤填真實卡號提示 -->
    <div
      v-if="paymentAction.isPreviewMode"
      class="flex flex-wrap items-center justify-between gap-3 border border-line bg-surface-elevated/80 px-4 py-3 text-xs text-content-secondary"
    >
      <span>{{ t('cart.cardPreviewNotice') }}</span>
      <UiButton variant="secondary" size="sm" @click="paymentAction.fillPreviewSampleCard">
        {{ t('cart.fillSampleCard') }}
      </UiButton>
    </div>

    <!-- 信用卡輸入欄位 -->
    <div class="grid grid-cols-1 gap-4 sm:grid-cols-2">
      <div class="sm:col-span-2">
        <UiInput
          :model-value="paymentStore.paymentState.cardNumber"
          :label="t('cart.cardNumber')"
          placeholder="4242 4242 4242 4242"
          autocomplete="off"
          is-required
          @update:model-value="paymentAction.updateCardNumber"
        />
      </div>
      <div class="sm:col-span-2">
        <UiInput
          :model-value="paymentStore.paymentState.cardHolder"
          :label="t('cart.cardHolder')"
          :placeholder="t('cart.cardHolderPlaceholder')"
          autocomplete="off"
          is-required
          @update:model-value="paymentAction.updateCardHolder"
        />
      </div>
      <UiInput
        :model-value="paymentStore.paymentState.cardExpiry"
        :label="t('cart.cardExpiry')"
        placeholder="12/29"
        autocomplete="off"
        is-required
        @update:model-value="paymentAction.updateCardExpiry"
      />
      <div @focusin="paymentAction.setCvvFocused(true)" @focusout="paymentAction.setCvvFocused(false)">
        <UiInput
          :model-value="paymentStore.paymentState.cardCvv"
          type="password"
          :label="t('cart.cardCvv')"
          placeholder="•••"
          autocomplete="off"
          is-required
          @update:model-value="paymentAction.updateCardCvv"
        />
      </div>
    </div>

    <div class="flex items-center gap-2 border-t border-line pt-4 text-xs text-content-muted">
      <Lock class="h-3.5 w-3.5 shrink-0 text-status-success" />
      <span>{{ t('cart.cardSecurityNote') }}</span>
    </div>
  </div>

  <!-- 2. 銀行轉帳專屬虛擬帳號面板 -->
  <div
    v-else-if="paymentStore.paymentMethod === 'BankTransfer'"
    class="space-y-5 border border-line bg-surface-elevated/70 p-6 sm:p-8"
  >
    <div class="flex items-center justify-between border-b border-line pb-4">
      <div class="flex items-center gap-2.5">
        <Building2 class="h-4 w-4 text-content-primary" />
        <span class="gallery-section-title">{{ t('cart.paymentTransfer') }}</span>
      </div>
      <UiBadge tone="neutral">ATM / WebATM</UiBadge>
    </div>

    <div class="grid grid-cols-1 gap-4 sm:grid-cols-2">
      <div class="border border-line bg-surface-card p-4">
        <p class="text-[11px] text-content-muted">{{ t('cart.transferBankLabel') }}</p>
        <p class="mt-1 text-sm font-medium text-content-primary">{{ t('cart.transferBankName') }}</p>
      </div>

      <div class="border border-line bg-surface-card p-4">
        <p class="text-[11px] text-content-muted">{{ t('cart.transferAmountLabel') }}</p>
        <p class="numeric mt-1 text-base font-medium text-accent">
          {{ formatCurrency(grandTotal) }}
        </p>
      </div>

      <div class="flex items-center justify-between gap-3 border border-line bg-surface-card p-4 sm:col-span-2">
        <div>
          <p class="text-[11px] text-content-muted">{{ t('cart.transferAccountLabel') }}</p>
          <p class="numeric mt-1 text-base font-medium tracking-[0.08em] text-content-primary">
            {{ paymentStore.paymentState.virtualAccountNumber }}
          </p>
        </div>
        <UiButton type="button" size="sm" variant="secondary" @click="paymentAction.copyVirtualAccount">
          <Copy class="h-3.5 w-3.5" />
          <span>{{ t('cart.transferCopyAction') }}</span>
        </UiButton>
      </div>

      <div class="border border-line bg-surface-card p-4 sm:col-span-2">
        <div class="flex flex-wrap items-center justify-between gap-2 text-xs">
          <span class="text-content-muted">{{ t('cart.transferDeadlineLabel') }}</span>
          <span class="numeric font-medium text-content-primary">
            {{ formatDateTime(paymentStore.paymentState.transferDeadlineIso) }}
          </span>
        </div>
      </div>
    </div>

    <UiInput
      :model-value="paymentStore.bankAccountLastFive"
      :label="t('cart.transferLastFiveLabel')"
      :placeholder="t('cart.transferLastFivePlaceholder')"
      :error-text="paymentStore.bankError"
      @update:model-value="paymentAction.updateTransferLastFive"
    />

    <p class="text-xs leading-relaxed text-content-secondary">{{ t('cart.transferNotice') }}</p>
  </div>

  <!-- 3. 貨到付款設定面板 -->
  <div v-else class="space-y-5 border border-line bg-surface-elevated/70 p-6 sm:p-8">
    <div class="flex items-center justify-between border-b border-line pb-4">
      <div class="flex items-center gap-2.5">
        <Truck class="h-4 w-4 text-content-primary" />
        <span class="gallery-section-title">{{ t('cart.paymentCod') }}</span>
      </div>
      <UiBadge tone="success">NT$ 0 FEE</UiBadge>
    </div>

    <div class="space-y-2.5">
      <p class="text-xs font-medium text-content-secondary">{{ t('cart.codSlotLabel') }}</p>
      <div class="grid grid-cols-1 gap-2.5 sm:grid-cols-3">
        <button
          v-for="slot in [
            { value: 'any' as const, label: t('cart.codSlotAny') },
            { value: 'morning' as const, label: t('cart.codSlotMorning') },
            { value: 'afternoon' as const, label: t('cart.codSlotAfternoon') },
          ]"
          :key="slot.value"
          type="button"
          class="flex items-center justify-between border px-3.5 py-2.5 text-left text-xs transition-colors"
          :class="
            paymentStore.paymentState.codDeliverySlot === slot.value
              ? 'border-brand bg-surface-card font-medium text-content-primary'
              : 'border-line bg-surface-card/60 text-content-secondary hover:border-line-bright'
          "
          @click="paymentAction.selectCodDeliverySlot(slot.value)"
        >
          <span>{{ slot.label }}</span>
          <Check
            v-if="paymentStore.paymentState.codDeliverySlot === slot.value"
            class="h-3.5 w-3.5 text-brand"
          />
        </button>
      </div>
    </div>

    <div class="space-y-2.5">
      <p class="text-xs font-medium text-content-secondary">{{ t('cart.codPayTypeLabel') }}</p>
      <div class="grid grid-cols-1 gap-2.5 sm:grid-cols-2">
        <button
          v-for="mode in [
            { value: 'cash' as const, label: t('cart.codPayCash') },
            { value: 'terminal' as const, label: t('cart.codPayTerminal') },
          ]"
          :key="mode.value"
          type="button"
          class="flex items-center justify-between border px-3.5 py-2.5 text-left text-xs transition-colors"
          :class="
            paymentStore.paymentState.codPayMode === mode.value
              ? 'border-brand bg-surface-card font-medium text-content-primary'
              : 'border-line bg-surface-card/60 text-content-secondary hover:border-line-bright'
          "
          @click="paymentAction.selectCodPayMode(mode.value)"
        >
          <span>{{ mode.label }}</span>
          <Check
            v-if="paymentStore.paymentState.codPayMode === mode.value"
            class="h-3.5 w-3.5 text-brand"
          />
        </button>
      </div>
    </div>

    <div class="grid grid-cols-1 gap-3 border-t border-line pt-4 sm:grid-cols-3">
      <div class="border border-line bg-surface-card p-3.5">
        <p class="text-[11px] text-content-muted">{{ t('cart.codCarrierLabel') }}</p>
        <p class="mt-1 text-xs font-medium text-content-primary">{{ t('cart.codCarrierName') }}</p>
      </div>
      <div class="border border-line bg-surface-card p-3.5">
        <p class="text-[11px] text-content-muted">{{ t('cart.codEstimateLabel') }}</p>
        <p class="numeric mt-1 text-xs font-medium text-content-primary">
          {{ paymentStore.estimatedDeliveryDate }}
        </p>
      </div>
      <div class="border border-line bg-surface-card p-3.5">
        <p class="text-[11px] text-content-muted">{{ t('cart.codPayableLabel') }}</p>
        <p class="numeric mt-1 text-sm font-medium text-accent">{{ formatCurrency(grandTotal) }}</p>
      </div>
    </div>
  </div>
</template>
