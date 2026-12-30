<script setup lang="ts">
import { onMounted } from 'vue'
import { LogOut, ShieldCheck } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiTabs from '@/components/tab/UiTabs.vue'
import OrderHistoryPanel from '@/modules/order/list/OrderHistoryPanel.vue'
import MemberAddressesPanel from '../addresses/MemberAddressesPanel.vue'
import MemberCouponsPanel from '../coupons/MemberCouponsPanel.vue'
import MemberProfilePanel from '../profile/MemberProfilePanel.vue'
import { useMemberSessionAction } from '../session/useMemberSessionAction'
import { useMemberSessionStore } from '../session/useMemberSessionStore'
import MemberWishlistPanel from '../wishlist/MemberWishlistPanel.vue'
import { useMemberCenterAction } from './useMemberCenterAction'
import { useMemberCenterStore } from './useMemberCenterStore'

const { t } = useI18n()
const router = useRouter()
const memberSessionStore = useMemberSessionStore()
const memberSessionAction = useMemberSessionAction()
const memberCenterStore = useMemberCenterStore()
const memberCenterAction = useMemberCenterAction()
const { memberTabs } = memberCenterAction

memberCenterAction.bindMemberCenterTabSync()

onMounted(() => {
  void memberCenterAction.initializeMemberCenter()
})
</script>

<template>
  <div class="mx-auto max-w-[1440px]">
    <!-- Header Banner -->
    <section
      class="flex flex-col justify-between gap-4 border-b border-line bg-surface-card px-6 py-10 sm:flex-row sm:items-end lg:px-10"
    >
      <div>
        <div class="flex items-center gap-3">
          <p class="gallery-section-title text-content-muted">MEMBER CENTER</p>
          <UiBadge :tone="memberSessionStore.isAdmin ? 'accent' : 'neutral'">
            {{ memberSessionStore.isAdmin ? t('member.roleAdmin') : t('member.roleMember') }}
          </UiBadge>
        </div>
        <h1 class="mt-2 font-serif text-4xl font-normal text-content-primary">
          {{ t('member.welcome', { name: memberSessionStore.currentUser?.displayName ?? '' }) }}
        </h1>
        <p class="mt-1 text-xs text-content-muted">{{ memberSessionStore.currentUser?.email }}</p>
      </div>

      <div class="flex flex-wrap items-center gap-3">
        <UiButton
          v-if="memberSessionStore.isAdmin"
          variant="accent"
          size="sm"
          @click="router.push('/admin')"
        >
          <ShieldCheck class="h-3.5 w-3.5" />
          <span>{{ t('nav.admin') }}</span>
        </UiButton>
        <UiButton variant="secondary" size="sm" @click="memberSessionAction.logoutAndRedirect">
          <LogOut class="h-3.5 w-3.5" />
          <span>{{ t('nav.logout') }}</span>
        </UiButton>
      </div>
    </section>

    <div class="px-6 py-10 pb-20 lg:px-10 lg:py-12 lg:pb-24">
      <UiTabs
        :model-value="memberCenterStore.activeTab"
        :items="memberTabs"
        @update:model-value="memberCenterAction.selectTab"
      />

      <MemberProfilePanel v-if="memberCenterStore.activeTab === 'profile'" />
      <OrderHistoryPanel v-else-if="memberCenterStore.activeTab === 'orders'" />
      <MemberCouponsPanel v-else-if="memberCenterStore.activeTab === 'coupons'" />
      <MemberAddressesPanel v-else-if="memberCenterStore.activeTab === 'addresses'" />
      <MemberWishlistPanel v-else-if="memberCenterStore.activeTab === 'wishlist'" />
    </div>
  </div>
</template>
