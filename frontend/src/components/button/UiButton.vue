<script setup lang="ts">
import { computed } from 'vue'

interface UiButtonProps {
  variant?: 'primary' | 'secondary' | 'ghost' | 'accent' | 'danger'
  size?: 'sm' | 'md' | 'lg'
  type?: 'button' | 'submit' | 'reset'
  isDisabled?: boolean
  isLoading?: boolean
  isBlock?: boolean
}

const props = withDefaults(defineProps<UiButtonProps>(), {
  variant: 'primary',
  size: 'md',
  type: 'button',
  isDisabled: false,
  isLoading: false,
  isBlock: false,
})

const buttonClasses = computed(() => {
  const variantMap: Record<NonNullable<UiButtonProps['variant']>, string> = {
    primary: 'bg-brand text-surface-card hover:bg-brand-hover border border-brand',
    secondary: 'bg-surface-card text-content-primary hover:bg-surface-elevated border border-line-bright',
    ghost: 'bg-transparent text-content-secondary hover:text-content-primary hover:bg-surface-elevated border border-transparent',
    accent: 'bg-accent text-surface-card hover:bg-accent-hover border border-accent',
    danger: 'bg-status-danger text-surface-card hover:opacity-90 border border-status-danger',
  }

  const sizeMap: Record<NonNullable<UiButtonProps['size']>, string> = {
    sm: 'px-3.5 py-1.5 text-xs tracking-[0.08em]',
    md: 'px-5 py-2.5 text-xs tracking-[0.12em]',
    lg: 'px-7 py-3.5 text-xs tracking-[0.14em]',
  }

  return [
    'inline-flex items-center justify-center gap-2 font-medium uppercase transition-colors duration-200 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/45 disabled:cursor-not-allowed disabled:opacity-45',
    variantMap[props.variant],
    sizeMap[props.size],
    props.isBlock ? 'w-full' : '',
  ]
})
</script>

<template>
  <button :type="type" :disabled="isDisabled || isLoading" :class="buttonClasses">
    <span
      v-if="isLoading"
      class="inline-block h-3.5 w-3.5 animate-spin rounded-full border border-current border-t-transparent"
    />
    <slot />
  </button>
</template>
