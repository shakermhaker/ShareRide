import { useState } from 'react'
import { Link } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import RideAppPicker from '../components/RideAppPicker'
import { APIProvider } from '@vis.gl/react-google-maps'
import Logo from '../components/Logo'
import RideMap from '../components/RideMap'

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
    <APIProvider apiKey={import.meta.env.VITE_GOOGLE_MAPS_API_KEY} language="en" region="TR">
      <main className="relative flex h-svh flex-col">
        <header className="absolute inset-x-4 top-4 z-10 flex items-center justify-between">
          <div className="flex h-11 items-center rounded-full bg-surface pr-4 pl-2.5 shadow-md">
            <Logo />
          </div>

          {session.status === 'anonymous' && (
            <Link to="/login" className={headerButtonClasses}>Log in</Link>
          )}
          {session.status === 'authenticated' && (
            <button type="button" className={headerButtonClasses} onClick={handleSignOut} disabled={isSigningOut}>
              {isSigningOut ? 'Logging out…' : 'Log out'}
            </button>
          )}
        </header>

        <div className="min-h-0 flex-1">
          <RideMap />
        </div>

        <section className="relative -mt-6 rounded-t-3xl bg-surface px-5 pt-6 pb-6 shadow-[0_-6px_24px_rgba(14,17,22,0.12)]">
          {error && <p className="mb-3 text-sm text-danger" role="alert">{error}</p>}

          <h1 className="font-heading text-[26px] font-bold tracking-[-0.5px]">Where are you going?</h1>
          <div className="mt-4">
            <RideAppPicker selectedIds={selectedRideAppIds} onChange={setSelectedRideAppIds} />
          </div>
        </section>
      </main>
    </APIProvider>
  )
}

export default HomePage