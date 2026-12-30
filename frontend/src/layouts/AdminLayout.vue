<script setup lang="ts">
import { ArrowLeft, Globe } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useAdminLayout } from '@/layouts/useAdminLayout'
import { useMemberSessionStore } from '@/modules/member/session/useMemberSessionStore'

const { t } = useI18n()
const memberSessionStore = useMemberSessionStore()
const { isPreviewMode, navItems, isNavActive, toggleLocale } = useAdminLayout()
</script>

<template>
  <div class="flex min-h-screen bg-surface-base text-content-primary">
    <aside class="hidden w-64 shrink-0 flex-col border-r border-line bg-surface-card lg:flex">
      <div class="border-b border-line px-6 py-5">
        <p class="text-sm font-medium tracking-[0.26em] text-content-primary">{{ t('brand.name') }}</p>
        <p class="mt-1 text-[11px] uppercase tracking-[0.14em] text-content-muted">{{ t('admin.title') }}</p>
      </div>

      <nav class="flex-1 space-y-1 p-4">
        <RouterLink
          v-for="item in navItems"
          :key="item.to"
          :to="item.to"
          class="flex items-center gap-3 px-3.5 py-2.5 text-xs font-medium tracking-[0.06em] transition-colors"
          :class="
            isNavActive(item.to, item.isExact)
              ? 'bg-brand text-surface-card'
              : 'text-content-secondary hover:bg-surface-elevated hover:text-content-primary'
          "
        >
          <component :is="item.icon" class="h-4 w-4 stroke-[1.6]" />
          <span>{{ t(item.labelKey) }}</span>
        </RouterLink>
      </nav>

      <div class="border-t border-line p-4">
        <RouterLink
          to="/"
          class="flex items-center gap-2 px-3 py-2 text-xs text-content-secondary transition-colors hover:text-content-primary"
        >
          <ArrowLeft class="h-3.5 w-3.5" />
          <span>{{ t('nav.backToStore') }}</span>
        </RouterLink>
      </div>
    </aside>

    <div class="flex min-w-0 flex-1 flex-col">
      <header class="flex h-16 items-center justify-between border-b border-line bg-surface-card px-6">
        <div class="flex items-center gap-4">
          <RouterLink to="/" class="text-xs text-content-secondary hover:text-content-primary lg:hidden">
            ← {{ t('brand.name') }}
          </RouterLink>
          <span class="text-xs font-medium tracking-[0.1em] text-content-primary">{{ t('admin.title') }}</span>
          <span
            v-if="isPreviewMode"
            class="inline-flex shrink-0 items-center rounded-full border border-line bg-surface-elevated px-2.5 py-0.5 text-[10px] font-medium tracking-[0.12em] text-content-secondary"
          >
            {{ t('common.previewBadge') }}
          </span>
        </div>
        <div class="flex items-center gap-4">
          <button
            type="button"
            class="inline-flex items-center gap-1 text-xs text-content-secondary hover:text-content-primary"
            @click="toggleLocale"
          >
            <Globe class="h-3.5 w-3.5" />
            <span>{{ t('common.switchLang') }}</span>
          </button>
          <span class="text-xs text-content-secondary">{{ memberSessionStore.currentUser?.displayName }}</span>
        </div>
      </header>

      <!-- Mobile Horizontal Sub-nav -->
      <div class="flex gap-2 overflow-x-auto border-b border-line bg-surface-card px-4 py-2.5 lg:hidden">
        <RouterLink
          v-for="item in navItems"
          :key="item.to"
          :to="item.to"
          class="shrink-0 border border-line px-3 py-1.5 text-xs text-content-secondary"
          active-class="border-brand bg-brand text-surface-card"
        >
          {{ t(item.labelKey) }}
        </RouterLink>
      </div>

      <main class="flex-1 p-6 lg:p-8">
        <RouterView />
      </main>
    </div>
  </div>
</template>
