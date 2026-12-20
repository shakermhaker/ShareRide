import { useState, type SubmitEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { requestCode } from '../api/auth'
import RouteIllustration from '../components/RouteIllustration'
import Button from '../components/Button'
import { ArrowRightIcon } from '../components/icons'
import TextField from '../components/TextField'

function LoginPage() {
  const [email, setEmail] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const navigate = useNavigate()

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setIsSubmitting(true)

    try {
      await requestCode(email)
      navigate('/verify', { state: { email } })
    } catch {
      setError('Something went wrong. Please try again.')
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <main className="flex min-h-svh flex-col px-6 pt-4 pb-8">
      <div className="mt-7 h-33 overflow-hidden rounded-[20px] bg-ink text-accent">
        <RouteIllustration />
      </div>

      <h1 className="mt-7 font-heading text-[32px] leading-[1.1] font-bold tracking-[-0.8px]">
        Log in to ShareRide
      </h1>
      <p className="mt-2.5 text-[15px] leading-normal text-muted">
        Enter your email and we'll send you a 6-digit code. No password to remember.
      </p>

      <form className="mt-7 flex flex-col gap-5" onSubmit={handleSubmit}>
        <TextField
        label="Email"
        type="email"
        autoComplete="email"
        inputMode="email"
        placeholder="you@example.com"
        required
        value={email}
        onChange={(event) => setEmail(event.target.value)}
        />

        {error && <p className="text-sm text-danger" role="alert">{error}</p>}

        <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? 'Sending…' : 'Send code'}
            <ArrowRightIcon className="text-accent" />
        </Button>
      </form>

      <p className="mt-7 flex items-center gap-3 text-[13px] text-muted before:h-px before:flex-1 before:bg-line after:h-px after:flex-1 after:bg-line">
        New to ShareRide?
      </p>
      <Link
        to="/register"
        className="mt-4 flex h-14 items-center justify-center rounded-button border-2 border-ink text-base font-bold text-ink"
      >
        Create an account
      </Link>

      <p className="mt-auto pt-6 text-center text-xs leading-normal text-muted">
        By continuing you agree to our{' '}
        <a href="#" className="font-semibold text-ink underline">Terms</a> and{' '}
        <a href="#" className="font-semibold text-ink underline">Privacy Notice</a>.
      </p>
    </main>
  )
}

export default LoginPage
