import { apiGet } from './client'

export type RideApp = {
  id: number
  name: string
}

export function getRideApps() {
  return apiGet<RideApp[]>('/api/ride-apps')
}