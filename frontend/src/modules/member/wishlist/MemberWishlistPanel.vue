<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import ProductCard from '@/components/card/ProductCard.vue'
import UiEmptyState from '@/components/state/UiEmptyState.vue'
import { useCartAction } from '@/modules/cart/useCartAction'
import { useMemberWishlistAction } from './useMemberWishlistAction'
import { useMemberWishlistStore } from './useMemberWishlistStore'

const { t } = useI18n()
const cartAction = useCartAction()
const memberWishlistStore = useMemberWishlistStore()
const memberWishlistAction = useMemberWishlistAction()
</script>

<template>
  <div class="mt-8">
    <UiEmptyState v-if="memberWishlistStore.wishlist.length === 0" :title="t('member.noWishlist')" />
    <div v-else class="grid grid-cols-1 border-l border-t border-line sm:grid-cols-2 lg:grid-cols-4">
      <ProductCard
        v-for="product in memberWishlistStore.wishlist"
        :key="product.id"
        :product="product"
        is-wishlisted
        @open="memberWishlistAction.openProduct"
        @quick-add="cartAction.quickAddProduct"
        @toggle-wishlist="memberWishlistAction.toggleWishlist"
      />
    </div>
  </div>
</template>
