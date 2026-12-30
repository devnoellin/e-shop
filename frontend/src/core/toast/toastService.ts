import { ref } from 'vue'

export interface ToastMessage {
  id: number
  tone: 'success' | 'error' | 'info'
  message: string
}

const DEFAULT_TOAST_DURATION_MS = 3200
const ERROR_TOAST_DURATION_MS = 4200

const toasts = ref<ToastMessage[]>([])
let nextToastId = 1

function pushToast(
  tone: ToastMessage['tone'],
  message: string,
  durationMs = DEFAULT_TOAST_DURATION_MS,
): void {
  const id = nextToastId++

  toasts.value.push({ id, tone, message })
  window.setTimeout(() => {
    removeToast(id)
  }, durationMs)
}

function removeToast(id: number): void {
  toasts.value = toasts.value.filter((item) => item.id !== id)
}

export function useToast() {
  return {
    toasts,
    dismiss: removeToast,
    removeToast,
    success: (message: string) => pushToast('success', message),
    error: (message: string) => pushToast('error', message, ERROR_TOAST_DURATION_MS),
    info: (message: string, durationMs?: number) => pushToast('info', message, durationMs),
  }
}
