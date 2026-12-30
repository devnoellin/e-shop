<script setup lang="ts">
import { X } from 'lucide-vue-next'

export type UiToastTone = 'success' | 'error' | 'info'

export interface UiToastItem {
  id: number
  tone: UiToastTone
  message: string
}

interface UiToastContainerProps {
  toasts: UiToastItem[]
}

defineProps<UiToastContainerProps>()

const emit = defineEmits<{
  dismiss: [id: number]
}>()

function resolveToneClass(tone: UiToastTone): string {
  if (tone === 'success') {
    return 'border-l-2 border-l-status-success'
  }
  if (tone === 'error') {
    return 'border-l-2 border-l-status-danger'
  }

  return 'border-l-2 border-l-brand'
}
</script>

<template>
  <div class="pointer-events-none fixed bottom-6 left-6 z-[60] flex max-w-sm flex-col gap-2.5">
    <div
      v-for="item in toasts"
      :key="item.id"
      class="pointer-events-auto flex items-start justify-between gap-4 border border-line bg-surface-card px-4 py-3 text-sm text-content-primary shadow-gallery"
      :class="resolveToneClass(item.tone)"
    >
      <span class="leading-snug">{{ item.message }}</span>
      <button
        type="button"
        class="text-content-muted transition-colors hover:text-content-primary"
        aria-label="Dismiss"
        @click="emit('dismiss', item.id)"
      >
        <X class="h-3.5 w-3.5" />
      </button>
    </div>
  </div>
</template>
