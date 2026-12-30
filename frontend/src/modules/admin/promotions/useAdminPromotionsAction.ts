import { computed } from 'vue'
import { adminApi, type AdminCreateCouponPayload } from '@/api'
import type { UiTableColumn } from '@/components/table/UiTable.vue'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import type { CouponDto } from './adminPromotions.types'
import { buildCreateCouponPayload } from './adminPromotionsFormBuilders'
import { useAdminPromotionsStore } from './useAdminPromotionsStore'

type AdminPromotionsStoreInstance = ReturnType<typeof useAdminPromotionsStore>
type ToastInstance = ReturnType<typeof useToast>

function notifyAdminPromotionsError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('admin.actionFailed')

  toast.error(message)
}

function createAdminCouponApiActions(
  promotionsStore: AdminPromotionsStoreInstance,
  toast: ToastInstance,
) {
  async function loadCoupons(): Promise<void> {
    promotionsStore.isLoading = true

    try {
      promotionsStore.coupons = await adminApi.getCoupons()
    } catch (error) {
      notifyAdminPromotionsError(toast, error)
    } finally {
      promotionsStore.isLoading = false
    }
  }

  async function createCoupon(payload: AdminCreateCouponPayload): Promise<boolean> {
    try {
      await adminApi.createCoupon(payload)
      await loadCoupons()
      toast.success(i18n.global.t('admin.savedSuccess'))

      return true
    } catch (error) {
      notifyAdminPromotionsError(toast, error)

      return false
    }
  }

  async function toggleCoupon(
    id: string,
    titleZh: string,
    titleEn: string,
    isActive: boolean,
    totalLimit: number,
  ): Promise<void> {
    try {
      await adminApi.updateCoupon(id, { titleZh, titleEn, isActive, totalLimit })
      await loadCoupons()
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminPromotionsError(toast, error)
    }
  }

  return { loadCoupons, createCoupon, toggleCoupon }
}

function createAdminCouponUiActions(
  promotionsStore: AdminPromotionsStoreInstance,
  couponApiActions: ReturnType<typeof createAdminCouponApiActions>,
) {
  function openCouponCreateModal(): void {
    promotionsStore.isCouponCreateModalOpen = true
  }

  function closeCouponCreateModal(): void {
    promotionsStore.isCouponCreateModalOpen = false
  }

  function openCouponEditModal(coupon: CouponDto): void {
    promotionsStore.editingCoupon = coupon
    promotionsStore.couponEditDraft.titleZh = coupon.titleZh
    promotionsStore.couponEditDraft.titleEn = coupon.titleEn
    promotionsStore.couponEditDraft.totalLimit = String(coupon.totalLimit)
    promotionsStore.couponEditDraft.isActive = coupon.isActive
  }

  function closeCouponEditModal(): void {
    promotionsStore.editingCoupon = null
  }

  async function submitCreateCoupon(): Promise<void> {
    const isOk = await couponApiActions.createCoupon(
      buildCreateCouponPayload(promotionsStore.couponCreateForm),
    )

    if (isOk) {
      promotionsStore.isCouponCreateModalOpen = false
      promotionsStore.couponCreateForm.code = ''
      promotionsStore.couponCreateForm.titleZh = ''
      promotionsStore.couponCreateForm.titleEn = ''
    }
  }

  async function submitCouponEdit(): Promise<void> {
    const target = promotionsStore.editingCoupon

    if (!target) {
      return
    }
    const draft = promotionsStore.couponEditDraft

    await couponApiActions.toggleCoupon(
      target.id,
      draft.titleZh,
      draft.titleEn,
      draft.isActive,
      Number(draft.totalLimit) || target.totalLimit,
    )
    promotionsStore.editingCoupon = null
  }

  function toggleCouponActive(coupon: CouponDto): void {
    void couponApiActions.toggleCoupon(
      coupon.id,
      coupon.titleZh,
      coupon.titleEn,
      !coupon.isActive,
      coupon.totalLimit,
    )
  }

  return {
    openCouponCreateModal,
    closeCouponCreateModal,
    openCouponEditModal,
    closeCouponEditModal,
    submitCreateCoupon,
    submitCouponEdit,
    toggleCouponActive,
  }
}

export function useAdminPromotionsAction() {
  const promotionsStore = useAdminPromotionsStore()
  const toast = useToast()

  const promotionColumns = computed<UiTableColumn[]>(() => [
    { key: 'code', label: i18n.global.t('admin.couponCode') },
    { key: 'titleZh', label: i18n.global.t('admin.couponTitle') },
    { key: 'rule', label: i18n.global.t('admin.couponRule') },
    { key: 'usage', label: i18n.global.t('admin.couponUsage'), align: 'right' },
    { key: 'isActive', label: i18n.global.t('admin.memberStatus') },
    { key: 'actions', label: i18n.global.t('member.orderAction'), align: 'right' },
  ])

  const couponApiActions = createAdminCouponApiActions(promotionsStore, toast)

  return {
    promotionColumns,
    ...couponApiActions,
    ...createAdminCouponUiActions(promotionsStore, couponApiActions),
  }
}
