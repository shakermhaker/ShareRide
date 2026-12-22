import { useState } from 'react'
import { Link } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import RideAppPicker from '../components/RideAppPicker'

const headerButtonClasses =
  'inline-flex h-11 cursor-pointer items-center rounded-full bg-ink px-4.5 text-[15px] font-semibold text-surface disabled:cursor-default disabled:opacity-60'

function HomePage() {
  const { session, signOut } = useAuth()
  const [isSigningOut, setIsSigningOut] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [selectedRideAppIds, setSelectedRideAppIds] = useState<number[]>([])

  async function handleSignOut() {
    setError(null)
    setIsSigningOut(true)

    try {
      await signOut()
    } catch {
      setError('Could not log out. Please try again.')
    } finally {
      setIsSigningOut(false)
    }
  }

  return (
    <main className="flex min-h-svh flex-col px-4 pt-4 pb-8">
      <header className="flex h-11 items-center justify-between">
        <span className="font-heading text-lg font-bold">ShareRide</span>

        {session.status === 'anonymous' && (
          <Link to="/login" className={headerButtonClasses}>Log in</Link>
        )}
        {session.status === 'authenticated' && (
          <button type="button" className={headerButtonClasses} onClick={handleSignOut} disabled={isSigningOut}>
            {isSigningOut ? 'Logging out…' : 'Log out'}
          </button>
        )}
      </header>

      {error && <p className="mt-3 text-sm text-danger" role="alert">{error}</p>}

      <h1 className="mt-8 font-heading text-[26px] font-bold tracking-[-0.5px]">Where are you going?</h1>
      <div className="mt-5">
          <RideAppPicker selectedIds={selectedRideAppIds} onChange={setSelectedRideAppIds} />
      </div>
    </main>
  )
}

export default HomePage