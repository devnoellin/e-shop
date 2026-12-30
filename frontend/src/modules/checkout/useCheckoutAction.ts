import { computed } from 'vue'
import { orderApi, type CreateOrderPayload } from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { router } from '@/core/router'
import { useToast } from '@/core/toast/toastService'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useCartStore } from '@/modules/cart/useCartStore'
import { useMemberAddressesAction } from '@/modules/member/addresses/useMemberAddressesAction'
import { useMemberAddressesStore } from '@/modules/member/addresses/useMemberAddressesStore'
import { useMemberCouponsAction } from '@/modules/member/coupons/useMemberCouponsAction'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'
import { usePaymentConfirmAction } from '@/modules/payment/confirm/usePaymentConfirmAction'
import { usePaymentAction } from '@/modules/payment/method/usePaymentAction'
import { usePaymentStore } from '@/modules/payment/method/usePaymentStore'
import {
  createInitialInvoiceState,
  createInitialShippingForm,
  validateInvoiceState,
  type CheckoutShippingFormState,
  type InvoiceFormState,
  type OrderDto,
  type ShippingAddressDto,
} from './checkout.types'
import { useCheckoutStore } from './useCheckoutStore'

const IDEMPOTENCY_RADIX = 36
const IDEMPOTENCY_SUFFIX_END = 10

type CheckoutStoreInstance = ReturnType<typeof useCheckoutStore>
type PaymentStoreInstance = ReturnType<typeof usePaymentStore>
type PaymentActionInstance = ReturnType<typeof usePaymentAction>
type PaymentConfirmActionInstance = ReturnType<typeof usePaymentConfirmAction>
type CartStoreInstance = ReturnType<typeof useCartStore>
type CartActionInstance = ReturnType<typeof useCartAction>
type ToastInstance = ReturnType<typeof useToast>

function applyShippingAddressToStore(
  checkoutStore: CheckoutStoreInstance,
  address: ShippingAddressDto,
): void {
  checkoutStore.shippingForm.recipientName = address.recipientName
  checkoutStore.shippingForm.recipientPhone = address.phone
  checkoutStore.shippingForm.city = address.city
  checkoutStore.shippingForm.postalCode = address.postalCode
  checkoutStore.shippingForm.addressLine = address.addressLine
}

function initCheckoutDefaultsOnStore(
  checkoutStore: CheckoutStoreInstance,
  defaultCity: string,
  defaultRecipient?: { displayName: string; phone: string },
): void {
  if (!checkoutStore.shippingForm.city) {
    checkoutStore.shippingForm.city = defaultCity
  }
  if (!defaultRecipient) {
    return
  }
  if (!checkoutStore.shippingForm.recipientName) {
    checkoutStore.shippingForm.recipientName = defaultRecipient.displayName
  }
  if (!checkoutStore.shippingForm.recipientPhone) {
    checkoutStore.shippingForm.recipientPhone = defaultRecipient.phone
  }
}

function notifyCheckoutError(toast: ToastInstance, error: unknown): void {
  if (error instanceof ApiClientError) {
    toast.error(error.message)

    return
  }
  toast.error(i18n.global.t('common.operationFailed'))
}

function buildCheckoutPayload(
  checkoutStore: CheckoutStoreInstance,
  paymentStore: PaymentStoreInstance,
  cartStore: CartStoreInstance,
  paymentMetaNote: string,
): CreateOrderPayload {
  const shipping = checkoutStore.shippingForm
  const invoice = checkoutStore.invoiceState
  const combinedNote = [shipping.note.trim(), paymentMetaNote].filter(Boolean).join(' | ')

  return {
    recipientName: shipping.recipientName,
    recipientPhone: shipping.recipientPhone,
    city: shipping.city,
    postalCode: shipping.postalCode,
    addressLine: shipping.addressLine,
    paymentMethod: paymentStore.paymentMethod,
    couponCode: cartStore.appliedCoupon?.couponCode,
    note: combinedNote,
    invoiceType: invoice.invoiceType,
    invoiceCarrier: invoice.invoiceCarrier || undefined,
    companyTaxId: invoice.companyTaxId || undefined,
    companyTitle: invoice.companyTitle || undefined,
    donationCode: invoice.donationCode || undefined,
  }
}

function validateCheckoutInvoice(invoiceState: InvoiceFormState, toast: ToastInstance): boolean {
  const invoiceErr = validateInvoiceState(invoiceState)

  if (invoiceErr === 'carrier') {
    toast.error(i18n.global.t('cart.invoiceInvalidCarrier'))

    return false
  }
  if (invoiceErr === 'company') {
    toast.error(i18n.global.t('cart.invoiceInvalidCompany'))

    return false
  }
  if (invoiceErr === 'donation') {
    toast.error(i18n.global.t('cart.invoiceInvalidDonation'))

    return false
  }

  return true
}

