import { useState } from 'react'
import { useAuth } from '../auth/AuthContext'
import Button from '../components/Button'

function ProfilePage() {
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
    <main className="flex h-full flex-col p-5">
      <h1 className="font-heading text-[30px] font-bold tracking-[-0.8px]">Profile</h1>
      <div className="flex flex-1 flex-col items-center justify-center gap-1 text-center">
        <p className="font-semibold">Coming soon</p>
        <p className="text-sm text-muted">Your details and settings will be here.</p>
      </div>

      {error && <p className="mb-3 text-sm text-danger" role="alert">{error}</p>}
      <Button variant="outline" onClick={handleSignOut} disabled={isSigningOut}>
        {isSigningOut ? 'Logging out…' : 'Log out'}
      </Button>
    </main>
  )
}

export default ProfilePage