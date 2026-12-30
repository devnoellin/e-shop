<script setup lang="ts">
import { onBeforeUnmount, onMounted } from 'vue'
import { ChevronLeft, ChevronRight } from 'lucide-vue-next'
import UiButton from '@/components/button/UiButton.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatSlideNumber } from '../storefrontFormatters'
import { useStorefrontAction } from './useStorefrontAction'
import { useStorefrontStore } from './useStorefrontStore'

const { tField } = useLocalizedField()
const storefrontStore = useStorefrontStore()
const storefrontAction = useStorefrontAction()

onMounted(() => {
  storefrontAction.mountHeroCarousel()
})

onBeforeUnmount(() => {
  storefrontAction.unmountHeroCarousel()
})
</script>

<template>
  <section
    v-if="storefrontStore.activeBanner"
    class="border-b border-line bg-surface-base"
    @mouseenter="storefrontAction.stopHeroAutoplay"
    @mouseleave="storefrontAction.startHeroAutoplay"
    @touchstart.passive="storefrontAction.handleHeroTouchStart"
    @touchend.passive="storefrontAction.handleHeroTouchEnd"
  >
    <div class="mx-auto grid max-w-[1440px] grid-cols-1 lg:grid-cols-12">
      <!-- Left 40% (5/12) Editorial Typography Panel -->
      <div
        class="flex flex-col justify-between border-b border-line px-6 py-12 sm:px-10 lg:col-span-5 lg:min-h-[520px] lg:border-b-0 lg:border-r lg:px-12 lg:py-16"
      >
        <div class="my-auto max-w-md py-4">
          <h1
            class="font-serif text-4xl font-normal leading-[1.15] tracking-tight text-content-primary sm:text-5xl"
          >
            {{ tField(storefrontStore.activeBanner.titleZh, storefrontStore.activeBanner.titleEn) }}
          </h1>
          <p class="mt-5 text-sm leading-relaxed text-content-secondary">
            {{ tField(storefrontStore.activeBanner.subtitleZh, storefrontStore.activeBanner.subtitleEn) }}
          </p>
          <div class="mt-8">
            <UiButton size="lg" @click="storefrontAction.navigateToActiveBanner">
              {{ tField(storefrontStore.activeBanner.ctaLabelZh, storefrontStore.activeBanner.ctaLabelEn) }}
            </UiButton>
          </div>
        </div>

        <!-- 01 ─── 03 Editorial Carousel Indicator -->
        <div class="mt-10 flex items-center justify-between pt-4">
          <div class="flex items-center gap-3">
            <span class="numeric text-xs font-medium text-content-primary">
              {{ formatSlideNumber(storefrontStore.currentIndex + 1) }}
            </span>
            <div class="flex items-center gap-1.5">
              <button
                v-for="(slide, idx) in storefrontStore.banners"
                :key="slide.id"
                type="button"
                class="h-[2px] transition-all duration-300"
                :class="
                  idx === storefrontStore.currentIndex
                    ? 'w-10 bg-accent'
                    : 'w-5 bg-line-bright hover:bg-content-muted'
                "
                :aria-label="`Slide ${idx + 1}`"
                @click="storefrontAction.selectHeroSlide(idx)"
              />
            </div>
            <span class="numeric text-xs text-content-muted">
              {{ formatSlideNumber(storefrontStore.totalSlides) }}
            </span>
          </div>

          <div class="flex items-center gap-1.5">
            <button
              type="button"
              class="flex h-8 w-8 items-center justify-center border border-line bg-surface-card text-content-secondary transition-colors hover:border-brand hover:text-content-primary"
              aria-label="Previous slide"
              @click="storefrontAction.goPrevSlide"
            >
              <ChevronLeft class="h-4 w-4" />
            </button>
            <button
              type="button"
              class="flex h-8 w-8 items-center justify-center border border-line bg-surface-card text-content-secondary transition-colors hover:border-brand hover:text-content-primary"
              aria-label="Next slide"
              @click="storefrontAction.goNextSlide"
            >
              <ChevronRight class="h-4 w-4" />
            </button>
          </div>
        </div>
      </div>

      <!-- Right 60% (7/12) Full-Bleed Sunlit Photography -->
      <div
        class="relative aspect-[16/10] overflow-hidden bg-surface-elevated lg:col-span-7 lg:aspect-auto lg:min-h-[520px]"
      >
        <img
          :key="storefrontStore.activeBanner.id"
          :src="storefrontStore.activeBanner.imageUrl"
          :alt="tField(storefrontStore.activeBanner.titleZh, storefrontStore.activeBanner.titleEn)"
          fetchpriority="high"
          decoding="async"
          class="h-full w-full object-cover transition-opacity duration-500"
        />
      </div>
    </div>
  </section>
</template>
