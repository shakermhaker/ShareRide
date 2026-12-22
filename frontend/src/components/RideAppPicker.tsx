import { useEffect, useState } from 'react'
import { getRideApps, type RideApp } from '../api/rideApps'

type RideAppPickerProps = {
  selectedIds: number[]
  onChange: (selectedIds: number[]) => void
}

function RideAppPicker({ selectedIds, onChange }: RideAppPickerProps) {
  const [rideApps, setRideApps] = useState<RideApp[]>([])
  const [hasError, setHasError] = useState(false)

  useEffect(() => {
    let ignore = false

    getRideApps()
      .then((apps) => {
        if (!ignore) setRideApps(apps)
      })
      .catch(() => {
        if (!ignore) setHasError(true)
      })

    return () => {
      ignore = true
    }
  }, [])

  function toggle(id: number) {
    onChange(selectedIds.includes(id) ? selectedIds.filter((x) => x !== id) : [...selectedIds, id])
  }

  return (
    <fieldset>
      <legend className="text-[13px] font-semibold text-muted">I can book with</legend>
      {hasError && (
        <p className="mt-2 text-sm text-danger" role="alert">Could not load the taxi apps. Please refresh the page.</p>
      )}
      <div className="mt-2 flex flex-wrap gap-2">
        {rideApps.map((app) => {
          const isSelected = selectedIds.includes(app.id)
          return (
            <button
              key={app.id}
              type="button"
              aria-pressed={isSelected}
              onClick={() => toggle(app.id)}
              className={`h-11 cursor-pointer rounded-full border-2 px-4 text-sm font-semibold ${isSelected ? 'border-ink bg-ink text-surface' : 'border-line-strong bg-surface text-ink'}`}
            >
              {app.name}
            </button>
          )
        })}
      </div>
    </fieldset>
  )
}

export default RideAppPicker