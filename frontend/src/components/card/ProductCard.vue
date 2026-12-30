<script setup lang="ts">
import { computed } from 'vue'
import { Heart, Plus } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useLocalizedField } from '@/core/i18n/localize'
import type { ProductSummaryDto } from '@/core/types/commerceTypes'
import { formatCurrency } from '@/core/utils/format'

interface ProductCardProps {
  product: ProductSummaryDto
  isWishlisted?: boolean
  isGalleryBordered?: boolean
}

const props = withDefaults(defineProps<ProductCardProps>(), {
  isWishlisted: false,
  isGalleryBordered: true,
})

const emit = defineEmits<{
  open: [slug: string]
  quickAdd: [product: ProductSummaryDto]
  toggleWishlist: [productId: string]
}>()

const { t } = useI18n()
const { tField } = useLocalizedField()

const productTitle = computed(() => tField(props.product.nameZh, props.product.nameEn))

const isSoldOut = computed(() => props.product.totalStock <= 0)
</script>

<template>
  <article
    class="group relative flex flex-col bg-surface-card transition-colors duration-200 hover:bg-[#FCFBF9]"
    :class="isGalleryBordered ? 'border-b border-r border-line p-6 sm:p-7' : 'border border-line p-6 sm:p-7'"
  >
    <div class="relative aspect-[4/5] w-full overflow-hidden bg-surface-elevated">
      <button
        type="button"
        class="block h-full w-full text-left focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
        :aria-label="productTitle"
        @click="emit('open', product.slug)"
      >
        <img
          :src="product.imageUrl"
          :alt="productTitle"
          loading="lazy"
          decoding="async"
          class="h-full w-full object-cover transition-transform duration-500 ease-out group-hover:scale-[1.03]"
        />
      </button>

      <button
        type="button"
        class="absolute right-3 top-3 flex h-8 w-8 items-center justify-center bg-surface-card/85 text-content-secondary backdrop-blur-sm transition-colors hover:text-accent"
        :aria-label="productTitle"
        @click.stop="emit('toggleWishlist', product.id)"
      >
        <Heart
          class="h-3.5 w-3.5"
          :class="isWishlisted ? 'fill-accent text-accent' : 'text-content-secondary'"
        />
      </button>

      <button
        v-if="!isSoldOut"
        type="button"
        class="absolute bottom-3 right-3 inline-flex items-center gap-1 border border-line bg-surface-card/95 px-3 py-1.5 text-[11px] font-medium uppercase tracking-[0.12em] text-content-primary opacity-0 transition-all duration-200 hover:border-brand hover:bg-brand hover:text-surface-card group-hover:opacity-100"
        @click.stop="emit('quickAdd', product)"
      >
        <Plus class="h-3 w-3" />
        <span>{{ t('catalog.quickAdd') }}</span>
      </button>

      <span
        v-if="isSoldOut"
        class="absolute left-3 top-3 bg-brand/85 px-2.5 py-1 text-[10px] uppercase tracking-[0.14em] text-surface-card"
      >
        {{ t('catalog.outOfStock') }}
      </span>
    </div>

    <div class="mt-5 flex flex-1 flex-col justify-between gap-3.5">
      <div>
        <button
          type="button"
          class="line-clamp-1 block w-full text-left text-sm font-normal tracking-[0.02em] text-content-primary transition-colors hover:text-accent focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
          @click="emit('open', product.slug)"
        >
          {{ productTitle }}
        </button>

        <div v-if="product.variants.length > 1" class="mt-2.5 flex items-center gap-2">
          <span
            v-for="variant in product.variants"
            :key="variant.id"
            class="h-3 w-3 rounded-full border border-line-bright"
            :style="{ backgroundColor: variant.colorHex }"
            :title="tField(variant.labelZh, variant.labelEn)"
          />
        </div>
      </div>

      <p class="numeric pt-1 text-xs font-medium tracking-[0.04em] text-content-secondary">
        {{ formatCurrency(product.basePrice) }}
      </p>
    </div>
  </article>
</template>
