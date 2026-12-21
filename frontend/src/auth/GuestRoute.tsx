import { Navigate, Outlet } from 'react-router'
import { useAuth } from './AuthContext'

function GuestRoute() {
  const { session } = useAuth()

  if (session.status === 'loading') return null
  if (session.status === 'authenticated') return <Navigate to="/" replace />
  return <Outlet />
}

export default GuestRoute