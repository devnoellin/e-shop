<script setup lang="ts">
import { onMounted } from 'vue'
import { useI18n } from 'vue-i18n'
import InvoiceSelectorPanel from './InvoiceSelectorPanel.vue'
import UiInput from '@/components/input/UiInput.vue'
import { useCartStore } from '@/modules/cart/useCartStore'
import { useMemberAddressesStore } from '@/modules/member/addresses/useMemberAddressesStore'
import PaymentConfirmModal from '@/modules/payment/confirm/PaymentConfirmModal.vue'
import PaymentMethodPanel from '@/modules/payment/method/PaymentMethodPanel.vue'
import { usePaymentAction } from '@/modules/payment/method/usePaymentAction'
import { usePaymentStore } from '@/modules/payment/method/usePaymentStore'
import CheckoutOrderSummary from './CheckoutOrderSummary.vue'
import { useCheckoutAction } from './useCheckoutAction'
import { useCheckoutStore } from './useCheckoutStore'

const { t } = useI18n()
const checkoutStore = useCheckoutStore()
const checkoutAction = useCheckoutAction()
const paymentStore = usePaymentStore()
const paymentAction = usePaymentAction()
const cartStore = useCartStore()
const memberAddressesStore = useMemberAddressesStore()

onMounted(() => {
  void checkoutAction.initializeCheckoutPage()
})
</script>

<template>
  <div class="mx-auto max-w-[1440px]">
    <section class="border-b border-line bg-surface-card px-6 py-10 lg:px-10">
      <p class="gallery-section-title text-content-muted">ORDER CHECKOUT</p>
      <h1 class="mt-2 font-serif text-4xl font-normal text-content-primary">
        {{ t('cart.checkoutTitle') }}
      </h1>
    </section>

    <form class="grid grid-cols-1 pb-16 lg:grid-cols-12 lg:pb-24" @submit.prevent="checkoutAction.requestOpenPaymentConfirm">
      <div class="space-y-8 border-b border-line bg-surface-card p-6 lg:col-span-7 lg:border-b-0 lg:border-r lg:p-10">
        <!-- 常用收件地址捷徑 -->
        <div v-if="memberAddressesStore.addresses.length > 0">
          <p class="gallery-section-title text-content-secondary">{{ t('cart.savedAddresses') }}</p>
          <div class="mt-3 grid grid-cols-1 gap-3 sm:grid-cols-2">
            <button
              v-for="addr in memberAddressesStore.addresses"
              :key="addr.id"
              type="button"
              class="border border-line bg-surface-base p-4 text-left text-xs transition-colors hover:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
              @click="checkoutAction.selectShippingAddress(addr)"
            >
              <p class="font-medium text-content-primary">{{ addr.recipientName }} · {{ addr.phone }}</p>
              <p class="mt-1 text-content-secondary">
                {{ addr.postalCode }} {{ addr.city }}{{ addr.addressLine }}
              </p>
            </button>
          </div>
        </div>

        <!-- 收件人與地址欄位 -->
        <div class="space-y-4">
          <h2 class="gallery-section-title">{{ t('cart.shippingInfo') }}</h2>
          <div class="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <UiInput
              :model-value="checkoutStore.shippingForm.recipientName"
              :label="t('cart.recipientName')"
              is-required
              @update:model-value="(value) => checkoutAction.updateShippingField('recipientName', value)"
            />
            <UiInput
              :model-value="checkoutStore.shippingForm.recipientPhone"
              :label="t('cart.recipientPhone')"
              is-required
              @update:model-value="(value) => checkoutAction.updateShippingField('recipientPhone', value)"
            />
          </div>
          <div class="grid grid-cols-1 gap-4 sm:grid-cols-3">
            <UiInput
              :model-value="checkoutStore.shippingForm.postalCode"
              :label="t('cart.postalCode')"
              is-required
              @update:model-value="(value) => checkoutAction.updateShippingField('postalCode', value)"
            />
            <div class="sm:col-span-2">
              <UiInput
                :model-value="checkoutStore.shippingForm.city"
                :label="t('cart.city')"
                is-required
                @update:model-value="(value) => checkoutAction.updateShippingField('city', value)"
              />
            </div>
          </div>
          <UiInput
            :model-value="checkoutStore.shippingForm.addressLine"
            :label="t('cart.addressLine')"
            is-required
            @update:model-value="(value) => checkoutAction.updateShippingField('addressLine', value)"
          />
          <UiInput
            :model-value="checkoutStore.shippingForm.note"
            :label="t('cart.orderNote')"
            :placeholder="t('cart.orderNotePlaceholder')"
            @update:model-value="(value) => checkoutAction.updateShippingField('note', value)"
          />
        </div>

        <!-- 付款方式選擇與專屬互動面板 -->
        <div class="space-y-4 border-t border-line pt-6">
          <h2 class="gallery-section-title">{{ t('cart.paymentMethod') }}</h2>
          <div class="grid grid-cols-1 gap-3 sm:grid-cols-3">
            <label
              v-for="option in [
                { value: 'CreditCard' as const, label: t('cart.paymentCard') },
                { value: 'BankTransfer' as const, label: t('cart.paymentTransfer') },
                { value: 'CashOnDelivery' as const, label: t('cart.paymentCod') },
              ]"
              :key="option.value"
              class="flex cursor-pointer items-center gap-2.5 border p-3.5 text-xs transition-colors"
              :class="
                paymentStore.paymentMethod === option.value
                  ? 'border-brand bg-brand-soft font-medium text-content-primary'
                  : 'border-line text-content-secondary hover:border-line-bright'
              "
            >
              <input
                type="radio"
                name="checkout-payment-method"
                :value="option.value"
                :checked="paymentStore.paymentMethod === option.value"
                class="accent-brand"
                @change="paymentAction.selectPaymentMethod(option.value)"
              />
              <span>{{ option.label }}</span>
            </label>
          </div>

          <PaymentMethodPanel :grand-total="cartStore.grandTotal" />
        </div>

        <!-- 台灣電子發票選擇器 -->
        <InvoiceSelectorPanel
          :model-value="checkoutStore.invoiceState"
          @update:model-value="checkoutAction.updateInvoiceState"
        />
      </div>

      <!-- 訂單摘要側欄 -->
      <CheckoutOrderSummary />
    </form>

    <PaymentConfirmModal
      :grand-total="cartStore.grandTotal"
      :recipient-summary="checkoutStore.recipientSummary"
      :is-submitting="checkoutStore.isSubmittingOrder"
      @payment-confirmed="checkoutAction.submitConfirmedOrder"
    />
  </div>
</template>
