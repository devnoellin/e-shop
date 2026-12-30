import {
  adminApi,
  type AdminUpsertBannerPayload,
  type AdminUpsertMarqueePayload,
} from '@/api'
import { ApiClientError } from '@/core/http/httpTypes'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { useStorefrontAction } from '@/modules/storefront/home/useStorefrontAction'
import type { BannerFormState, MarqueeFormState } from './adminContent.types'
import { useAdminContentStore } from './useAdminContentStore'

type AdminContentStoreInstance = ReturnType<typeof useAdminContentStore>
type StorefrontActionInstance = ReturnType<typeof useStorefrontAction>
type ToastInstance = ReturnType<typeof useToast>

function notifyAdminContentError(toast: ToastInstance, error: unknown): void {
  const message =
    error instanceof ApiClientError ? error.message : i18n.global.t('admin.actionFailed')

  toast.error(message)
}

function buildCreateMarqueePayload(
  form: MarqueeFormState,
  currentCount: number,
): AdminUpsertMarqueePayload {
  return {
    textZh: form.textZh,
    textEn: form.textEn || form.textZh,
    linkUrl: form.linkUrl || '/offers',
    sortOrder: currentCount + 1,
    isActive: true,
  }
}

function buildCreateBannerPayload(
  form: BannerFormState,
  currentCount: number,
): AdminUpsertBannerPayload {
  return {
    titleZh: form.titleZh,
    titleEn: form.titleEn || form.titleZh,
    subtitleZh: form.subtitleZh || i18n.global.t('admin.defaultBannerSubtitleZh'),
    subtitleEn: form.subtitleZh || i18n.global.t('admin.defaultBannerSubtitleEn'),
    ctaLabelZh: i18n.global.t('admin.defaultBannerCtaZh'),
    ctaLabelEn: i18n.global.t('admin.defaultBannerCtaEn'),
    ctaLink: '/shop',
    imageUrl: form.imageUrl,
    sortOrder: currentCount + 1,
    isActive: true,
  }
}

function createBannerActions(
  contentStore: AdminContentStoreInstance,
  storefrontAction: StorefrontActionInstance,
  toast: ToastInstance,
  loadContent: () => Promise<void>,
) {
  async function createBanner(payload: AdminUpsertBannerPayload): Promise<boolean> {
    try {
      await adminApi.createBanner(payload)
      await Promise.all([loadContent(), storefrontAction.loadHome(true)])
      toast.success(i18n.global.t('admin.savedSuccess'))

      return true
    } catch (error) {
      notifyAdminContentError(toast, error)

      return false
    }
  }

  async function submitCreateBanner(): Promise<void> {
    if (!contentStore.bannerForm.titleZh.trim()) {
      return
    }
    const isOk = await createBanner(
      buildCreateBannerPayload(contentStore.bannerForm, contentStore.content.banners.length),
    )

    if (isOk) {
      contentStore.bannerForm.titleZh = ''
      contentStore.bannerForm.titleEn = ''
      contentStore.bannerForm.subtitleZh = ''
    }
  }

  async function deleteBanner(id: string): Promise<void> {
    try {
      await adminApi.deleteBanner(id)
      await Promise.all([loadContent(), storefrontAction.loadHome(true)])
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminContentError(toast, error)
    }
  }

  return { createBanner, submitCreateBanner, deleteBanner }
}

export function useAdminContentAction() {
  const contentStore = useAdminContentStore()
  const storefrontAction = useStorefrontAction()
  const toast = useToast()

  async function loadContent(): Promise<void> {
    contentStore.isLoading = true

    try {
      contentStore.content = await adminApi.getContent()
    } catch (error) {
      notifyAdminContentError(toast, error)
    } finally {
      contentStore.isLoading = false
    }
  }

  async function createMarquee(payload: AdminUpsertMarqueePayload): Promise<boolean> {
    try {
      await adminApi.createMarquee(payload)
      await Promise.all([loadContent(), storefrontAction.loadHome(true)])
      toast.success(i18n.global.t('admin.savedSuccess'))

      return true
    } catch (error) {
      notifyAdminContentError(toast, error)

      return false
    }
  }

  async function submitCreateMarquee(): Promise<void> {
    if (!contentStore.marqueeForm.textZh.trim()) {
      return
    }
    const isOk = await createMarquee(
      buildCreateMarqueePayload(contentStore.marqueeForm, contentStore.content.marquees.length),
    )

    if (isOk) {
      contentStore.marqueeForm.textZh = ''
      contentStore.marqueeForm.textEn = ''
    }
  }

  async function deleteMarquee(id: string): Promise<void> {
    try {
      await adminApi.deleteMarquee(id)
      await Promise.all([loadContent(), storefrontAction.loadHome(true)])
      toast.success(i18n.global.t('admin.savedSuccess'))
    } catch (error) {
      notifyAdminContentError(toast, error)
    }
  }

  return {
    loadContent,
    createMarquee,
    submitCreateMarquee,
    deleteMarquee,
    ...createBannerActions(contentStore, storefrontAction, toast, loadContent),
  }
}
