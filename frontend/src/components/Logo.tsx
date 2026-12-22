function Logo() {
  return (
    <span className="flex items-center gap-2">
      <svg aria-hidden="true" width="26" height="26" viewBox="2 2 20 20" className="flex-none">
        <circle cx="9" cy="12" r="6" className="fill-ink" />
        <circle cx="15" cy="12" r="6" fillOpacity="0.9" className="fill-accent" />
      </svg>
      <svg role="img" aria-label="ShareRide" width="112" height="21" viewBox="-6 -4 616 116" fill="none" strokeWidth="14" strokeLinejoin="round" className="flex-none stroke-ink">
        <path strokeLinecap="round" d="M46 49 C42 43 35 40 27 40 C15 40 7 46 7 55 C7 65 16 68 27 70 C38 72 48 76 48 86 C48 95 39 100 27 100 C17 100 9 96 5 89 M72 8 V100 M72 68 C72 50 82 40 97 40 C112 40 120 50 120 66 V100 M208 70 A30 30 0 1 0 148 70 A30 30 0 1 0 208 70 M208 40 V100 M237 40 V100 M237 66 C237 50 246 40 262 40 M342 70 A30 30 0 1 0 333.2 91.2 M370 40 V100 M370 66 C370 50 379 40 395 40 M420 40 V100 M508 70 A30 30 0 1 0 448 70 A30 30 0 1 0 508 70 M508 8 V100 M596 70 A30 30 0 1 0 587.2 91.2" />
        <path d="M289 70 H349 M543 70 H603" />
        <rect x="410.5" y="1" width="19" height="19" rx="4" className="fill-accent stroke-none" />
      </svg>
    </span>
  )
}

export default Logo