function createCheckoutFieldActions(checkoutStore: CheckoutStoreInstance) {
  function selectShippingAddress(address: ShippingAddressDto): void {
    applyShippingAddressToStore(checkoutStore, address)
  }

  function updateShippingField<K extends keyof CheckoutShippingFormState>(
    key: K,
    value: CheckoutShippingFormState[K],
  ): void {
    checkoutStore.shippingForm[key] = value
  }

  function updateInvoiceField<K extends keyof InvoiceFormState>(
    key: K,
    value: InvoiceFormState[K],
  ): void {
    checkoutStore.invoiceState[key] = value
  }

  function updateInvoiceState(nextInvoiceState: InvoiceFormState): void {
    Object.assign(checkoutStore.invoiceState, nextInvoiceState)
  }

  return {
    selectShippingAddress,
    updateShippingField,
    updateInvoiceField,
    updateInvoiceState,
  }
}

function createCheckoutOrderActions(
  checkoutStore: CheckoutStoreInstance,
  paymentStore: PaymentStoreInstance,
  paymentAction: PaymentActionInstance,
  paymentConfirmAction: PaymentConfirmActionInstance,
  cartStore: CartStoreInstance,
  cartAction: CartActionInstance,
  toast: ToastInstance,
) {
  async function checkout(payload: CreateOrderPayload): Promise<OrderDto | null> {
    checkoutStore.isSubmittingOrder = true

    try {
      const suffix = Math.random().toString(IDEMPOTENCY_RADIX).slice(2, IDEMPOTENCY_SUFFIX_END)
      const idempotencyKey = `ord-${Date.now()}-${suffix}`
      const order = await orderApi.placeOrder(payload, idempotencyKey)

      cartAction.clearCartAfterOrder()
      toast.success(i18n.global.t('cart.orderCreated', { orderNumber: order.orderNumber }))

      return order
    } catch (error) {
      notifyCheckoutError(toast, error)

      return null
    } finally {
      checkoutStore.isSubmittingOrder = false
    }
  }

  async function submitOrderWithPayment(paymentMetaNote: string): Promise<boolean> {
    const payload = buildCheckoutPayload(checkoutStore, paymentStore, cartStore, paymentMetaNote)
    const order = await checkout(payload)

    if (!order) {
      return false
    }
    paymentConfirmAction.closePaymentConfirm()
    paymentConfirmAction.resetConfirmState()
    Object.assign(checkoutStore.shippingForm, createInitialShippingForm())
    Object.assign(checkoutStore.invoiceState, createInitialInvoiceState())
    checkoutStore.isSubmittingOrder = false
    paymentAction.resetPayment()

    return true
  }

  async function submitConfirmedOrder(paymentMetaNote: string): Promise<void> {
    const isSuccess = await submitOrderWithPayment(paymentMetaNote)

    if (isSuccess) {
      await router.push('/member?tab=orders')
    }
  }

  return { checkout, submitOrderWithPayment, submitConfirmedOrder }
}

/** 結帳流程 Action 協調器（處理頁面初始化、收件／發票更新、付款驗證派發與最終送單） */
export function useCheckoutAction() {
  const checkoutStore = useCheckoutStore()
  const paymentStore = usePaymentStore()
  const paymentAction = usePaymentAction()
  const paymentConfirmAction = usePaymentConfirmAction()
  const cartStore = useCartStore()
  const cartAction = useCartAction()
  const memberSessionStore = useMemberSessionStore()
  const memberAddressesStore = useMemberAddressesStore()
  const memberAddressesAction = useMemberAddressesAction()
  const memberCouponsAction = useMemberCouponsAction()
  const toast = useToast()
  const isCheckoutBusy = computed(() => checkoutStore.isSubmittingOrder || cartStore.isLoading)

  async function initializeCheckoutPage(): Promise<void> {
    await Promise.all([
      cartAction.loadCart(),
      memberAddressesAction.loadAddresses(),
      memberCouponsAction.loadCoupons(),
    ])
    const defaultAddr =
      memberAddressesStore.addresses.find((item) => item.isDefault) ??
      memberAddressesStore.addresses[0]

    if (defaultAddr) {
      applyShippingAddressToStore(checkoutStore, defaultAddr)
    }
    initCheckoutDefaultsOnStore(
      checkoutStore,
      i18n.global.t('cart.defaultCity'),
      memberSessionStore.currentUser ?? undefined,
    )
    if (memberSessionStore.currentUser) {
      paymentAction.initDefaultCardHolder(memberSessionStore.currentUser.displayName)
    }
  }

  function requestOpenPaymentConfirm(): void {
    if (!validateCheckoutInvoice(checkoutStore.invoiceState, toast)) {
      return
    }
    paymentConfirmAction.openPaymentConfirm()
  }

  return {
    isCheckoutBusy,
    bestCouponSuggestion: cartAction.bestCouponSuggestion,
    initializeCheckoutPage,
    requestOpenPaymentConfirm,
    ...createCheckoutOrderActions(
      checkoutStore,
      paymentStore,
      paymentAction,
      paymentConfirmAction,
      cartStore,
      cartAction,
      toast,
    ),
    ...createCheckoutFieldActions(checkoutStore),
  }
}
