import { useI18n } from 'vue-i18n'

/**
 * 依據語系解析後端雙語欄位（zh-TW 優先，en-US 回傳英文欄位）。
 */
export function resolveLocalizedField(
  currentLocale: string,
  zhText: string,
  enText: string,
): string {
  if (currentLocale === 'en-US') {
    return enText
  }

  return zhText
}

/**
 * 元件內統一解析動態雙語欄位的 Composable，取代行內 locale === 'en-US' 判斷。
 */
export function useLocalizedField() {
  const { locale } = useI18n()

  function tField(zhText: string, enText: string): string {
    return resolveLocalizedField(locale.value, zhText, enText)
  }

  return {
    tField,
  }
}
