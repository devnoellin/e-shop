<script setup lang="ts">
interface UiSkeletonProps {
  heightClass?: string
  widthClass?: string
}

withDefaults(defineProps<UiSkeletonProps>(), {
  heightClass: 'h-4',
  widthClass: 'w-full',
})
</script>

<template>
  <div
    class="animate-pulse bg-surface-elevated"
    :class="[heightClass, widthClass]"
    aria-hidden="true"
  />
</template>
