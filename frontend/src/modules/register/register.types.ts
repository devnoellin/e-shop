export type { AuthResponseDto, AuthUserDto } from '@/api/apiTypes'

/** 會員註冊提交酬載 */
export interface RegisterPayload {
  email: string
  displayName: string
  phone: string
  password: string
}

/** 會員註冊頁表單狀態 */
export interface RegisterFormState {
  displayName: string
  email: string
  phone: string
  password: string
  confirmPassword: string
}
