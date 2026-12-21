import { useEffect, useState, type ReactNode } from 'react'
import { getCurrentUser, logout } from '../api/auth'
import { AuthContext, type Session } from './AuthContext'

type AuthProviderProps = {
  children: ReactNode
}

function AuthProvider({ children }: AuthProviderProps) {
  const [session, setSession] = useState<Session>({ status: 'loading' })

  useEffect(() => {
    let ignore = false

    getCurrentUser()
      .then((user) => {
        if (!ignore) setSession({ status: 'authenticated', user })
      })
      .catch(() => {
        if (!ignore) setSession({ status: 'anonymous' })
      })

    return () => {
      ignore = true
    }
  }, [])

  async function loadUser() {
    const user = await getCurrentUser()
    setSession({ status: 'authenticated', user })
  }

  async function signOut() {
    await logout()
    setSession({ status: 'anonymous' })
  }

  return <AuthContext value={{ session, loadUser, signOut }}>{children}</AuthContext>
}

export default AuthProvider