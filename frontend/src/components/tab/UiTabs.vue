<script setup lang="ts">
export interface UiTabItem {
  key: string
  label: string
  count?: number
}

interface UiTabsProps {
  items: UiTabItem[]
  modelValue: string
}

defineProps<UiTabsProps>()

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()
</script>

<template>
  <div class="flex flex-wrap items-center gap-6 border-b border-line">
    <button
      v-for="item in items"
      :key="item.key"
      type="button"
      class="relative pb-3 text-xs font-medium tracking-[0.08em] transition-colors"
      :class="
        modelValue === item.key
          ? 'text-content-primary after:absolute after:bottom-0 after:left-0 after:right-0 after:h-[1.5px] after:bg-brand'
          : 'text-content-muted hover:text-content-primary'
      "
      @click="emit('update:modelValue', item.key)"
    >
      <span>{{ item.label }}</span>
      <span
        v-if="item.count !== undefined"
        class="numeric ml-1.5 text-[11px] text-content-muted"
      >
        ({{ item.count }})
      </span>
    </button>
  </div>
</template>
