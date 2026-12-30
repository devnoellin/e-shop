import type { OrderDto } from '@/core/types/commerceTypes'

type TranslatorFn = (key: string, params?: Record<string, unknown>) => string

export function formatOrderInvoiceSummary(order: OrderDto, translate: TranslatorFn): string {
  if (order.invoiceType === 'CompanyTriplicate') {
    return translate('admin.invoiceTaxIdSummary', { taxId: order.companyTaxId ?? '' })
  }
  if (order.invoiceType === 'Donation') {
    return translate('admin.invoiceDonationSummary', { code: order.donationCode ?? '' })
  }
  if (order.invoiceCarrier) {
    return order.invoiceCarrier
  }

  return translate('cart.invoiceCloud')
}
