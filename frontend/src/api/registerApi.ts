import { httpClient } from '@/core/http/httpClient'
import type { AuthResponseDto } from './apiTypes'

/** 會員註冊請求酬載 */
export interface RegisterPayload {
  email: string
  displayName: string
  phone: string
  password: string
}

/** 會員註冊 API（對應 register 能力模組） */
export const registerApi = {
  register(payload: RegisterPayload): Promise<AuthResponseDto> {
    return httpClient.post<AuthResponseDto>('/auth/register', payload)
  },
}
