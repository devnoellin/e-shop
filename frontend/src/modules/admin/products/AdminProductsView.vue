<script setup lang="ts">
import { onMounted } from 'vue'
import { Pencil, Plus } from 'lucide-vue-next'
import { useI18n } from 'vue-i18n'
import UiBadge from '@/components/badge/UiBadge.vue'
import UiButton from '@/components/button/UiButton.vue'
import UiModal from '@/components/dialog/UiModal.vue'
import UiInput from '@/components/input/UiInput.vue'
import UiTable from '@/components/table/UiTable.vue'
import { useLocalizedField } from '@/core/i18n/localize'
import { formatCurrency } from '@/core/utils/format'
import { useAdminProductsAction } from './useAdminProductsAction'
import { useAdminProductsStore } from './useAdminProductsStore'

const { t } = useI18n()
const { tField } = useLocalizedField()
const adminProductsStore = useAdminProductsStore()
const adminProductsAction = useAdminProductsAction()
const { productColumns } = adminProductsAction

onMounted(() => {
  void adminProductsAction.loadProducts()
})
</script>

<template>
  <div class="space-y-6">
    <div class="flex items-center justify-between">
      <h1 class="font-serif text-3xl text-content-primary">{{ t('admin.navProducts') }}</h1>
      <UiButton size="sm" @click="adminProductsAction.openProductCreateModal">
        <Plus class="h-3.5 w-3.5" />
        <span>{{ t('admin.createProduct') }}</span>
      </UiButton>
    </div>

    <UiTable
      :columns="productColumns"
      :rows="adminProductsStore.products"
      row-key="id"
      :is-loading="adminProductsStore.isLoading"
    >
      <template #cell-nameZh="{ row }">
        <div class="flex items-center gap-3">
          <img
            :src="row.imageUrl"
            :alt="tField(row.nameZh, row.nameEn)"
            loading="lazy"
            decoding="async"
            class="h-11 w-9 bg-surface-elevated object-cover"
          />
          <div>
            <p class="text-sm font-medium text-content-primary">
              {{ row.nameZh }}
            </p>
            <p class="text-xs text-content-muted">{{ row.nameEn }}</p>
          </div>
        </div>
      </template>
      <template #cell-basePrice="{ row }">
        <span class="numeric">{{ formatCurrency(row.basePrice) }}</span>
      </template>
      <template #cell-totalStock="{ row }">
        <span class="numeric font-medium">{{ row.totalStock }}</span>
      </template>
      <template #cell-isPublished="{ row }">
        <UiBadge :tone="row.isPublished ? 'success' : 'neutral'">
          {{ row.isPublished ? t('admin.published') : t('admin.unpublished') }}
        </UiBadge>
      </template>
      <template #cell-actions="{ row }">
        <div class="flex justify-end gap-2">
          <UiButton
            size="sm"
            variant="secondary"
            @click="adminProductsAction.openProductEditModal(row)"
          >
            <Pencil class="h-3 w-3" />
            <span>{{ t('common.edit') }}</span>
          </UiButton>
          <UiButton
            size="sm"
            variant="secondary"
            @click="adminProductsAction.toggleProductPublish(row)"
          >
            {{ t('admin.toggleStatus') }}
          </UiButton>
        </div>
      </template>
    </UiTable>

    <!-- Create Product Modal -->
    <UiModal
      :is-open="adminProductsStore.isProductCreateModalOpen"
      :title="t('admin.createProduct')"
      @close="adminProductsAction.closeProductCreateModal"
    >
      <form class="space-y-4" @submit.prevent="adminProductsAction.submitCreateProduct">
        <UiInput v-model="adminProductsStore.productCreateForm.nameZh" :label="t('admin.productName')" is-required />
        <UiInput v-model="adminProductsStore.productCreateForm.nameEn" :label="t('admin.productNameEn')" is-required />
        <div class="grid grid-cols-2 gap-3">
          <UiInput
            v-model="adminProductsStore.productCreateForm.slug"
            :label="t('admin.productSlug')"
            :placeholder="t('admin.productSlugPlaceholder')"
            is-required
          />
          <UiInput
            v-model="adminProductsStore.productCreateForm.sku"
            :label="t('admin.productSku')"
            :placeholder="t('admin.productSkuPlaceholder')"
            is-required
          />
        </div>
        <div class="grid grid-cols-2 gap-3">
          <UiInput
            v-model="adminProductsStore.productCreateForm.basePrice"
            type="number"
            :label="t('admin.productPrice')"
            is-required
          />
          <UiInput
            v-model="adminProductsStore.productCreateForm.initialStock"
            type="number"
            :label="t('admin.productStock')"
            is-required
          />
        </div>
        <div class="flex justify-end gap-2 pt-2">
          <UiButton variant="secondary" @click="adminProductsAction.closeProductCreateModal">
            {{ t('admin.cancel') }}
          </UiButton>
          <UiButton type="submit">{{ t('admin.save') }}</UiButton>
        </div>
      </form>
    </UiModal>

    <!-- Edit Product & Per-SKU Stock Modal -->
    <UiModal
      :is-open="Boolean(adminProductsStore.editingProduct)"
      :title="t('admin.editProduct')"
      @close="adminProductsAction.closeProductEditModal"
    >
      <form v-if="adminProductsStore.editingProduct" class="space-y-4" @submit.prevent="adminProductsAction.submitProductEdit">
        <UiInput v-model="adminProductsStore.productEditDraft.nameZh" :label="t('admin.productName')" is-required />
        <UiInput v-model="adminProductsStore.productEditDraft.nameEn" :label="t('admin.productNameEn')" is-required />
        <UiInput
          v-model="adminProductsStore.productEditDraft.basePrice"
          type="number"
          :label="t('admin.productPrice')"
          is-required
        />

        <div class="flex items-center gap-6 pt-1 text-xs">
          <label class="inline-flex cursor-pointer items-center gap-2">
            <input v-model="adminProductsStore.productEditDraft.isPublished" type="checkbox" class="accent-brand" />
            <span>{{ t('admin.published') }}</span>
          </label>
          <label class="inline-flex cursor-pointer items-center gap-2">
            <input v-model="adminProductsStore.productEditDraft.isFeatured" type="checkbox" class="accent-brand" />
            <span>{{ t('admin.productFeatured') }}</span>
          </label>
        </div>

        <div class="space-y-2.5 border-t border-line pt-4">
          <p class="gallery-section-title text-content-secondary">{{ t('admin.productSkuStock') }}</p>
          <div
            v-for="variant in adminProductsStore.editingProduct.variants"
            :key="variant.id"
            class="flex items-center justify-between gap-4 border border-line bg-surface-base px-3.5 py-2.5 text-xs"
          >
            <div>
              <p class="font-medium text-content-primary">
                {{ tField(variant.labelZh, variant.labelEn) }}
              </p>
              <p class="numeric text-[11px] text-content-muted">{{ variant.sku }}</p>
            </div>
            <input
              v-model="adminProductsStore.productEditDraft.variantStockDraft[variant.id]"
              type="number"
              min="0"
              class="numeric w-24 border border-line-bright bg-surface-card px-2.5 py-1.5 text-right text-xs focus:border-brand focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-brand/30"
            />
          </div>
        </div>

        <div class="flex justify-end gap-2 pt-2">
          <UiButton variant="secondary" @click="adminProductsAction.closeProductEditModal">
            {{ t('admin.cancel') }}
          </UiButton>
          <UiButton type="submit">{{ t('admin.save') }}</UiButton>
        </div>
      </form>
    </UiModal>
  </div>
</template>
