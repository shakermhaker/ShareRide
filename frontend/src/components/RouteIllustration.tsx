function RouteIllustration() {
  return (
    <svg aria-hidden="true" viewBox="0 0 342 132" preserveAspectRatio="xMidYMid slice" className="block size-full">
      <path d="M0 44 H342 M0 96 H342 M80 0 V132 M200 0 V132 M290 0 V132" stroke="#FFFFFF" strokeOpacity={0.07} strokeWidth={10} />
      <path d="M34 104 C 90 104, 110 66, 170 66" fill="none" stroke="#FFFFFF" strokeOpacity={0.55} strokeWidth={3} strokeDasharray="2 7" strokeLinecap="round" />
      <path d="M34 28 C 90 28, 110 66, 170 66" fill="none" stroke="currentColor" strokeOpacity={0.7} strokeWidth={3} strokeDasharray="2 7" strokeLinecap="round" />
      <path d="M170 66 H300" fill="none" stroke="currentColor" strokeWidth={5} strokeLinecap="round" />
      <circle cx="34" cy="28" r="9" fill="currentColor" />
      <circle cx="34" cy="104" r="9" fill="#FFFFFF" />
      <circle cx="170" cy="66" r="7" fill="#0E1116" stroke="currentColor" strokeWidth={3} />
      <rect x="296" y="56" width="20" height="20" rx="4" fill="currentColor" />
    </svg>
  )
}

export default RouteIllustration