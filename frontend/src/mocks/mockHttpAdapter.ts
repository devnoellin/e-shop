import { ApiClientError } from '@/core/http/httpTypes'
import { handleAdminRoutes } from './mockAdminHandlers'
import { handleAuthRoutes } from './mockAuthHandlers'
import { handleCartOrderRoutes } from './mockCartOrderHandlers'
import { handleCatalogRoutes } from './mockCatalogHandlers'
import { HTTP_STATUS, MOCK_LATENCY_MS } from './mockHttpHelpers'
import { handleMemberRoutes } from './mockMemberHandlers'

export async function handleMockRequest<T>(
  method: string,
  url: string,
  payload?: unknown,
  params?: Record<string, unknown>,
  extraHeaders?: Record<string, string>,
): Promise<T> {
  void extraHeaders
  await new Promise((resolve) => setTimeout(resolve, MOCK_LATENCY_MS))

  const handlers = [
    () => handleAuthRoutes(method, url, payload),
    () => handleCatalogRoutes(method, url, params),
    () => handleCartOrderRoutes(method, url, payload),
    () => handleMemberRoutes(method, url, payload),
    () => handleAdminRoutes(method, url, payload),
  ]

  for (const runHandler of handlers) {
    const result = runHandler()

    if (result !== undefined) {
      return result as T
    }
  }

  throw new ApiClientError('NOT_FOUND', `未定義的端點：${method} ${url}`, HTTP_STATUS.NOT_FOUND)
}
