<script setup lang="ts">
import { onMounted, onUnmounted, useId } from 'vue'
import { X } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'

interface UiModalProps {
  isOpen: boolean
  title: string
  maxWidthClass?: string
}

const props = withDefaults(defineProps<UiModalProps>(), {
  maxWidthClass: 'max-w-lg',
})

const emit = defineEmits<{
  close: []
}>()

const { t } = useI18n()
const titleId = useId()

function handleKeydown(event: KeyboardEvent): void {
  if (event.key === 'Escape' && props.isOpen) {
    emit('close')
  }
}

onMounted(() => {
  window.addEventListener('keydown', handleKeydown)
})

onUnmounted(() => {
  window.removeEventListener('keydown', handleKeydown)
})
</script>

<template>
  <Teleport to="body">
    <div
      v-if="props.isOpen"
      class="fixed inset-0 z-50 flex items-center justify-center bg-brand/35 p-4 backdrop-blur-[1px]"
      @click.self="emit('close')"
    >
      <div
        role="dialog"
        aria-modal="true"
        :aria-labelledby="titleId"
        class="w-full border border-line bg-surface-card shadow-gallery"
        :class="props.maxWidthClass"
      >
        <div class="flex items-center justify-between border-b border-line px-6 py-4">
          <h3 :id="titleId" class="font-serif text-xl font-normal text-content-primary">
            {{ props.title }}
          </h3>
          <button
            type="button"
            class="p-1 text-content-muted transition-colors hover:text-content-primary focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/40"
            :aria-label="t('common.close')"
            @click="emit('close')"
          >
            <X class="h-4 w-4" />
          </button>
        </div>
        <div class="max-h-[75vh] overflow-y-auto px-6 py-5">
          <slot />
        </div>
        <div v-if="$slots.footer" class="flex items-center justify-end gap-3 border-t border-line px-6 py-4">
          <slot name="footer" />
        </div>
      </div>
    </div>
  </Teleport>
</template>
