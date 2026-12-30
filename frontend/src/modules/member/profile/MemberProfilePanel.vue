<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import UiButton from '@/components/button/UiButton.vue'
import UiInput from '@/components/input/UiInput.vue'
import { useMemberProfileAction } from './useMemberProfileAction'
import { useMemberProfileStore } from './useMemberProfileStore'

const { t } = useI18n()
const memberProfileStore = useMemberProfileStore()
const memberProfileAction = useMemberProfileAction()
</script>

<template>
  <div class="mt-8 grid grid-cols-1 gap-8 lg:grid-cols-2">
    <form
      class="space-y-4 border border-line bg-surface-card p-6 lg:p-8"
      @submit.prevent="memberProfileAction.submitProfileForm"
    >
      <h2 class="gallery-section-title">{{ t('member.tabProfile') }}</h2>
      <UiInput v-model="memberProfileStore.profileForm.displayName" :label="t('auth.displayName')" is-required />
      <UiInput v-model="memberProfileStore.profileForm.phone" :label="t('auth.phone')" />
      <UiButton type="submit">{{ t('member.saveProfile') }}</UiButton>
    </form>

    <form
      class="space-y-4 border border-line bg-surface-card p-6 lg:p-8"
      @submit.prevent="memberProfileAction.submitPasswordForm"
    >
      <h2 class="gallery-section-title">{{ t('member.changePasswordTitle') }}</h2>
      <UiInput
        v-model="memberProfileStore.passwordForm.currentPassword"
        type="password"
        :label="t('member.currentPassword')"
        is-required
      />
      <UiInput
        v-model="memberProfileStore.passwordForm.newPassword"
        type="password"
        :label="t('member.newPassword')"
        is-required
      />
      <UiButton type="submit" variant="secondary">{{ t('member.updatePassword') }}</UiButton>
    </form>
  </div>
</template>
