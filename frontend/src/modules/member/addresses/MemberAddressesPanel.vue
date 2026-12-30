<script setup lang="ts">
import { Trash2 } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import UiEmptyState from '@/components/state/UiEmptyState.vue'
import { useMemberAddressesAction } from './useMemberAddressesAction'
import { useMemberAddressesStore } from './useMemberAddressesStore'

const { t } = useI18n()
const memberAddressesStore = useMemberAddressesStore()
const memberAddressesAction = useMemberAddressesAction()
</script>

<template>
  <div class="mt-8 grid grid-cols-1 gap-8 lg:grid-cols-12">
    <div class="space-y-4 lg:col-span-7">
      <UiEmptyState v-if="memberAddressesStore.addresses.length === 0" :title="t('member.noAddresses')" />
      <div
        v-for="addr in memberAddressesStore.addresses"
        :key="addr.id"
        class="flex items-start justify-between border border-line bg-surface-card p-5"
      >
        <div>
          <div class="flex items-center gap-2">
            <span class="text-sm font-medium text-content-primary">{{ addr.recipientName }}</span>
            <span class="numeric text-xs text-content-secondary">{{ addr.phone }}</span>
            <UiBadge v-if="addr.isDefault" tone="accent">{{ t('member.defaultBadge') }}</UiBadge>
          </div>
          <p class="mt-1.5 text-xs text-content-secondary">
            {{ addr.postalCode }} {{ addr.city }}{{ addr.addressLine }}
          </p>
        </div>
        <button
          type="button"
          class="text-content-muted hover:text-status-danger"
          @click="memberAddressesAction.deleteAddress(addr.id)"
        >
          <Trash2 class="h-4 w-4" />
        </button>
      </div>
    </div>

    <form
      class="space-y-4 border border-line bg-surface-card p-6 lg:col-span-5"
      @submit.prevent="memberAddressesAction.submitAddressForm"
    >
      <h2 class="gallery-section-title">{{ t('member.addAddress') }}</h2>
      <UiInput v-model="memberAddressesStore.addressForm.recipientName" :label="t('cart.recipientName')" is-required />
      <UiInput v-model="memberAddressesStore.addressForm.phone" :label="t('cart.recipientPhone')" is-required />
      <div class="grid grid-cols-2 gap-3">
        <UiInput v-model="memberAddressesStore.addressForm.postalCode" :label="t('cart.postalCode')" is-required />
        <UiInput v-model="memberAddressesStore.addressForm.city" :label="t('cart.city')" is-required />
      </div>
      <UiInput v-model="memberAddressesStore.addressForm.addressLine" :label="t('cart.addressLine')" is-required />
      <UiButton type="submit" is-block>{{ t('member.addAddress') }}</UiButton>
    </form>
  </div>
</template>
