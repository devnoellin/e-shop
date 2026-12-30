import type { InvoiceFormState, InvoiceType } from '@/core/types/commerceTypes'

export const CARRIER_MAX_LENGTH = 8
export const TAX_ID_MAX_LENGTH = 8
export const DONATION_CODE_MAX_LENGTH = 7

export type TranslateFn = (key: string) => string

export interface DonationPresetOption {
  code: string
  label: string
}

export interface InvoiceTypeOption {
  value: InvoiceType
  label: string
}

export function buildInvoiceTypeOptions(t: TranslateFn): InvoiceTypeOption[] {
  return [
    { value: 'CloudCarrier', label: t('cart.invoiceCloud') },
    { value: 'CompanyTriplicate', label: t('cart.invoiceCompany') },
    { value: 'Donation', label: t('cart.invoiceDonation') },
  ]
}

export function buildDonationPresets(t: TranslateFn): DonationPresetOption[] {
  return [
    { code: '919', label: t('cart.invoiceDonationPresetGenesis') },
    { code: '168001', label: t('cart.invoiceDonationPresetEden') },
    { code: '5299', label: t('cart.invoiceDonationPresetHotac') },
  ]
}

export function sanitizeCarrierInput(rawValue: string): string {
  return rawValue.toUpperCase().slice(0, CARRIER_MAX_LENGTH)
}

export function sanitizeTaxIdInput(rawValue: string): string {
  return rawValue.replace(/\D/g, '').slice(0, TAX_ID_MAX_LENGTH)
}

export function sanitizeDonationCodeInput(rawValue: string): string {
  return rawValue.replace(/\D/g, '').slice(0, DONATION_CODE_MAX_LENGTH)
}

export function patchInvoiceField<K extends keyof InvoiceFormState>(
  current: InvoiceFormState,
  key: K,
  value: InvoiceFormState[K],
): InvoiceFormState {
  return { ...current, [key]: value }
}
