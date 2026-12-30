<script setup lang="ts">
interface UiEmptyStateProps {
  title: string
  description?: string
}

withDefaults(defineProps<UiEmptyStateProps>(), {
  description: '',
})
</script>

<template>
  <div class="flex flex-col items-center justify-center border border-line bg-surface-card px-6 py-16 text-center">
    <p class="font-serif text-xl text-content-primary">{{ title }}</p>
    <p v-if="description" class="mt-2 max-w-md text-sm text-content-secondary">{{ description }}</p>
    <div v-if="$slots.action" class="mt-6">
      <slot name="action" />
    </div>
  </div>
</template>
