import { useState, type SubmitEvent } from 'react'
import { Link, useNavigate } from 'react-router'
import { registerUser, type Language } from '../api/auth'
import { ApiError } from '../api/client'
import Button from '../components/Button'
import { ArrowLeftIcon, ArrowRightIcon, InfoIcon } from '../components/icons'
import TextField from '../components/TextField'

function getBrowserLanguage(): Language {
  return navigator.language.toLowerCase().startsWith('tr') ? 'Tr' : 'En'
}

function getRegisterErrorMessage(error: unknown) {
  if (error instanceof ApiError) {
    if (error.code === 'User.EmailAlreadyExists') return 'This email is already registered. Try logging in.'
    if (error.code === 'User.PhoneNumberAlreadyExists') return 'This phone number is already registered.'
  }
  return 'Something went wrong. Please try again.'
}

const emptyForm = {
  firstName: '',
  lastName: '',
  email: '',
  phoneNumber: '',
}

type RegisterForm = typeof emptyForm

function RegisterPage() {
  const navigate = useNavigate()
  const [form, setForm] = useState<RegisterForm>(emptyForm)
  const [acceptedTerms, setAcceptedTerms] = useState(false)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState<string | null>(null)

  function updateField(field: keyof RegisterForm, value: string) {
    //keyof RegisterForm: 'firstName' | 'lastName' | 'email' | 'phoneNumber' demek. updateField('emial', ...) gibi bir yazım hatasını TypeScript yakalıyor.
    setForm((current) => ({ ...current, [field]: value }))
  }

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setIsSubmitting(true)

    try {
      await registerUser({
        firstName: form.firstName.trim(),
        lastName: form.lastName.trim(),
        email: form.email.trim(),
        phoneNumber: `+90${form.phoneNumber}`,
        preferredLanguage: getBrowserLanguage(),
        acceptTerms: acceptedTerms,
      })
      navigate('/verify', { state: { email: form.email.trim() } })
    } catch (err) {
      setError(getRegisterErrorMessage(err))
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <main className="flex min-h-svh flex-col px-6 pt-4 pb-8">
      <Link
        to="/login"
        aria-label="Back to log in"
        className="flex size-11 items-center justify-center rounded-full bg-field"
      >
        <ArrowLeftIcon />
      </Link>

      <h1 className="mt-6 font-heading text-[32px] leading-[1.1] font-bold tracking-[-0.8px]">
        Create your account
      </h1>
      <p className="mt-2 text-[15px] leading-normal text-muted">
        Split taxi fares with people heading your way. It takes a minute.
      </p>

      <form className="mt-6 flex flex-col gap-4" onSubmit={handleSubmit}>
        <div className="flex flex-col gap-1.5">
          <div className="grid grid-cols-2 gap-3">
            <TextField
              label="First name"
              autoComplete="given-name"
              placeholder="Ayşe"
              required
              maxLength={100}
              value={form.firstName}
              onChange={(event) => updateField('firstName', event.target.value)}
            />
            <TextField
              label="Last name"
              autoComplete="family-name"
              placeholder="Yılmaz"
              required
              maxLength={100}
              value={form.lastName}
              onChange={(event) => updateField('lastName', event.target.value)}
            />
          </div>
          <p className="flex items-center gap-1.5 text-xs text-muted">
            <InfoIcon />
            Your match only sees your first name.
          </p>
        </div>

        <TextField
          label="Email"
          type="email"
          autoComplete="email"
          inputMode="email"
          placeholder="you@example.com"
          required
          maxLength={254}
          value={form.email}
          onChange={(event) => updateField('email', event.target.value)}
        />

        <TextField
          label="Phone number"
          prefixText="+90"
          type="tel"
          autoComplete="tel-national"
          inputMode="numeric"
          placeholder="5XX XXX XX XX"
          required
          pattern="5\d{9}"
          title="10 digits starting with 5"
          value={form.phoneNumber}
          onChange={(event) => updateField('phoneNumber', event.target.value.replace(/\D/g, '').slice(0, 10))}
        />

        <label className="flex cursor-pointer items-start gap-3 text-[13px] leading-normal text-muted">
          <input
            type="checkbox"
            className="m-0 size-5.5 flex-none accent-ink"
            required
            checked={acceptedTerms}
            onChange={(event) => setAcceptedTerms(event.target.checked)}
          />
          <span>
            I agree to the{' '}
            <Link to="/terms" target="_blank" className="font-semibold text-ink underline">Terms of Use</Link>.
          </span>
        </label>
        <p className="-mt-2 text-[13px] leading-normal text-muted">
          Learn how we process your personal data in our{' '}
          <Link to="/privacy" target="_blank" className="font-semibold text-ink underline">Privacy Notice (KVKK)</Link>.
        </p>

        {error && <p className="text-sm text-danger" role="alert">{error}</p>}

        <Button type="submit" variant="accent" className="mt-1" disabled={isSubmitting}>
          {isSubmitting ? 'Creating account…' : 'Create account'}
          <ArrowRightIcon />
        </Button>
        <p className="-mt-1 text-center text-[13px] text-muted">We'll email you a code to confirm it's you.</p>
      </form>

      <p className="mt-auto pt-6 text-center text-sm text-muted">
        Already have an account?{' '}
        <Link to="/login" className="font-bold text-ink underline">Log in</Link>
      </p>
    </main>
  )
}

export default RegisterPage