import { httpClient } from '@/core/http/httpClient'
import type { StorefrontHomeDto } from './apiTypes'

export const storefrontApi = {
  getHome(): Promise<StorefrontHomeDto> {
    return httpClient.get<StorefrontHomeDto>('/storefront/home')
  },
}
