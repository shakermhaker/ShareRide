import { apiPost } from './client'

export function requestCode(email: string) {
  return apiPost('/api/auth/request-code', { email })
}