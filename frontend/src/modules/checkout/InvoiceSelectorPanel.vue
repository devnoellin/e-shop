<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import UiInput from '@/components/input/UiInput.vue'
import type { InvoiceFormState } from '@/core/types/commerceTypes'
import {
  buildDonationPresets,
  buildInvoiceTypeOptions,
  patchInvoiceField,
  sanitizeCarrierInput,
  sanitizeDonationCodeInput,
  sanitizeTaxIdInput,
} from './invoiceHelpers'

interface InvoiceSelectorPanelProps {
  modelValue: InvoiceFormState
}

defineProps<InvoiceSelectorPanelProps>()
const emit = defineEmits<{
  'update:modelValue': [value: InvoiceFormState]
}>()

const { t } = useI18n()
</script>

<template>
  <div class="space-y-4 border-t border-line pt-6">
    <h2 class="gallery-section-title">{{ t('cart.invoiceTitle') }}</h2>

    <div class="grid grid-cols-1 gap-3 sm:grid-cols-3">
      <button
        v-for="option in buildInvoiceTypeOptions(t)"
        :key="option.value"
        type="button"
        class="border px-3.5 py-3 text-left text-xs transition-colors"
        :class="
          modelValue.invoiceType === option.value
            ? 'border-brand bg-brand-soft font-medium text-content-primary'
            : 'border-line text-content-secondary hover:border-line-bright'
        "
        @click="emit('update:modelValue', patchInvoiceField(modelValue, 'invoiceType', option.value))"
      >
        {{ option.label }}
      </button>
    </div>

    <!-- Cloud Carrier -->
    <div v-if="modelValue.invoiceType === 'CloudCarrier'" class="border border-line bg-surface-base p-5">
      <UiInput
        :model-value="modelValue.invoiceCarrier"
        :label="t('cart.invoiceCarrierLabel')"
        :placeholder="t('cart.invoiceCarrierPlaceholder')"
        @update:model-value="
          (value) =>
            emit('update:modelValue', patchInvoiceField(modelValue, 'invoiceCarrier', sanitizeCarrierInput(value)))
        "
      />
    </div>

    <!-- Company Triplicate -->
    <div
      v-else-if="modelValue.invoiceType === 'CompanyTriplicate'"
      class="grid grid-cols-1 gap-4 border border-line bg-surface-base p-5 sm:grid-cols-2"
    >
      <UiInput
        :model-value="modelValue.companyTaxId"
        :label="t('cart.invoiceTaxIdLabel')"
        :placeholder="t('cart.invoiceTaxIdPlaceholder')"
        is-required
        @update:model-value="
          (value) =>
            emit('update:modelValue', patchInvoiceField(modelValue, 'companyTaxId', sanitizeTaxIdInput(value)))
        "
      />
      <UiInput
        :model-value="modelValue.companyTitle"
        :label="t('cart.invoiceCompanyTitleLabel')"
        :placeholder="t('cart.invoiceCompanyTitlePlaceholder')"
        is-required
        @update:model-value="
          (value) => emit('update:modelValue', patchInvoiceField(modelValue, 'companyTitle', value))
        "
      />
    </div>

    <!-- Donation -->
    <div v-else class="space-y-3 border border-line bg-surface-base p-5">
      <UiInput
        :model-value="modelValue.donationCode"
        :label="t('cart.invoiceDonationLabel')"
        :placeholder="t('cart.invoiceDonationPlaceholder')"
        is-required
        @update:model-value="
          (value) =>
            emit(
              'update:modelValue',
              patchInvoiceField(modelValue, 'donationCode', sanitizeDonationCodeInput(value)),
            )
        "
      />
      <div class="flex flex-wrap gap-2">
        <button
          v-for="preset in buildDonationPresets(t)"
          :key="preset.code"
          type="button"
          class="numeric border px-3 py-1 text-[11px] transition-colors"
          :class="
            modelValue.donationCode === preset.code
              ? 'border-brand bg-brand text-surface-card'
              : 'border-line-bright bg-surface-card text-content-secondary hover:border-brand'
          "
          @click="emit('update:modelValue', patchInvoiceField(modelValue, 'donationCode', preset.code))"
        >
          {{ preset.label }}
        </button>
      </div>
    </div>
  </div>
</template>
