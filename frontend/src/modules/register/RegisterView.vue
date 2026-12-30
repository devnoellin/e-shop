<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import { useRegisterAction } from './useRegisterAction'
import { useRegisterStore } from './useRegisterStore'

const { t } = useI18n()
const registerStore = useRegisterStore()
const registerAction = useRegisterAction()
</script>

<template>
  <div class="mx-auto max-w-md px-6 py-16 md:py-20">
    <div class="border border-line bg-surface-card p-8 md:p-10">
      <p class="gallery-section-title text-accent">WELCOME GIFT</p>
      <h1 class="mt-2 font-serif text-3xl text-content-primary">{{ t('auth.registerTitle') }}</h1>
      <p class="mt-2 text-sm leading-relaxed text-content-secondary">
        {{ t('auth.registerSubtitle') }}
      </p>

      <form class="mt-8 space-y-4" @submit.prevent="registerAction.submitRegisterForm">
        <UiInput
          v-model="registerStore.form.displayName"
          :label="t('auth.displayName')"
          :placeholder="t('auth.displayNamePlaceholder')"
          is-required
        />
        <UiInput
          v-model="registerStore.form.email"
          type="email"
          :label="t('auth.email')"
          :placeholder="t('auth.emailPlaceholder')"
          autocomplete="email"
          is-required
        />
        <UiInput
          v-model="registerStore.form.phone"
          :label="t('auth.phone')"
          :placeholder="t('auth.phonePlaceholder')"
          is-required
        />
        <UiInput
          v-model="registerStore.form.password"
          type="password"
          :label="t('auth.password')"
          :placeholder="t('auth.passwordPlaceholder')"
          autocomplete="new-password"
          is-required
        />
        <UiInput
          v-model="registerStore.form.confirmPassword"
          type="password"
          :label="t('auth.confirmPassword')"
          :placeholder="t('auth.passwordPlaceholder')"
          autocomplete="new-password"
          is-required
        />

        <p v-if="registerStore.displayError" class="text-xs text-status-danger">
          {{ registerStore.displayError }}
        </p>

        <UiButton type="submit" size="lg" is-block :is-loading="registerStore.isSubmitting">
          {{ t('auth.submitRegister') }}
        </UiButton>
      </form>

      <div class="mt-8 border-t border-line pt-6 text-center text-xs text-content-secondary">
        <span>{{ t('auth.hasAccount') }}</span>
        <RouterLink
          to="/login"
          class="ml-2 font-medium text-content-primary underline underline-offset-4 hover:text-accent"
        >
          {{ t('auth.goLogin') }}
        </RouterLink>
      </div>
    </div>
  </div>
</template>
