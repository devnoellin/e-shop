export type { AdminContentBundleDto, HeroBannerDto, MarqueeDto } from '@/api/apiTypes'

/** 後台公告跑馬燈表單狀態 */
export interface MarqueeFormState {
  textZh: string
  textEn: string
  linkUrl: string
}

/** 後台首頁主視覺輪播表單狀態 */
export interface BannerFormState {
  titleZh: string
  titleEn: string
  subtitleZh: string
  imageUrl: string
}
