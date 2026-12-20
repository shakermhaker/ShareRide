import type { ButtonHTMLAttributes } from 'react'

type ButtonVariant = 'primary' | 'accent' | 'outline'

type ButtonProps = ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: ButtonVariant
}

const variantClasses: Record<ButtonVariant, string> = {
  primary: 'bg-ink text-surface',
  accent: 'bg-accent text-ink',
  outline: 'border-2 border-ink text-ink',
}

function Button({ variant = 'primary', type = 'button', className = '', ...rest }: ButtonProps) {
  return (
    <button
      type={type}
      className={`flex h-14 cursor-pointer items-center justify-center gap-2 rounded-button text-base font-bold disabled:cursor-default disabled:opacity-60 ${variantClasses[variant]} ${className}`}
      {...rest}
    />
  )
}

export default Button