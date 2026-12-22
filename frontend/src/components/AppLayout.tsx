import { Outlet } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import BottomNav from './BottomNav'

function AppLayout() {
  const { session } = useAuth()

  return (
    <div className="flex h-svh flex-col">
      <div className="min-h-0 flex-1 overflow-y-auto">
        <Outlet />
      </div>
      {session.status === 'authenticated' && <BottomNav />}
    </div>
  )
}

export default AppLayout