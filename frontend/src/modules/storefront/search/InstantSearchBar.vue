<script setup lang="ts">
import { ArrowRight, Search, X } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency } from '@/core/utils/format'
import { useSearchAction } from './useSearchAction'
import { useSearchStore } from './useSearchStore'

interface InstantSearchBarProps {
  isOpen: boolean
}

defineProps<InstantSearchBarProps>()

const { t } = useI18n()
const { tField } = useLocalizedField()
const searchStore = useSearchStore()
const searchAction = useSearchAction()
const { popularKeywords, instantSearchMatches } = searchAction

searchAction.bindSearchRouteSync()
</script>

<template>
  <div v-if="isOpen" class="border-t border-line bg-surface-card shadow-gallery">
    <div class="mx-auto max-w-4xl px-6 py-6">
      <form
        class="flex items-center gap-3 border-b border-brand pb-3 focus-within:ring-2 focus-within:ring-brand/25"
        @submit.prevent="searchAction.submitSearch"
      >
        <Search class="h-4 w-4 text-content-muted" />
        <input
          v-model="searchStore.searchKeyword"
          type="text"
          autofocus
          :placeholder="t('nav.searchPlaceholder')"
          class="flex-1 bg-transparent text-sm text-content-primary placeholder:text-content-muted focus-visible:outline-none"
        />
        <button
          v-if="searchStore.searchKeyword"
          type="button"
          class="p-1 text-content-muted hover:text-content-primary"
          aria-label="Clear search"
          @click="searchAction.setSearchKeyword('')"
        >
          <X class="h-3.5 w-3.5" />
        </button>
        <button
          type="submit"
          class="bg-brand px-4 py-1.5 text-xs uppercase tracking-[0.12em] text-surface-card transition-colors hover:bg-brand-hover"
        >
          {{ t('common.confirm') }}
        </button>
      </form>

      <!-- Popular Keyword Chips -->
      <div class="mt-4 flex flex-wrap items-center gap-2">
        <span class="text-[11px] uppercase tracking-[0.12em] text-content-muted">
          {{ t('nav.searchPopular') }}
        </span>
        <button
          v-for="word in popularKeywords"
          :key="word"
          type="button"
          class="border border-line bg-surface-base px-3 py-1 text-xs text-content-secondary transition-colors hover:border-brand hover:text-content-primary"
          @click="searchAction.setSearchKeyword(word)"
        >
          {{ word }}
        </button>
      </div>

      <!-- Instant Match Grid -->
      <div class="mt-6">
        <div class="flex items-center justify-between">
          <p class="gallery-section-title text-content-muted">{{ t('nav.searchResultsTitle') }}</p>
          <button
            type="button"
            class="inline-flex items-center gap-1 text-xs text-content-secondary hover:text-content-primary"
            @click="searchAction.submitSearch"
          >
            <span>{{ t('nav.searchViewAll') }}</span>
            <ArrowRight class="h-3 w-3" />
          </button>
        </div>

        <p v-if="instantSearchMatches.length === 0" class="py-8 text-center text-xs text-content-muted">
          {{ t('nav.searchNoResults') }}
        </p>

        <div v-else class="mt-3 grid grid-cols-2 gap-3 sm:grid-cols-4">
          <button
            v-for="item in instantSearchMatches"
            :key="item.id"
            type="button"
            class="group flex flex-col border border-line bg-surface-base p-3 text-left transition-colors hover:border-brand"
            @click="searchAction.selectProduct(item.slug)"
          >
            <div class="aspect-[4/5] w-full overflow-hidden bg-surface-elevated">
              <img
                :src="item.imageUrl"
                :alt="tField(item.nameZh, item.nameEn)"
                loading="lazy"
                decoding="async"
                class="h-full w-full object-cover transition-transform duration-300 group-hover:scale-[1.03]"
              />
            </div>
            <p class="mt-2.5 line-clamp-1 text-xs text-content-primary">
              {{ tField(item.nameZh, item.nameEn) }}
            </p>
            <p class="numeric mt-1 text-[11px] text-content-secondary">
              {{ formatCurrency(item.basePrice) }}
            </p>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
