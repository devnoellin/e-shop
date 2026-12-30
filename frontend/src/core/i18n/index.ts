import { createI18n } from 'vue-i18n'
import { DEFAULT_LOCALE, LOCALE_STORAGE_KEY } from '@/core/config/appConfig'
import zhTW from './locales/zh-TW'
import enUS from './locales/en-US'

export type SupportedLocale = 'zh-TW' | 'en-US'

function resolveInitialLocale(): SupportedLocale {
  if (typeof localStorage === 'undefined') {
    return DEFAULT_LOCALE
  }
  const stored = localStorage.getItem(LOCALE_STORAGE_KEY)

  if (stored === 'zh-TW' || stored === 'en-US') {
    return stored
  }

  return DEFAULT_LOCALE
}

export const i18n = createI18n({
  legacy: false,
  locale: resolveInitialLocale(),
  fallbackLocale: 'zh-TW',
  messages: {
    'zh-TW': zhTW,
    'en-US': enUS,
  },
})

export function getNextLocale(currentLocale: string): SupportedLocale {
  if (currentLocale === 'zh-TW') {
    return 'en-US'
  }

  return 'zh-TW'
}

export function setAppLocale(locale: SupportedLocale): void {
  i18n.global.locale.value = locale
  localStorage.setItem(LOCALE_STORAGE_KEY, locale)
  document.documentElement.lang = locale
}

export { resolveLocalizedField, useLocalizedField } from './localize'
