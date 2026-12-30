import { ApiClientError } from '@/core/http/httpTypes'
import { eshopMockStore, type MockUserRecord } from './eshopMockData'
import { HTTP_STATUS, issueAuthResponse, requireUser, toPublicUserDto } from './mockHttpHelpers'

interface LoginPayload {
  email: string
  password: string
}

interface RegisterPayload {
  email: string
  displayName: string
  phone: string
  password: string
}

const WELCOME_COUPON_ID = 'cp-1'

function handleLogin(payload: LoginPayload) {
  const email = payload.email.trim().toLowerCase()
  const existingUser = eshopMockStore.users.find((candidate) => candidate.email === email)

  if (existingUser) {
    if (existingUser.password && existingUser.password !== payload.password) {
      throw new ApiClientError('INVALID_CREDENTIALS', '電子信箱或密碼不正確', HTTP_STATUS.UNAUTHORIZED)
    }
    if (!existingUser.isActive) {
      throw new ApiClientError('ACCOUNT_DISABLED', '此帳號已停用', HTTP_STATUS.FORBIDDEN)
    }

    return issueAuthResponse(existingUser)
  }

  if (!email || !payload.password.trim()) {
    throw new ApiClientError('INVALID_CREDENTIALS', '電子信箱或密碼不正確', HTTP_STATUS.UNAUTHORIZED)
  }

  const sessionUser: MockUserRecord = {
    id: `u-${Date.now()}`,
    email,
    displayName: email.split('@')[0] || '會員',
    phone: '',
    role: 'Member',
    isActive: true,
    createdAt: new Date().toISOString(),
  }

  eshopMockStore.users.unshift(sessionUser)

  return issueAuthResponse(sessionUser)
}

function handleRegister(payload: RegisterPayload) {
  const email = payload.email.trim().toLowerCase()

  if (eshopMockStore.users.some((candidate) => candidate.email === email)) {
    throw new ApiClientError('ACCOUNT_EMAIL_EXISTS', '此電子信箱已被註冊', HTTP_STATUS.CONFLICT)
  }
  const newUser: MockUserRecord = {
    id: `u-${Date.now()}`,
    email,
    displayName: payload.displayName.trim(),
    phone: payload.phone.trim(),
    role: 'Member',
    isActive: true,
    createdAt: new Date().toISOString(),
    password: payload.password,
  }

  eshopMockStore.users.unshift(newUser)
  eshopMockStore.memberCoupons.push({
    memberCouponId: `mc-${Date.now()}`,
    userId: newUser.id,
    couponId: WELCOME_COUPON_ID,
    usedAt: null,
    orderNumber: null,
  })

  return issueAuthResponse(newUser)
}

function handleRefreshSession() {
  const activeUserId = eshopMockStore.activeUserId

  if (!activeUserId) {
    throw new ApiClientError('UNAUTHORIZED', '工作階段已失效，請重新登入', HTTP_STATUS.UNAUTHORIZED)
  }

  const user = eshopMockStore.users.find((candidate) => candidate.id === activeUserId)

  if (!user || !user.isActive) {
    eshopMockStore.activeUserId = null
    throw new ApiClientError('UNAUTHORIZED', '工作階段已失效，請重新登入', HTTP_STATUS.UNAUTHORIZED)
  }

  return issueAuthResponse(user)
}

export function handleAuthRoutes(method: string, url: string, payload?: unknown): unknown {
  if (method === 'POST' && url === '/auth/login') {
    return handleLogin(payload as LoginPayload)
  }
  if (method === 'POST' && url === '/auth/register') {
    return handleRegister(payload as RegisterPayload)
  }
  if (method === 'GET' && url === '/auth/session-status') {
    return { hasSession: Boolean(eshopMockStore.activeUserId) }
  }
  if (method === 'POST' && url === '/auth/refresh') {
    return handleRefreshSession()
  }
  if (method === 'POST' && url === '/auth/logout') {
    eshopMockStore.activeUserId = null

    return true
  }
  if (method === 'GET' && url === '/auth/me') {
    return toPublicUserDto(requireUser())
  }

  return undefined
}
