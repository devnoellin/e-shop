<script setup lang="ts">
import { onMounted } from 'vue'
import { Plus, Trash2 } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import AnnouncementMarquee from '@/components/banner/AnnouncementMarquee.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import { useAdminContentAction } from './useAdminContentAction'
import { useAdminContentStore } from './useAdminContentStore'

const { t } = useI18n()
const adminContentStore = useAdminContentStore()
const adminContentAction = useAdminContentAction()

onMounted(() => {
  void adminContentAction.loadContent()
})
</script>

<template>
  <div class="space-y-10">
    <h1 class="font-serif text-3xl text-content-primary">{{ t('admin.navContent') }}</h1>

    <!-- Live Storefront Marquee Preview -->
    <section class="space-y-2 border border-line bg-surface-card p-4">
      <p class="gallery-section-title text-content-muted">{{ t('admin.livePreviewLabel') }}</p>
      <AnnouncementMarquee :items="adminContentStore.content.marquees" />
    </section>

    <!-- Marquee Section -->
    <section class="space-y-4 border border-line bg-surface-card p-6">
      <h2 class="gallery-section-title">{{ t('admin.marqueeSection') }}</h2>
      <div class="divide-y divide-line border border-line">
        <div
          v-for="item in adminContentStore.content.marquees"
          :key="item.id"
          class="flex items-center justify-between gap-4 px-4 py-3 text-sm"
        >
          <div>
            <p class="text-content-primary">{{ item.textZh }}</p>
            <p class="text-xs text-content-muted">{{ item.textEn }} · {{ item.linkUrl }}</p>
          </div>
          <button
            type="button"
            class="text-content-muted hover:text-status-danger"
            @click="adminContentAction.deleteMarquee(item.id)"
          >
            <Trash2 class="h-4 w-4" />
          </button>
        </div>
      </div>

      <form class="grid grid-cols-1 gap-3 pt-2 md:grid-cols-12" @submit.prevent="adminContentAction.submitCreateMarquee">
        <div class="md:col-span-5">
          <UiInput v-model="adminContentStore.marqueeForm.textZh" :placeholder="t('admin.marqueeZhPlaceholder')" />
        </div>
        <div class="md:col-span-4">
          <UiInput v-model="adminContentStore.marqueeForm.textEn" :placeholder="t('admin.marqueeEnPlaceholder')" />
        </div>
        <div class="md:col-span-3">
          <UiButton type="submit" is-block>
            <Plus class="h-3.5 w-3.5" />
            <span>{{ t('admin.addMarquee') }}</span>
          </UiButton>
        </div>
      </form>
    </section>

    <!-- Hero Banners Section -->
    <section class="space-y-4 border border-line bg-surface-card p-6">
      <h2 class="gallery-section-title">{{ t('admin.bannerSection') }}</h2>
      <div class="grid grid-cols-1 gap-4 md:grid-cols-3">
        <div
          v-for="banner in adminContentStore.content.banners"
          :key="banner.id"
          class="border border-line bg-surface-base"
        >
          <img
            :src="banner.imageUrl"
            :alt="banner.titleZh"
            loading="lazy"
            decoding="async"
            class="aspect-[16/9] w-full object-cover"
          />
          <div class="flex items-start justify-between gap-2 p-4">
            <div>
              <p class="font-serif text-lg text-content-primary">{{ banner.titleZh }}</p>
              <p class="mt-1 text-xs text-content-muted">{{ banner.titleEn }}</p>
            </div>
            <button
              type="button"
              class="text-content-muted hover:text-status-danger"
              @click="adminContentAction.deleteBanner(banner.id)"
            >
              <Trash2 class="h-4 w-4" />
            </button>
          </div>
        </div>
      </div>

      <form
        class="grid grid-cols-1 gap-3 border-t border-line pt-4 md:grid-cols-12"
        @submit.prevent="adminContentAction.submitCreateBanner"
      >
        <div class="md:col-span-3">
          <UiInput v-model="adminContentStore.bannerForm.titleZh" :placeholder="t('admin.bannerTitleZhPlaceholder')" />
        </div>
        <div class="md:col-span-3">
          <UiInput v-model="adminContentStore.bannerForm.titleEn" :placeholder="t('admin.bannerTitleEnPlaceholder')" />
        </div>
        <div class="md:col-span-3">
          <UiInput v-model="adminContentStore.bannerForm.subtitleZh" :placeholder="t('admin.bannerSubZhPlaceholder')" />
        </div>
        <div class="md:col-span-3">
          <UiButton type="submit" is-block>
            <Plus class="h-3.5 w-3.5" />
            <span>{{ t('admin.addBanner') }}</span>
          </UiButton>
        </div>
      </form>
    </section>
  </div>
</template>
