<script setup lang="ts">
interface UiInputProps {
  modelValue: string
  label?: string
  type?: string
  placeholder?: string
  errorText?: string
  isRequired?: boolean
  isDisabled?: boolean
  autocomplete?: string
}

withDefaults(defineProps<UiInputProps>(), {
  label: '',
  type: 'text',
  placeholder: '',
  errorText: '',
  isRequired: false,
  isDisabled: false,
  autocomplete: 'off',
})

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()

function onInput(event: Event): void {
  const target = event.target as HTMLInputElement

  emit('update:modelValue', target.value)
}
</script>

<template>
  <div class="space-y-1.5">
    <label v-if="label" class="block text-xs font-medium tracking-[0.06em] text-content-secondary">
      {{ label }}
      <span v-if="isRequired" class="text-accent">*</span>
    </label>
    <input
      :type="type"
      :value="modelValue"
      :placeholder="placeholder"
      :disabled="isDisabled"
      :autocomplete="autocomplete"
      class="w-full border bg-surface-card px-3.5 py-2.5 text-sm text-content-primary placeholder:text-content-muted transition-colors focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30 disabled:bg-surface-elevated disabled:opacity-60"
      :class="errorText ? 'border-status-danger' : 'border-line-bright'"
      @input="onInput"
    />
    <p v-if="errorText" class="text-xs text-status-danger">{{ errorText }}</p>
  </div>
</template>
