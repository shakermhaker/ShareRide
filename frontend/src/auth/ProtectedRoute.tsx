import { Navigate, Outlet } from 'react-router'
import { useAuth } from './AuthContext'

function ProtectedRoute() {
  const { session } = useAuth()

  if (session.status === 'loading') return null
  if (session.status === 'anonymous') return <Navigate to="/login" replace />
  return <Outlet />
}

export default ProtectedRoute