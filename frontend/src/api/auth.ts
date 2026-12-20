import { apiPost } from './client'

export function requestCode(email: string) {
  return apiPost('/api/auth/request-code', { email })
}

export function verifyCode(email: string, code: string) {
  return apiPost('/api/auth/verify-code', { email, code })
}