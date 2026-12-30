import { httpClient } from '@/core/http/httpClient'
import type { AuthResponseDto, SessionStatusDto } from './apiTypes'

/** 會員登入請求酬載 */
export interface LoginPayload {
  email: string
  password: string
}

/** 登入與工作階段權杖 API（對應 login 能力模組） */
export const loginApi = {
  login(payload: LoginPayload): Promise<AuthResponseDto> {
    return httpClient.post<AuthResponseDto>('/auth/login', payload)
  },
  getSessionStatus(): Promise<SessionStatusDto> {
    return httpClient.get<SessionStatusDto>('/auth/session-status')
  },
  refreshSession(): Promise<AuthResponseDto> {
    return httpClient.post<AuthResponseDto>('/auth/refresh')
  },
  logout(): Promise<boolean> {
    return httpClient.post<boolean>('/auth/logout')
  },
}
