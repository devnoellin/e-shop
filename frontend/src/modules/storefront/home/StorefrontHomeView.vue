<script setup lang="ts">
import { onMounted } from 'vue'
import { ArrowRight } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import ProductCard from '@/components/card/ProductCard.vue'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiSkeleton from '@/components/state/UiSkeleton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberWishlistAction } from '@/modules/member/wishlist/useMemberWishlistAction'
import { useMemberWishlistStore } from '@/modules/member/wishlist/useMemberWishlistStore'
import HeroCarousel from './HeroCarousel.vue'
import { useStorefrontAction } from './useStorefrontAction'
import { useStorefrontStore } from './useStorefrontStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const storefrontStore = useStorefrontStore()
const storefrontAction = useStorefrontAction()
const cartAction = useCartAction()
const memberWishlistStore = useMemberWishlistStore()
const memberWishlistAction = useMemberWishlistAction()

onMounted(() => {
  void storefrontAction.loadHome()
})
</script>

<template>
  <div>
    <!-- 1. Split 40/60 Asymmetric Hero Carousel -->
    <HeroCarousel />

    <!-- 2. 3-Column Hairline-Separated Curated Bento Showcase -->
    <section class="border-b border-line bg-surface-card">
      <div class="mx-auto grid max-w-[1440px] grid-cols-1 divide-y divide-line md:grid-cols-3 md:divide-x md:divide-y-0">
        <RouterLink
          to="/shop?category=living"
          class="group flex flex-col justify-between p-8 transition-colors hover:bg-surface-base lg:p-10"
        >
          <h2 class="font-serif text-2xl font-normal text-content-primary">
            {{ t('home.bentoLinenTitle') }}
          </h2>
          <div class="mt-5 aspect-[16/10] w-full overflow-hidden bg-surface-elevated">
            <img
              src="/images/hero/bento-linen.jpg"
              :alt="t('home.bentoLinenTitle')"
              loading="lazy"
              decoding="async"
              class="h-full w-full object-cover transition-transform duration-500 group-hover:scale-[1.03]"
            />
          </div>
          <p class="mt-4 text-xs leading-relaxed text-content-secondary">
            {{ t('home.bentoLinenSub') }}
          </p>
        </RouterLink>

        <RouterLink
          to="/shop?category=aroma"
          class="group flex flex-col justify-between p-8 transition-colors hover:bg-surface-base lg:p-10"
        >
          <h2 class="font-serif text-2xl font-normal text-content-primary">
            {{ t('home.bentoAromaTitle') }}
          </h2>
          <div class="mt-5 aspect-[16/10] w-full overflow-hidden bg-surface-elevated">
            <img
              src="/images/hero/bento-aroma.jpg"
              :alt="t('home.bentoAromaTitle')"
              loading="lazy"
              decoding="async"
              class="h-full w-full object-cover transition-transform duration-500 group-hover:scale-[1.03]"
            />
          </div>
          <p class="mt-4 text-xs leading-relaxed text-content-secondary">
            {{ t('home.bentoAromaSub') }}
          </p>
        </RouterLink>

        <RouterLink
          to="/offers"
          class="group flex flex-col justify-between bg-surface-elevated p-8 transition-colors hover:bg-surface-hover lg:p-10"
        >
          <div>
            <h2 class="font-serif text-2xl font-normal leading-snug text-content-primary">
              {{ t('home.bentoCouponTitle') }}
            </h2>
            <div class="mt-4">
              <UiBadge tone="accent">{{ t('home.bentoCouponBadge') }}</UiBadge>
            </div>
            <p class="mt-4 text-sm leading-relaxed text-content-secondary">
              {{ t('home.bentoCouponDesc') }}
            </p>
            <div v-if="storefrontStore.highlightCoupons.length > 0" class="mt-6 space-y-2 border-t border-line pt-4">
              <div
                v-for="coupon in storefrontStore.highlightCoupons.slice(0, 2)"
                :key="coupon.id"
                class="flex items-center justify-between text-xs"
              >
                <span class="text-content-secondary">
                  {{ tField(coupon.titleZh, coupon.titleEn) }}
                </span>
                <span class="numeric font-medium text-accent">{{ coupon.code }}</span>
              </div>
            </div>
          </div>

          <span class="mt-8 inline-flex items-center gap-2 text-xs font-medium uppercase tracking-[0.14em] text-content-primary">
            <span>{{ t('home.viewDetails') }}</span>
            <ArrowRight class="h-3.5 w-3.5 transition-transform group-hover:translate-x-1" />
          </span>
        </RouterLink>
      </div>
    </section>

    <!-- 3. Curated Essentials Gallery Product Grid -->
    <section class="bg-surface-base">
      <div class="mx-auto max-w-[1440px]">
        <div
          class="flex flex-col gap-4 border-b border-line bg-surface-card px-6 py-6 sm:flex-row sm:items-center sm:justify-between lg:px-10"
        >
          <h2 class="gallery-section-title">{{ t('home.curatedEssentials') }}</h2>

          <div class="flex flex-nowrap items-center gap-5 overflow-x-auto pb-1">
            <button
              type="button"
              class="shrink-0 whitespace-nowrap pb-1 text-xs transition-colors"
              :class="
                storefrontStore.activeCategorySlug === 'all'
                  ? 'border-b border-brand font-medium text-content-primary'
                  : 'text-content-muted hover:text-content-primary'
              "
              @click="storefrontAction.selectCategorySlug('all')"
            >
              {{ t('home.allCategories') }}
            </button>
            <button
              v-for="category in storefrontStore.categories"
              :key="category.slug"
              type="button"
              class="shrink-0 whitespace-nowrap pb-1 text-xs transition-colors"
              :class="
                storefrontStore.activeCategorySlug === category.slug
                  ? 'border-b border-brand font-medium text-content-primary'
                  : 'text-content-muted hover:text-content-primary'
              "
              @click="storefrontAction.selectCategorySlug(category.slug)"
            >
              {{ tField(category.nameZh, category.nameEn) }}
            </button>
          </div>
        </div>

        <div class="px-6 py-10 lg:px-10 lg:py-12">
          <div
            v-if="storefrontStore.isLoading && storefrontStore.filteredFeaturedProducts.length === 0"
            class="grid grid-cols-1 border-l border-t border-line sm:grid-cols-2 lg:grid-cols-4"
          >
            <div v-for="n in 8" :key="n" class="border-b border-r border-line bg-surface-card p-6 sm:p-7">
              <UiSkeleton height-class="aspect-[4/5]" />
              <UiSkeleton height-class="h-4 mt-5" width-class="w-2/3" />
              <UiSkeleton height-class="h-3 mt-3" width-class="w-1/3" />
            </div>
          </div>

          <div
            v-else
            class="grid grid-cols-1 border-l border-t border-line sm:grid-cols-2 lg:grid-cols-4"
          >
            <ProductCard
              v-for="product in storefrontStore.filteredFeaturedProducts"
              :key="product.id"
              :product="product"
              :is-wishlisted="memberWishlistStore.wishlistIdSet.has(product.id)"
              @open="storefrontAction.openProduct"
              @quick-add="cartAction.quickAddProduct"
              @toggle-wishlist="memberWishlistAction.toggleWishlist"
            />
          </div>

          <div class="mt-12 flex justify-center">
            <RouterLink
              to="/shop"
              class="inline-flex items-center gap-2 border border-brand bg-surface-card px-8 py-3.5 text-xs font-medium uppercase tracking-[0.14em] text-content-primary transition-colors hover:bg-brand hover:text-surface-card"
            >
              <span>{{ t('home.viewAllProducts') }}</span>
              <ArrowRight class="h-3.5 w-3.5" />
            </RouterLink>
          </div>
        </div>
      </div>
    </section>

    <!-- 4. Calm Brand Philosophy Strip -->
    <section class="border-b border-line bg-surface-elevated/60">
      <div class="mx-auto max-w-3xl px-6 py-16 text-center">
        <p class="gallery-section-title text-content-muted">{{ t('home.philosophyLabel') }}</p>
        <h3 class="mt-3 font-serif text-3xl font-normal text-content-primary">
          {{ t('home.philosophyTitle') }}
        </h3>
        <p class="mt-4 text-sm leading-relaxed text-content-secondary">
          {{ t('home.philosophyDesc') }}
        </p>
      </div>
    </section>
  </div>
</template>
