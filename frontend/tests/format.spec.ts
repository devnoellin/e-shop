import { describe, expect, it } from 'vitest'
import { createPinia, setActivePinia } from 'pinia'
import { formatCurrency, formatDateOnly } from '@/core/utils/format'
import {
  createInitialInvoiceState,
  validateInvoiceState,
} from '@/modules/checkout/checkout.types'
import {
  createInitialPaymentState,
  detectCardBrand,
  formatCardDigits,
  formatExpiryInput,
} from '@/modules/payment/payment.types'
import { evaluateMemberCoupons } from '@/modules/promotion/couponRecommender'
import { useCartStore } from '@/modules/cart/useCartStore'

describe('format utilities', () => {
  it('formats Taiwan dollar prices cleanly with commas', () => {
    expect(formatCurrency(1850)).toBe('NT$ 1,850')
    expect(formatCurrency(0)).toBe('NT$ 0')
  })

  it('formats ISO timestamps into dotted date strings', () => {
    expect(formatDateOnly('2026-12-16T08:00:00Z')).toMatch(/^2026\.12\.1[67]$/)
  })
})

describe('payment formatting helpers', () => {
  it('formats card numbers, expiry dates, and detects card brand accurately', () => {
    expect(formatCardDigits('4532881029407721')).toBe('4532 8810 2940 7721')
    expect(detectCardBrand('4532 8810')).toBe('VISA')
    expect(detectCardBrand('5234 1111')).toBe('MASTERCARD')
    expect(detectCardBrand('3528 0000')).toBe('JCB')
    expect(formatExpiryInput('0829')).toBe('08/29')

    const initial = createInitialPaymentState()

    expect(initial.virtualAccountNumber).toMatch(/^9527-2026-8814-\d{4}$/)
    expect(initial.codDeliverySlot).toBe('any')
    expect(initial.codPayMode).toBe('cash')
  })

  it('validates Taiwan cloud carrier, 8-digit Tax ID, and donation code formats', () => {
    const cloud = createInitialInvoiceState()

    expect(validateInvoiceState(cloud)).toBeNull()
    expect(validateInvoiceState({ ...cloud, invoiceCarrier: '/AB12.+9' })).toBeNull()
    expect(validateInvoiceState({ ...cloud, invoiceCarrier: 'BAD123' })).toBe('carrier')

    expect(
      validateInvoiceState({
        ...cloud,
        invoiceType: 'CompanyTriplicate',
        companyTaxId: '24567890',
        companyTitle: '日和設計有限公司',
      }),
    ).toBeNull()
    expect(
      validateInvoiceState({
        ...cloud,
        invoiceType: 'CompanyTriplicate',
        companyTaxId: '1234',
        companyTitle: '短統編',
      }),
    ).toBe('company')

    expect(
      validateInvoiceState({ ...cloud, invoiceType: 'Donation', donationCode: '919' }),
    ).toBeNull()
    expect(
      validateInvoiceState({ ...cloud, invoiceType: 'Donation', donationCode: '12' }),
    ).toBe('donation')
  })
})

describe('smart coupon recommender', () => {
  it('picks the highest-savings eligible voucher and computes gap for next unlockable', () => {
    const result = evaluateMemberCoupons(
      [
        {
          memberCouponId: 'mc-1',
          code: 'WELCOME200',
          titleZh: '折 200',
          titleEn: '200 Off',
          descriptionZh: '',
          descriptionEn: '',
          discountType: 'FixedAmount',
          discountValue: 200,
          minOrderAmount: 1200,
          maxDiscountAmount: null,
          endsAt: '2027-01-01T00:00:00Z',
          isUsed: false,
          isExpired: false,
          orderNumber: null,
        },
        {
          memberCouponId: 'mc-2',
          code: 'LINEN12',
          titleZh: '88 折',
          titleEn: '12% Off',
          descriptionZh: '',
          descriptionEn: '',
          discountType: 'Percentage',
          discountValue: 12,
          minOrderAmount: 1000,
          maxDiscountAmount: 450,
          endsAt: '2027-01-01T00:00:00Z',
          isUsed: false,
          isExpired: false,
          orderNumber: null,
        },
        {
          memberCouponId: 'mc-3',
          code: 'QUIET350',
          titleZh: '折 350',
          titleEn: '350 Off',
          descriptionZh: '',
          descriptionEn: '',
          discountType: 'FixedAmount',
          discountValue: 350,
          minOrderAmount: 2500,
          maxDiscountAmount: null,
          endsAt: '2027-01-01T00:00:00Z',
          isUsed: false,
          isExpired: false,
          orderNumber: null,
        },
      ],
      1400,
      80,
    )

    expect(result.bestEligible?.coupon.code).toBe('WELCOME200')
    expect(result.bestEligible?.estimatedSavings).toBe(200)
    expect(result.nextUnlockable?.coupon.code).toBe('QUIET350')
    expect(result.nextUnlockable?.amountNeeded).toBe(1100)
  })
})

describe('cart store calculations', () => {
  it('computes subtotal, free shipping threshold, and coupon discount accurately', () => {
    setActivePinia(createPinia())
    const cartStore = useCartStore()

    cartStore.items = [
      {
        productId: 'p-1',
        variantId: 'v-1',
        slug: 'cup',
        productNameZh: '粗陶杯',
        productNameEn: 'Cup',
        variantLabelZh: '燕麥白',
        variantLabelEn: 'Oat',
        imageUrl: '/img.jpg',
        unitPrice: 600,
        quantity: 2,
        availableStock: 10,
        lineTotal: 1200,
      },
    ]

    expect(cartStore.subtotal).toBe(1200)
    expect(cartStore.estimatedShippingFee).toBe(80)
    expect(cartStore.remainingForFreeShipping).toBe(300)

    cartStore.appliedCoupon = {
      couponCode: 'WELCOME200',
      titleZh: '折抵 200',
      titleEn: '200 Off',
      subtotal: 1200,
      discountAmount: 200,
      shippingFee: 80,
      grandTotal: 1080,
    }

    expect(cartStore.discountAmount).toBe(200)
    expect(cartStore.grandTotal).toBe(1080)
  })
})
