<script setup lang="ts">
import { computed } from 'vue'

interface UiBadgeProps {
  tone?: 'neutral' | 'accent' | 'success' | 'warning' | 'danger'
}

const props = withDefaults(defineProps<UiBadgeProps>(), {
  tone: 'neutral',
})

const badgeClasses = computed(() => {
  const toneMap: Record<NonNullable<UiBadgeProps['tone']>, string> = {
    neutral: 'bg-surface-elevated text-content-secondary border-line',
    accent: 'bg-accent-soft text-accent border-accent/20',
    success: 'bg-status-success-soft text-status-success border-status-success/20',
    warning: 'bg-status-warning-soft text-status-warning border-status-warning/20',
    danger: 'bg-status-danger-soft text-status-danger border-status-danger/20',
  }

  return `inline-flex items-center whitespace-nowrap border px-2.5 py-0.5 text-[11px] font-medium uppercase tracking-[0.12em] ${toneMap[props.tone]}`
})
</script>

<template>
  <span :class="badgeClasses">
    <slot />
  </span>
</template>
