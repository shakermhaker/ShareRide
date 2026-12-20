import { useEffect, useRef, useState, type SubmitEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { requestCode, verifyCode } from '../api/auth'
import { ApiError } from '../api/client'

const CODE_LENGTH = 6
const CODE_LIFETIME_MS = 10 * 60 * 1000
const RESEND_COOLDOWN_MS = 45 * 1000

type VerifyLocationState = { email?: string } | null

function formatRemaining(ms: number) {
  const totalSeconds = Math.max(0, Math.ceil(ms / 1000))
  const minutes = Math.floor(totalSeconds / 60)
  const seconds = totalSeconds % 60
  return `${minutes}:${seconds.toString().padStart(2, '0')}`
}

function VerifyPage() {
  const location = useLocation()
  const email = (location.state as VerifyLocationState)?.email

  if (!email) {
    return <Navigate to="/login" replace />
  }

  return <VerifyForm email={email} />
}

type VerifyFormProps = {
  email: string
}

function VerifyForm({ email }: VerifyFormProps) {
  const navigate = useNavigate()
  const [code, setCode] = useState('')
  const [sentAt, setSentAt] = useState(() => Date.now())
  const [now, setNow] = useState(() => Date.now())
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [isResending, setIsResending] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const inputRef = useRef<HTMLInputElement>(null)

  useEffect(() => {
    const intervalId = setInterval(() => setNow(Date.now()), 1000)
    return () => clearInterval(intervalId)
  }, [])

  const remainingMs = sentAt + CODE_LIFETIME_MS - now
  const isExpired = remainingMs <= 0
  const resendInMs = sentAt + RESEND_COOLDOWN_MS - now
  const canResend = resendInMs <= 0 && !isResending

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setIsSubmitting(true)

    try {
      await verifyCode(email, code)
      navigate('/', { replace: true })
    } catch (err) {
      if (err instanceof ApiError && err.code === 'Auth.InvalidCode') {
        setError('The code is invalid or has expired.')
      } else {
        setError('Something went wrong. Please try again.')
      }
      setCode('')
      inputRef.current?.focus()
    } finally {
      setIsSubmitting(false)
    }
  }

  async function handleResend() {
    setError(null)
    setIsResending(true)

    try {
      await requestCode(email)
      setSentAt(Date.now())
      setNow(Date.now())
      setCode('')
      inputRef.current?.focus()
    } catch {
      setError('Could not resend the code. Please try again.')
    } finally {
      setIsResending(false)
    }
  }

  return (
    <main className="flex min-h-svh flex-col px-6 pt-4 pb-8">
      <Link
        to="/login"
        aria-label="Back to log in"
        className="flex size-11 items-center justify-center rounded-full bg-field"
      >
        <svg aria-hidden="true" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2.2} strokeLinecap="round" strokeLinejoin="round">
          <path d="M15 5l-7 7 7 7" />
        </svg>
      </Link>

      <div className="mt-8 flex size-16 items-center justify-center rounded-[20px] bg-accent">
        <svg aria-hidden="true" width="30" height="30" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2} strokeLinecap="round" strokeLinejoin="round">
          <rect x="3" y="5" width="18" height="14" rx="2.5" />
          <path d="m4 7 8 6 8-6" />
        </svg>
      </div>

      <h1 className="mt-6 font-heading text-[32px] leading-[1.1] font-bold tracking-[-0.8px]">
        Check your email
      </h1>
      <p className="mt-2.5 text-[15px] leading-normal text-muted">
        We sent a 6-digit code to <strong className="text-ink">{email}</strong>.{' '}
        <Link to="/login" className="font-semibold text-ink underline">Change</Link>
      </p>

      <form className="mt-8 flex flex-col" onSubmit={handleSubmit}>
        <label htmlFor="verify-code" className="mb-2.5 text-sm font-semibold">
          Verification code
        </label>

        <div className="group relative">
          <input
            ref={inputRef}
            id="verify-code"
            className="absolute inset-0 z-10 size-full cursor-text opacity-0"
            type="text"
            inputMode="numeric"
            autoComplete="one-time-code"
            pattern="\d{6}"
            maxLength={CODE_LENGTH}
            required
            autoFocus
            value={code}
            onChange={(event) => setCode(event.target.value.replace(/\D/g, '').slice(0, CODE_LENGTH))}
          />
          <div aria-hidden="true" className="grid grid-cols-6 gap-2">
            {Array.from({ length: CODE_LENGTH }, (_, index) => {
              const digit = code[index] ?? ''
              const isActive = index === Math.min(code.length, CODE_LENGTH - 1)
              const border = digit ? 'border-line-strong' : 'border-line'
              return (
                <div
                  key={index}
                  className={`flex h-15 items-center justify-center rounded-field border-2 bg-field font-heading text-2xl font-bold ${border} ${isActive ? 'group-focus-within:border-ink' : ''}`}
                >
                  {digit}
                </div>
              )
            })}
          </div>
        </div>

        <p className="mt-3.5 flex items-center gap-2 text-[13px] text-muted">
          <svg aria-hidden="true" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2} strokeLinecap="round">
            <circle cx="12" cy="12" r="9" />
            <path d="M12 7v5l3 2" />
          </svg>
          {isExpired ? (
            <span>The code has expired. Request a new one.</span>
          ) : (
            <span>
              Code expires in <strong className="text-ink">{formatRemaining(remainingMs)}</strong>
            </span>
          )}
        </p>

        {error && <p className="mt-4 text-sm text-danger" role="alert">{error}</p>}

        <button
          type="submit"
          className="mt-8 flex h-14 cursor-pointer items-center justify-center rounded-button bg-ink text-base font-bold text-surface disabled:cursor-default disabled:opacity-60"
          disabled={isSubmitting || isExpired || code.length < CODE_LENGTH}
        >
          {isSubmitting ? 'Verifying…' : 'Verify and continue'}
        </button>
      </form>

      <p className="mt-5 text-center text-sm text-muted">
        Didn't get it?{' '}
        <button
          type="button"
          className="cursor-pointer font-semibold text-ink underline disabled:cursor-default disabled:text-muted disabled:no-underline"
          onClick={handleResend}
          disabled={!canResend}
        >
          {isResending ? 'Sending…' : 'Resend code'}
        </button>
        {resendInMs > 0 && <> in {formatRemaining(resendInMs)}</>}
      </p>

      <div className="mt-auto pt-6">
        <div className="flex gap-3 rounded-button bg-field px-4 py-3.5 text-[13px] leading-normal text-muted">
          <svg aria-hidden="true" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={2} strokeLinecap="round" strokeLinejoin="round" className="mt-px flex-none text-ink">
            <path d="M12 3 4 6v6c0 4.5 3.4 8.3 8 9 4.6-.7 8-4.5 8-9V6l-8-3Z" />
          </svg>
          <span>Can't find it? Check your spam folder. The code works for 10 minutes and allows 5 tries.</span>
        </div>
      </div>
    </main>
  )
}

export default VerifyPage