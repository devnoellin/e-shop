import { reactive, ref } from 'vue'
import { defineStore } from 'pinia'
import type { AdminContentBundleDto, BannerFormState, MarqueeFormState } from './adminContent.types'

const DEFAULT_BANNER_IMAGE = '/images/hero/kv-morning-oak.jpg'

/**
 * 後台首頁內容管理（跑馬燈與輪播圖）純狀態 Store（零函式、零副作用）。
 */
export const useAdminContentStore = defineStore('adminContent', () => {
  const content = ref<AdminContentBundleDto>({ marquees: [], banners: [] })
  const isLoading = ref(false)
  const marqueeForm = reactive<MarqueeFormState>({ textZh: '', textEn: '', linkUrl: '/offers' })
  const bannerForm = reactive<BannerFormState>({
    titleZh: '',
    titleEn: '',
    subtitleZh: '',
    imageUrl: DEFAULT_BANNER_IMAGE,
  })

  return {
    content,
    isLoading,
    marqueeForm,
    bannerForm,
  }
})
