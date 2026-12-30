<script setup lang="ts">
import { onMounted } from 'vue'
import { Heart, Maximize2, Minus, Plus, X } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import ProductCard from '@/components/card/ProductCard.vue'
import UiSkeleton from '@/components/state/UiSkeleton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency } from '@/core/utils/format'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberWishlistAction } from '@/modules/member/wishlist/useMemberWishlistAction'
import { useMemberWishlistStore } from '@/modules/member/wishlist/useMemberWishlistStore'
import { useCatalogDetailAction } from './useCatalogDetailAction'
import { useCatalogDetailStore } from './useCatalogDetailStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const route = useRoute()
const catalogDetailStore = useCatalogDetailStore()
const catalogDetailAction = useCatalogDetailAction()
const cartAction = useCartAction()
const memberWishlistStore = useMemberWishlistStore()
const memberWishlistAction = useMemberWishlistAction()

catalogDetailAction.bindProductDetailRouteSync()

onMounted(() => {
  void catalogDetailAction.loadProductDetail(String(route.params.slug ?? ''))
})
</script>

<template>
  <div
    v-if="catalogDetailStore.isLoading && !catalogDetailStore.activeDetail"
    class="mx-auto max-w-[1440px] px-6 py-12 lg:px-10"
  >
    <div class="grid grid-cols-1 gap-10 lg:grid-cols-12">
      <div class="lg:col-span-7"><UiSkeleton height-class="aspect-[4/5]" /></div>
      <div class="space-y-4 lg:col-span-5">
        <UiSkeleton height-class="h-6" width-class="w-24" />
        <UiSkeleton height-class="h-10" width-class="w-3/4" />
        <UiSkeleton height-class="h-24" />
      </div>
    </div>
  </div>

  <div v-else-if="catalogDetailStore.activeDetail" class="mx-auto max-w-[1440px]">
    <!-- Split Editorial Product Detail -->
    <section class="grid grid-cols-1 border-b border-line bg-surface-card lg:grid-cols-12">
      <div class="border-b border-line bg-surface-elevated p-8 lg:col-span-7 lg:border-b-0 lg:border-r lg:p-14">
        <div class="group relative mx-auto aspect-[4/5] max-w-lg overflow-hidden bg-surface-elevated">
          <button
            v-if="catalogDetailStore.activeGalleryImage"
            type="button"
            class="block h-full w-full cursor-zoom-in focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/50"
            :aria-label="tField(catalogDetailStore.activeDetail.nameZh, catalogDetailStore.activeDetail.nameEn)"
            @click="catalogDetailAction.openLightbox"
          >
            <img
              :src="catalogDetailStore.activeGalleryImage.url"
              :alt="tField(catalogDetailStore.activeDetail.nameZh, catalogDetailStore.activeDetail.nameEn)"
              fetchpriority="high"
              decoding="async"
              class="h-full w-full object-cover transition-transform duration-500 group-hover:scale-[1.02]"
            />
            <span
              aria-hidden="true"
              class="absolute bottom-4 right-4 flex h-9 w-9 items-center justify-center border border-line bg-surface-card/90 text-content-secondary transition-colors group-hover:text-content-primary"
            >
              <Maximize2 class="h-4 w-4" />
            </span>
          </button>
        </div>

        <!-- Thumbnail Strip -->
        <div class="mx-auto mt-5 flex max-w-lg items-center gap-3">
          <button
            v-for="(thumb, index) in catalogDetailStore.galleryImages"
            :key="thumb.url"
            type="button"
            class="flex items-center gap-3 border p-2 text-left transition-colors"
            :class="
              catalogDetailStore.detailSelection.activeImageIndex === index
                ? 'border-brand bg-surface-card'
                : 'border-line bg-surface-card/60 hover:border-line-bright'
            "
            @click="catalogDetailAction.selectGalleryImage(index)"
          >
            <img
              :src="thumb.url"
              :alt="thumb.label"
              loading="lazy"
              decoding="async"
              class="h-14 w-12 object-cover"
            />
            <span class="pr-2 text-[11px] tracking-[0.06em] text-content-secondary">
              {{ thumb.label }}
            </span>
          </button>
        </div>
      </div>

      <div class="flex flex-col justify-between p-8 lg:col-span-5 lg:p-12">
        <div>
          <div class="flex items-center justify-between">
            <UiBadge :tone="catalogDetailStore.activeVariantStockTone">
              {{ catalogDetailStore.activeVariantStockLabel }}
            </UiBadge>
            <button
              type="button"
              class="inline-flex items-center gap-1.5 text-xs text-content-secondary hover:text-accent"
              @click="memberWishlistAction.toggleWishlist(catalogDetailStore.activeDetail.id)"
            >
              <Heart
                class="h-4 w-4"
                :class="
                  memberWishlistStore.wishlistIdSet.has(catalogDetailStore.activeDetail.id)
                    ? 'fill-accent text-accent'
                    : ''
                "
              />
            </button>
          </div>

          <h1 class="mt-4 font-serif text-3xl font-normal text-content-primary sm:text-4xl">
            {{ tField(catalogDetailStore.activeDetail.nameZh, catalogDetailStore.activeDetail.nameEn) }}
          </h1>
          <p class="mt-2 text-sm text-content-secondary">
            {{ tField(catalogDetailStore.activeDetail.subtitleZh, catalogDetailStore.activeDetail.subtitleEn) }}
          </p>

          <p
            v-if="catalogDetailStore.activeVariant"
            class="numeric mt-6 text-2xl font-medium text-content-primary"
          >
            {{ formatCurrency(catalogDetailStore.activeVariant.price) }}
          </p>

          <!-- Variant Picker -->
          <div class="mt-8 border-t border-line pt-6">
            <p class="text-xs font-medium uppercase tracking-[0.12em] text-content-secondary">
              {{ t('catalog.selectVariant') }}
            </p>
            <div class="mt-3 flex flex-wrap gap-2.5">
              <button
                v-for="variant in catalogDetailStore.activeDetail.variants"
                :key="variant.id"
                type="button"
                class="inline-flex items-center gap-2 border px-3.5 py-2 text-xs transition-colors"
                :class="
                  catalogDetailStore.activeVariant?.id === variant.id
                    ? 'border-brand bg-brand text-surface-card'
                    : 'border-line-bright bg-surface-card text-content-primary hover:border-brand'
                "
                @click="catalogDetailAction.selectVariant(variant.id)"
              >
                <span
                  class="h-3 w-3 rounded-full border border-line"
                  :style="{ backgroundColor: variant.colorHex }"
                />
                <span>{{ tField(variant.labelZh, variant.labelEn) }}</span>
              </button>
            </div>
          </div>

          <!-- Quantity + Add to Cart -->
          <div class="mt-7 flex items-center gap-3">
            <div class="inline-flex items-center border border-line-bright bg-surface-card">
              <button
                type="button"
                class="px-3 py-3 text-content-secondary hover:bg-surface-elevated"
                @click="catalogDetailAction.decrementQuantity"
              >
                <Minus class="h-3.5 w-3.5" />
              </button>
              <span class="numeric w-10 text-center text-sm">
                {{ catalogDetailStore.detailSelection.quantity }}
              </span>
              <button
                type="button"
                class="px-3 py-3 text-content-secondary hover:bg-surface-elevated"
                @click="catalogDetailAction.incrementQuantity"
              >
                <Plus class="h-3.5 w-3.5" />
              </button>
            </div>

            <UiButton
              size="lg"
              is-block
              :is-disabled="!catalogDetailStore.canAddActiveVariantToCart"
              @click="catalogDetailAction.addActiveDetailToCart"
            >
              {{ t('catalog.addToCart') }}
            </UiButton>
          </div>

          <!-- Editorial Specs -->
          <div class="mt-10 divide-y divide-line border-t border-line text-sm">
            <div class="py-4">
              <p class="text-xs font-medium uppercase tracking-[0.12em] text-content-primary">
                {{ t('catalog.descriptionTitle') }}
              </p>
              <p class="mt-2 leading-relaxed text-content-secondary">
                {{ tField(catalogDetailStore.activeDetail.descriptionZh, catalogDetailStore.activeDetail.descriptionEn) }}
              </p>
            </div>
            <div class="py-4">
              <p class="text-xs font-medium uppercase tracking-[0.12em] text-content-primary">
                {{ t('catalog.materialTitle') }}
              </p>
              <p class="mt-2 text-content-secondary">
                {{ tField(catalogDetailStore.activeDetail.materialZh, catalogDetailStore.activeDetail.materialEn) }}
              </p>
            </div>
            <div class="py-4">
              <p class="text-xs font-medium uppercase tracking-[0.12em] text-content-primary">
                {{ t('catalog.shippingTitle') }}
              </p>
              <p class="mt-2 text-content-secondary">{{ t('catalog.shippingNote') }}</p>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Related Products -->
    <section
      v-if="catalogDetailStore.activeDetail.relatedProducts.length > 0"
      class="bg-surface-base pb-20 lg:pb-24"
    >
      <div class="border-b border-line bg-surface-card px-6 py-6 lg:px-10">
        <h2 class="gallery-section-title">{{ t('catalog.relatedProducts') }}</h2>
      </div>
      <div class="px-6 pt-10 lg:px-10 lg:pt-12">
        <div class="grid grid-cols-1 border-l border-t border-line sm:grid-cols-2 lg:grid-cols-4">
          <ProductCard
            v-for="related in catalogDetailStore.activeDetail.relatedProducts"
            :key="related.id"
            :product="related"
            :is-wishlisted="memberWishlistStore.wishlistIdSet.has(related.id)"
            @open="catalogDetailAction.openProduct"
            @quick-add="cartAction.quickAddProduct"
            @toggle-wishlist="memberWishlistAction.toggleWishlist"
          />
        </div>
      </div>
    </section>

    <!-- Lightbox Image Modal -->
    <Teleport to="body">
      <div
        v-if="catalogDetailStore.detailSelection.isLightboxOpen && catalogDetailStore.activeGalleryImage"
        role="dialog"
        aria-modal="true"
        :aria-label="catalogDetailStore.activeGalleryImage.label"
        class="fixed inset-0 z-[70] flex items-center justify-center bg-brand/85 p-6 backdrop-blur-sm"
        @click.self="catalogDetailAction.closeLightbox"
      >
        <button
          type="button"
          class="absolute right-6 top-6 p-2 text-surface-card/80 hover:text-surface-card focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-surface-card/60"
          :aria-label="t('common.close')"
          @click="catalogDetailAction.closeLightbox"
        >
          <X class="h-6 w-6" />
        </button>
        <img
          :src="catalogDetailStore.activeGalleryImage.url"
          :alt="catalogDetailStore.activeGalleryImage.label"
          decoding="async"
          class="max-h-[86vh] max-w-[90vw] object-contain"
        />
      </div>
    </Teleport>
  </div>
</template>
