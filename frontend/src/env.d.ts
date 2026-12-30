/// <reference types="vite/client" />

declare const __APP_ENABLE_MOCK__: boolean
declare const __APP_PREVIEW_MODE__: boolean

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string
  readonly VITE_HUB_URL: string
  readonly VITE_USE_MOCK?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
