import type { AdminCreateProductPayload } from '@/api'
import { i18n } from '@/core/i18n'
import type { ProductCreateFormState, ProductEditDraftState } from './adminProducts.types'

const DEFAULT_PRODUCT_PRICE = '680'
const DEFAULT_PRODUCT_STOCK = '20'
const DEFAULT_FALLBACK_PRICE = 500
const DEFAULT_FALLBACK_STOCK = 10
const DEFAULT_PRODUCT_IMAGE = '/images/products/ceramic-cup.jpg'

export function createInitialProductCreateForm(): ProductCreateFormState {
  return {
    nameZh: '',
    nameEn: '',
    slug: '',
    categorySlug: 'kitchen',
    basePrice: DEFAULT_PRODUCT_PRICE,
    sku: '',
    initialStock: DEFAULT_PRODUCT_STOCK,
  }
}

export function createInitialProductEditDraft(): ProductEditDraftState {
  return {
    nameZh: '',
    nameEn: '',
    basePrice: '',
    isPublished: true,
    isFeatured: true,
    variantStockDraft: {},
  }
}

export function buildCreateProductPayload(form: ProductCreateFormState): AdminCreateProductPayload {
  return {
    slug: form.slug || `item-${Date.now()}`,
    nameZh: form.nameZh,
    nameEn: form.nameEn || form.nameZh,
    subtitleZh: i18n.global.t('admin.defaultProductSubtitleZh'),
    subtitleEn: i18n.global.t('admin.defaultProductSubtitleEn'),
    categorySlug: form.categorySlug,
    basePrice: Number(form.basePrice) || DEFAULT_FALLBACK_PRICE,
    imageUrl: DEFAULT_PRODUCT_IMAGE,
    variantLabelZh: i18n.global.t('admin.defaultVariantLabelZh'),
    variantLabelEn: i18n.global.t('admin.defaultVariantLabelEn'),
    sku: form.sku || `SKU-${Date.now()}`,
    initialStock: Number(form.initialStock) || DEFAULT_FALLBACK_STOCK,
  }
}
