import axios, { AxiosError, type AxiosRequestConfig, type AxiosResponse } from 'axios'
import { i18n } from '@/core/i18n'
import { useToast } from '@/core/toast/toastService'
import { ApiClientError, type ApiEnvelope } from './httpTypes'

const REQUEST_TIMEOUT_MS = 15_000
const HTTP_UNAUTHORIZED = 401
const HTTP_TOO_MANY_REQUESTS = 429
const HTTP_INTERNAL_SERVER_ERROR = 500
const CORRELATION_RADIX = 36
const CORRELATION_SLICE_START = 2
const CORRELATION_SLICE_END = 10

const AUTH_REFRESH_EXCLUDED_PATHS = [
  '/auth/login',
  '/auth/register',
  '/auth/refresh',
  '/auth/logout',
  '/auth/session-status',
]

interface RefreshedTokenPayload {
  accessToken: string
}

let inMemoryAccessToken: string | null = null
let refreshPromise: Promise<string | null> | null = null
let tokenRefreshedCallback: ((nextToken: string) => void) | null = null
let sessionClearedCallback: (() => void) | null = null

export function setAccessToken(token: string | null): void {
  inMemoryAccessToken = token
}

export function getAccessToken(): string | null {
  return inMemoryAccessToken
}

export function clearAccessToken(): void {
  inMemoryAccessToken = null
}

export function registerSessionLifecycleHandlers(handlers: {
  onTokenRefreshed?: (nextToken: string) => void
  onSessionCleared?: () => void
}): void {
  tokenRefreshedCallback = handlers.onTokenRefreshed ?? null
  sessionClearedCallback = handlers.onSessionCleared ?? null
}

function generateCorrelationId(): string {
  if (typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function') {
    return crypto.randomUUID()
  }

  const timestampPart = Date.now().toString(CORRELATION_RADIX)
  const randomPart = Math.random()
    .toString(CORRELATION_RADIX)
    .slice(CORRELATION_SLICE_START, CORRELATION_SLICE_END)

  return `cid-${timestampPart}-${randomPart}`
}

function isAuthRefreshExcluded(url: string): boolean {
  const normalizedPath = url.split('?')[0] ?? url

  return AUTH_REFRESH_EXCLUDED_PATHS.some((excludedPath) => normalizedPath === excludedPath)
}

const axiosInstance = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api/v1',
  timeout: REQUEST_TIMEOUT_MS,
  withCredentials: true,
  headers: { 'Content-Type': 'application/json' },
})

axiosInstance.interceptors.request.use((config) => {
  config.headers['X-Correlation-Id'] = generateCorrelationId()

  if (inMemoryAccessToken) {
    config.headers.Authorization = `Bearer ${inMemoryAccessToken}`
  }

  return config
})

async function tryRefreshAccessToken(): Promise<string | null> {
  if (!refreshPromise) {
    refreshPromise = axiosInstance
      .post<ApiEnvelope<RefreshedTokenPayload>>('/auth/refresh')
      .then((response) => {
        const tokenPayload = response.data.data

        if (!response.data.success || !tokenPayload?.accessToken) {
          clearAccessToken()
          sessionClearedCallback?.()

          return null
        }

        setAccessToken(tokenPayload.accessToken)
        tokenRefreshedCallback?.(tokenPayload.accessToken)

        return tokenPayload.accessToken
      })
      .catch(() => {
        clearAccessToken()
        sessionClearedCallback?.()

        return null
      })
      .finally(() => {
        refreshPromise = null
      })
  }

  return refreshPromise
}

function unwrapApiEnvelope<T>(response: AxiosResponse<ApiEnvelope<T>>): T {
  const envelope = response.data

  if (!envelope.success || envelope.data === null) {
    throw new ApiClientError(
      envelope.error?.code ?? 'INTERNAL_ERROR',
      envelope.error?.message ?? i18n.global.t('common.requestFailed'),
      response.status,
    )
  }

  return envelope.data
}

function toApiClientError(error: AxiosError): ApiClientError {
  const status = error.response?.status ?? 0
  const apiError = (error.response?.data as ApiEnvelope<unknown> | undefined)?.error

  return new ApiClientError(
    apiError?.code ?? 'NETWORK_ERROR',
    apiError?.message ?? error.message,
    status,
  )
}

async function handleAxiosFailure<T>(
  error: unknown,
  url: string,
  isRetry: boolean,
  retryRequest: () => Promise<T>,
): Promise<T> {
  if (error instanceof ApiClientError) {
    throw error
  }

  if (!(error instanceof AxiosError)) {
    throw new ApiClientError(
      'INTERNAL_ERROR',
      i18n.global.t('common.unknownError'),
      HTTP_INTERNAL_SERVER_ERROR,
    )
  }

  const status = error.response?.status ?? 0

  if (status === HTTP_TOO_MANY_REQUESTS) {
    useToast().error(i18n.global.t('common.rateLimited'))
  }

  if (status === HTTP_UNAUTHORIZED && !isRetry && !isAuthRefreshExcluded(url)) {
    const nextToken = await tryRefreshAccessToken()

    if (nextToken) {
      return retryRequest()
    }
  }

  throw toApiClientError(error)
}

async function executeRequest<T>(
  method: 'GET' | 'POST' | 'PUT' | 'DELETE',
  url: string,
  payload?: unknown,
  params?: Record<string, unknown>,
  extraHeaders?: Record<string, string>,
  isRetry = false,
): Promise<T> {
  if ((import.meta.env.DEV || __APP_PREVIEW_MODE__) && __APP_ENABLE_MOCK__) {
    const { handleMockRequest } = await import('@/mocks/mockHttpAdapter')

    return handleMockRequest<T>(method, url, payload, params, extraHeaders)
  }

  try {
    const config: AxiosRequestConfig = {
      method,
      url,
      data: payload,
      params,
      headers: extraHeaders,
    }
    const response = await axiosInstance.request<ApiEnvelope<T>>(config)

    return unwrapApiEnvelope(response)
  } catch (error) {
    return handleAxiosFailure(error, url, isRetry, () =>
      executeRequest<T>(method, url, payload, params, extraHeaders, true),
    )
  }
}

export const httpClient = {
  get<T>(url: string, params?: Record<string, unknown>): Promise<T> {
    return executeRequest<T>('GET', url, undefined, params)
  },
  post<T>(url: string, body?: unknown, headers?: Record<string, string>): Promise<T> {
    return executeRequest<T>('POST', url, body, undefined, headers)
  },
  put<T>(url: string, body?: unknown): Promise<T> {
    return executeRequest<T>('PUT', url, body)
  },
  delete<T>(url: string, params?: Record<string, unknown>): Promise<T> {
    return executeRequest<T>('DELETE', url, undefined, params)
  },
}
