<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import { useLoginAction } from './useLoginAction'
import { useLoginStore } from './useLoginStore'

const { t } = useI18n()
const loginStore = useLoginStore()
const loginAction = useLoginAction()
</script>

<template>
  <div class="mx-auto max-w-md px-6 py-16 md:py-24">
    <div class="border border-line bg-surface-card p-8 md:p-10">
      <p class="gallery-section-title text-content-muted">E-SHOP AUTH</p>
      <h1 class="mt-2 font-serif text-3xl text-content-primary">{{ t('auth.loginTitle') }}</h1>
      <p class="mt-2 text-sm leading-relaxed text-content-secondary">
        {{ t('auth.loginSubtitle') }}
      </p>

      <form class="mt-8 space-y-5" @submit.prevent="loginAction.submitLoginForm">
        <UiInput
          v-model="loginStore.form.email"
          type="email"
          :label="t('auth.email')"
          :placeholder="t('auth.emailPlaceholder')"
          autocomplete="email"
          is-required
        />
        <UiInput
          v-model="loginStore.form.password"
          type="password"
          :label="t('auth.password')"
          :placeholder="t('auth.passwordPlaceholder')"
          autocomplete="current-password"
          is-required
        />

        <p v-if="loginStore.errorMessage" class="text-xs text-status-danger">
          {{ loginStore.errorMessage }}
        </p>

        <UiButton type="submit" size="lg" is-block :is-loading="loginStore.isSubmitting">
          {{ t('auth.submitLogin') }}
        </UiButton>
      </form>

      <div v-if="loginAction.isPreviewMode" class="mt-6 border-t border-line pt-6">
        <p class="text-center text-[11px] font-medium tracking-[0.12em] text-content-muted">
          {{ t('auth.previewSectionLabel') }}
        </p>
        <div class="mt-3 grid grid-cols-2 gap-3">
          <UiButton
            variant="secondary"
            size="md"
            is-block
            :is-disabled="loginStore.isSubmitting"
            @click="loginAction.signInPreviewRole('member')"
          >
            {{ t('auth.previewMember') }}
          </UiButton>
          <UiButton
            variant="secondary"
            size="md"
            is-block
            :is-disabled="loginStore.isSubmitting"
            @click="loginAction.signInPreviewRole('admin')"
          >
            {{ t('auth.previewAdmin') }}
          </UiButton>
        </div>
      </div>

      <div class="mt-8 border-t border-line pt-6 text-center text-xs text-content-secondary">
        <span>{{ t('auth.noAccount') }}</span>
        <RouterLink
          to="/register"
          class="ml-2 font-medium text-content-primary underline underline-offset-4 hover:text-accent"
        >
          {{ t('auth.goRegister') }}
        </RouterLink>
      </div>
    </div>
  </div>
</template>
