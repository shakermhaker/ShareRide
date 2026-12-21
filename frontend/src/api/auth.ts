import {apiGet ,apiPost } from './client'

export type CurrentUser = {
  userId: string
}

export function requestCode(email: string) {
  return apiPost('/api/auth/request-code', { email })
}

export function verifyCode(email: string, code: string) {
  return apiPost('/api/auth/verify-code', { email, code })
}

export function getCurrentUser() {
  return apiGet<CurrentUser>('/api/auth/me')
}

export function logout() {
  return apiPost('/api/auth/logout')
}

export type Language = 'Tr' | 'En'

export type RegisterUserInput = {
  firstName: string
  lastName: string
  email: string
  phoneNumber: string
  preferredLanguage: Language
  acceptTerms: boolean
}

export function registerUser(input: RegisterUserInput) {
  return apiPost('/api/auth/register', input)
}