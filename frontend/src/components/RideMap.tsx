import { useEffect, useState } from 'react'
import { AdvancedMarker, Map, useMap } from '@vis.gl/react-google-maps'
import { LocateIcon } from './icons'

type Coordinates = {
  lat: number
  lng: number
}

// Used only when the device location is unavailable or not known yet.
const FALLBACK_CENTER: Coordinates = { lat: 41.0082, lng: 28.9784 }
const FALLBACK_DELAY_MS = 5_000

function getDeviceLocation(): Promise<Coordinates> {
  return new Promise((resolve, reject) => {
    navigator.geolocation.getCurrentPosition(
      ({ coords }) => resolve({ lat: coords.latitude, lng: coords.longitude }),
      reject,
      { enableHighAccuracy: true, timeout: 10_000, maximumAge: 60_000 },
    )
  })
}

function RideMap() {
  const map = useMap()
  const [myLocation, setMyLocation] = useState<Coordinates | null>(null)
  const [isFallback, setIsFallback] = useState(false)
  const [isLocating, setIsLocating] = useState(false)
  const [error, setError] = useState<string | null>(null)

  // Ask for the location once, when the page opens.
  useEffect(() => {
    let ignore = false
    const timeoutId = setTimeout(() => setIsFallback(true), FALLBACK_DELAY_MS)

    getDeviceLocation()
      .then((location) => {
        if (!ignore) setMyLocation(location)
      })
      .catch(() => {
        if (!ignore) setIsFallback(true)
      })

    return () => {
      ignore = true
      clearTimeout(timeoutId)
    }
  }, [])

  // Move the map whenever a new location arrives.
  useEffect(() => {
    if (!map || !myLocation) return
    map.panTo(myLocation)
    map.setZoom(16)
  }, [map, myLocation])

  async function handleLocate() {
    setError(null)
    setIsLocating(true)

    try {
      setMyLocation(await getDeviceLocation())
    } catch (err) {
      setError(
        err instanceof GeolocationPositionError && err.code === err.PERMISSION_DENIED
          ? 'Location permission is off. You can turn it on in your browser settings.'
          : 'Could not find your location. Please try again.',
      )
    } finally {
      setIsLocating(false)
    }
  }

  if (!myLocation && !isFallback) {
    return (
      <div className="flex h-full items-center justify-center bg-field text-sm text-muted" role="status">
        Finding your location…
      </div>
    )
  }

  return (
    <div className="relative h-full">
      <Map
        mapId="DEMO_MAP_ID"
        reuseMaps
        defaultCenter={myLocation ?? FALLBACK_CENTER}
        defaultZoom={myLocation ? 16 : 12}
        gestureHandling="greedy"
        disableDefaultUI
        clickableIcons={false}
      >
        {myLocation && (
          <AdvancedMarker position={myLocation} title="Your location">
            <span className="block size-5 translate-y-1/2 rounded-full border-[6px] border-ink bg-surface" />
          </AdvancedMarker>
        )}
      </Map>

      {error && (
        <p className="absolute inset-x-4 bottom-24 rounded-field bg-surface px-3 py-2 text-sm text-danger shadow-md" role="alert">
          {error}
        </p>
      )}

      <button
        type="button"
        aria-label="Center on my location"
        onClick={handleLocate}
        disabled={isLocating}
        className="absolute right-4 bottom-10 flex size-11 cursor-pointer items-center justify-center rounded-full bg-surface shadow-md disabled:cursor-default disabled:opacity-60"
      >
        <LocateIcon />
      </button>
    </div>
  )
}

export default RideMap