import { useState } from 'react'
import { useAuth } from '../auth/AuthContext'
import Button from '../components/Button'

function HomePage() {
  const { signOut } = useAuth()
  const [isSigningOut, setIsSigningOut] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function handleSignOut() {
    setError(null)
    setIsSigningOut(true)

    try {
      await signOut()
    } catch {
      setError('Could not log out. Please try again.')
      setIsSigningOut(false)
    }
  }

  return (
    <main className="flex min-h-svh flex-col items-center justify-center gap-3 px-6 text-center">
      <h1 className="font-heading text-[32px] font-bold">You're logged in 🎉</h1>
      <p className="text-muted">The home screen comes later.</p>
      {error && <p className="text-sm text-danger" role="alert">{error}</p>}
      <Button variant="outline" className="mt-4 px-8" onClick={handleSignOut} disabled={isSigningOut}>
        {isSigningOut ? 'Logging out…' : 'Log out'}
      </Button>
    </main>
  )
}

export default HomePage