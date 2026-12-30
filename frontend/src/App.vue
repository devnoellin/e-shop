<script setup lang="ts">
import UiToastContainer from '@/components/toast/UiToastContainer.vue'
import { useToast } from '@/core/toast/toastService'

const toast = useToast()
</script>

<template>
  <RouterView />
  <UiToastContainer :toasts="toast.toasts.value" @dismiss="toast.dismiss" />
</template>
