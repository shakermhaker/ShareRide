import { useState } from 'react'
import { Link } from 'react-router'
import { APIProvider } from '@vis.gl/react-google-maps'
import { useAuth } from '../auth/AuthContext'
import Logo from '../components/Logo'
import RideAppPicker from '../components/RideAppPicker'
import RideMap from '../components/RideMap'

function HomePage() {
  const { session } = useAuth()
  const [selectedRideAppIds, setSelectedRideAppIds] = useState<number[]>([])

  return (
    <APIProvider apiKey={import.meta.env.VITE_GOOGLE_MAPS_API_KEY} language="en" region="TR">
      <main className="relative flex h-full flex-col">
        <header className="absolute inset-x-4 top-4 z-10 flex items-center justify-between">
          <div className="flex h-11 items-center rounded-full bg-surface pr-4 pl-2.5 shadow-md">
            <Logo />
          </div>

          {session.status === 'anonymous' && (
            <Link to="/login" className="inline-flex h-11 items-center rounded-full bg-ink px-4.5 text-[15px] font-semibold text-surface">
              Log in
            </Link>
          )}
        </header>

        <div className="min-h-0 flex-1">
          <RideMap />
        </div>

        <section className="relative -mt-6 rounded-t-3xl bg-surface px-5 pt-6 pb-6 shadow-[0_-6px_24px_rgba(14,17,22,0.12)]">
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