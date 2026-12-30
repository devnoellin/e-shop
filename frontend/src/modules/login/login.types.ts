export type { AuthResponseDto, AuthUserDto } from '@/api/apiTypes'

/** 會員登入提交酬載 */
export interface LoginPayload {
  email: string
  password: string
}

/** 會員登入頁表單狀態 */
export interface LoginFormState {
  email: string
  password: string
}
