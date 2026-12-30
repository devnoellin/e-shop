<script setup lang="ts">
import { onMounted } from 'vue'
import { Pencil, Plus } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiModal from '@/components/dialog/UiModal.vue'
import UiInput from '@/components/input/UiInput.vue'
import UiTable from '@/components/table/UiTable.vue'
import { formatCouponRuleSummary } from './adminPromotionsFormatters'
import { useAdminPromotionsAction } from './useAdminPromotionsAction'
import { useAdminPromotionsStore } from './useAdminPromotionsStore'

const { t } = useI18n()
const adminPromotionsStore = useAdminPromotionsStore()
const adminPromotionsAction = useAdminPromotionsAction()
const { promotionColumns } = adminPromotionsAction

onMounted(() => {
  void adminPromotionsAction.loadCoupons()
})
</script>

<template>
  <div class="space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="font-serif text-3xl text-content-primary">{{ t('admin.navPromotions') }}</h1>
      <UiButton size="sm" @click="adminPromotionsAction.openCouponCreateModal">
        <Plus class="h-3.5 w-3.5" />
        <span>{{ t('admin.createCoupon') }}</span>
      </UiButton>
    </div>

    <UiTable
      :columns="promotionColumns"
      :rows="adminPromotionsStore.coupons"
      row-key="id"
      :is-loading="adminPromotionsStore.isLoading"
    >
      <template #cell-code="{ row }">
        <span class="numeric font-medium text-accent">{{ row.code }}</span>
      </template>
      <template #cell-rule="{ row }">
        <span class="numeric text-xs text-content-secondary">
          {{ formatCouponRuleSummary(row, t) }}
        </span>
      </template>
      <template #cell-usage="{ row }">
        <span class="numeric text-xs">
          {{ row.claimedCount }} / {{ row.totalLimit }}
        </span>
      </template>
      <template #cell-isActive="{ row }">
        <UiBadge :tone="row.isActive ? 'success' : 'neutral'">
          {{ row.isActive ? t('admin.statusActive') : t('admin.statusInactive') }}
        </UiBadge>
      </template>
      <template #cell-actions="{ row }">
        <div class="flex justify-end gap-2">
          <UiButton
            size="sm"
            variant="secondary"
            @click="adminPromotionsAction.openCouponEditModal(row)"
          >
            <Pencil class="h-3 w-3" />
            <span>{{ t('common.edit') }}</span>
          </UiButton>
          <UiButton
            size="sm"
            variant="secondary"
            @click="adminPromotionsAction.toggleCouponActive(row)"
          >
            {{ t('admin.toggleStatus') }}
          </UiButton>
        </div>
      </template>
    </UiTable>

    <UiModal
      :is-open="adminPromotionsStore.isCouponCreateModalOpen"
      :title="t('admin.createCoupon')"
      @close="adminPromotionsAction.closeCouponCreateModal"
    >
      <form class="space-y-4" @submit.prevent="adminPromotionsAction.submitCreateCoupon">
        <UiInput
          v-model="adminPromotionsStore.couponCreateForm.code"
          :label="t('admin.couponCode')"
          placeholder="AUTUMN150"
          is-required
        />
        <UiInput v-model="adminPromotionsStore.couponCreateForm.titleZh" :label="t('admin.couponTitle')" is-required />
        <UiInput v-model="adminPromotionsStore.couponCreateForm.titleEn" :label="t('admin.couponTitleEn')" />
        <div class="space-y-1.5">
          <label class="block text-xs font-medium text-content-secondary">
            {{ t('admin.couponDiscountType') }}
          </label>
          <select
            v-model="adminPromotionsStore.couponCreateForm.discountType"
            class="w-full border border-line-bright bg-surface-card px-3 py-2 text-sm focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
          >
            <option value="FixedAmount">{{ t('promotion.typeFixed') }}</option>
            <option value="Percentage">{{ t('promotion.typePercent') }}</option>
            <option value="FreeShipping">{{ t('promotion.typeShipping') }}</option>
          </select>
        </div>
        <div class="grid grid-cols-3 gap-3">
          <UiInput v-model="adminPromotionsStore.couponCreateForm.discountValue" type="number" :label="t('admin.couponValue')" />
          <UiInput v-model="adminPromotionsStore.couponCreateForm.minOrderAmount" type="number" :label="t('admin.couponMinSpend')" />
          <UiInput v-model="adminPromotionsStore.couponCreateForm.totalLimit" type="number" :label="t('admin.couponLimit')" />
        </div>
        <div class="flex justify-end gap-2 pt-2">
          <UiButton variant="secondary" @click="adminPromotionsAction.closeCouponCreateModal">
            {{ t('admin.cancel') }}
          </UiButton>
          <UiButton type="submit">{{ t('admin.save') }}</UiButton>
        </div>
      </form>
    </UiModal>

    <UiModal
      :is-open="Boolean(adminPromotionsStore.editingCoupon)"
      :title="t('admin.editCoupon')"
      @close="adminPromotionsAction.closeCouponEditModal"
    >
      <form v-if="adminPromotionsStore.editingCoupon" class="space-y-4" @submit.prevent="adminPromotionsAction.submitCouponEdit">
        <UiInput v-model="adminPromotionsStore.couponEditDraft.titleZh" :label="t('admin.couponTitle')" is-required />
        <UiInput v-model="adminPromotionsStore.couponEditDraft.titleEn" :label="t('admin.couponTitleEn')" />
        <UiInput
          v-model="adminPromotionsStore.couponEditDraft.totalLimit"
          type="number"
          :label="t('admin.couponTotalLimit')"
          is-required
        />
        <label class="inline-flex cursor-pointer items-center gap-2 text-xs">
          <input v-model="adminPromotionsStore.couponEditDraft.isActive" type="checkbox" class="accent-brand" />
          <span>{{ t('admin.statusActive') }}</span>
        </label>
        <div class="flex justify-end gap-2 pt-2">
          <UiButton variant="secondary" @click="adminPromotionsAction.closeCouponEditModal">
            {{ t('admin.cancel') }}
          </UiButton>
          <UiButton type="submit">{{ t('admin.save') }}</UiButton>
        </div>
      </form>
    </UiModal>
  </div>
</template>
