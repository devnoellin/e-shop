<script setup lang="ts">
import { onMounted } from 'vue'
import { Search } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import UiButton from '@/components/button/UiButton.vue'
import ProductCard from '@/components/card/ProductCard.vue'
import UiEmptyState from '@/components/state/UiEmptyState.vue'
import UiSkeleton from '@/components/state/UiSkeleton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberWishlistAction } from '@/modules/member/wishlist/useMemberWishlistAction'
import { useMemberWishlistStore } from '@/modules/member/wishlist/useMemberWishlistStore'
import { useCatalogListAction } from './useCatalogListAction'
import { useCatalogListStore } from './useCatalogListStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const route = useRoute()
const catalogListStore = useCatalogListStore()
const catalogListAction = useCatalogListAction()
const cartAction = useCartAction()
const memberWishlistStore = useMemberWishlistStore()
const memberWishlistAction = useMemberWishlistAction()

catalogListAction.bindProductListRouteSync()

onMounted(() => {
  void catalogListAction.initializeProductList(route.query)
})
</script>

<template>
  <div class="mx-auto max-w-[1440px]">
    <section class="border-b border-line bg-surface-card px-6 py-10 lg:px-10">
      <p class="gallery-section-title text-content-muted">E-SHOP CATALOG</p>
      <h1 class="mt-2 font-serif text-4xl font-normal text-content-primary">
        {{ t('catalog.title') }}
      </h1>
      <p class="mt-2 max-w-xl text-sm text-content-secondary">
        {{ t('catalog.subtitle') }}
      </p>
    </section>

    <section class="border-b border-line bg-surface-base px-6 py-4 lg:px-10">
      <div class="flex flex-col gap-4 lg:flex-row lg:items-center lg:justify-between">
        <div class="flex flex-nowrap items-center gap-4 overflow-x-auto pb-1">
          <button
            type="button"
            class="shrink-0 whitespace-nowrap pb-1 text-xs transition-colors"
            :class="
              catalogListStore.filterState.selectedCategory === 'all'
                ? 'border-b border-brand font-medium text-content-primary'
                : 'text-content-muted hover:text-content-primary'
            "
            @click="catalogListAction.selectCategory('all')"
          >
            {{ t('home.allCategories') }}
          </button>
          <button
            v-for="category in catalogListStore.categories"
            :key="category.slug"
            type="button"
            class="shrink-0 whitespace-nowrap pb-1 text-xs transition-colors"
            :class="
              catalogListStore.filterState.selectedCategory === category.slug
                ? 'border-b border-brand font-medium text-content-primary'
                : 'text-content-muted hover:text-content-primary'
            "
            @click="catalogListAction.selectCategory(category.slug)"
          >
            {{ tField(category.nameZh, category.nameEn) }}
          </button>
        </div>

        <div class="flex flex-wrap items-center gap-3">
          <form
            class="flex items-center border border-line bg-surface-card px-3 py-1.5 focus-within:border-brand focus-within:ring-2 focus-within:ring-brand/25"
            @submit.prevent="catalogListAction.applyFilters"
          >
            <Search class="mr-2 h-3.5 w-3.5 text-content-muted" />
            <input
              v-model="catalogListStore.filterState.keyword"
              type="text"
              :placeholder="t('catalog.searchPlaceholder')"
              class="w-40 bg-transparent text-xs text-content-primary placeholder:text-content-muted focus-visible:outline-none sm:w-48"
            />
          </form>

          <select
            v-model="catalogListStore.filterState.priceRange"
            class="border border-line bg-surface-card px-3 py-1.5 text-xs text-content-primary focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
          >
            <option value="all">{{ t('catalog.priceRangeAll') }}</option>
            <option value="under800">{{ t('catalog.priceUnder800') }}</option>
            <option value="800to1500">{{ t('catalog.price800To1500') }}</option>
            <option value="over1500">{{ t('catalog.priceOver1500') }}</option>
          </select>

          <select
            v-model="catalogListStore.filterState.sortBy"
            class="border border-line bg-surface-card px-3 py-1.5 text-xs text-content-primary focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
            @change="catalogListAction.applyFilters"
          >
            <option value="newest">{{ t('catalog.sortNewest') }}</option>
            <option value="popular">{{ t('catalog.sortPopular') }}</option>
            <option value="price_asc">{{ t('catalog.sortPriceAsc') }}</option>
            <option value="price_desc">{{ t('catalog.sortPriceDesc') }}</option>
          </select>

          <label
            class="inline-flex cursor-pointer items-center gap-2 border border-line bg-surface-card px-3 py-1.5 text-xs text-content-secondary"
          >
            <input
              v-model="catalogListStore.filterState.isInStockOnly"
              type="checkbox"
              class="accent-brand"
            />
            <span>{{ t('catalog.inStockOnly') }}</span>
          </label>

          <span class="numeric text-xs text-content-muted">
            {{ t('catalog.resultCount', { count: catalogListStore.displayedProducts.length }) }}
          </span>
        </div>
      </div>
    </section>

    <section v-if="catalogListStore.isLoading" class="px-6 py-10 pb-20 lg:px-10 lg:py-12 lg:pb-24">
      <div class="grid grid-cols-1 border-l border-t border-line sm:grid-cols-2 lg:grid-cols-4">
        <div
          v-for="n in 8"
          :key="n"
          class="border-b border-r border-line bg-surface-card p-6 sm:p-7"
        >
          <UiSkeleton height-class="aspect-[4/5]" />
          <UiSkeleton height-class="h-4 mt-5" width-class="w-2/3" />
          <UiSkeleton height-class="h-3 mt-3" width-class="w-1/3" />
        </div>
      </div>
    </section>

    <section
      v-else-if="catalogListStore.displayedProducts.length === 0"
      class="px-6 py-12 pb-20 lg:px-10 lg:py-16 lg:pb-24"
    >
      <UiEmptyState :title="t('catalog.emptyTitle')" :description="t('catalog.emptyDesc')">
        <template #action>
          <UiButton variant="secondary" @click="catalogListAction.resetFilters">
            {{ t('catalog.resetFilters') }}
          </UiButton>
        </template>
      </UiEmptyState>
    </section>

    <section v-else class="px-6 py-10 pb-20 lg:px-10 lg:py-12 lg:pb-24">
      <div class="grid grid-cols-1 border-l border-t border-line sm:grid-cols-2 lg:grid-cols-4">
        <ProductCard
          v-for="product in catalogListStore.displayedProducts"
          :key="product.id"
          :product="product"
          :is-wishlisted="memberWishlistStore.wishlistIdSet.has(product.id)"
          @open="catalogListAction.openProduct"
          @quick-add="cartAction.quickAddProduct"
          @toggle-wishlist="memberWishlistAction.toggleWishlist"
        />
      </div>
    </section>
  </div>
</template>
