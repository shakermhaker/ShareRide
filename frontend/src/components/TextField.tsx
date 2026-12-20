import { useId, type InputHTMLAttributes } from 'react'

type TextFieldProps = InputHTMLAttributes<HTMLInputElement> & {
  label: string
  prefixText?: string
}

function TextField({ label, prefixText, id, className = '', ...rest }: TextFieldProps) {
  const generatedId = useId()
  const inputId = id ?? generatedId

  return (
    <div className={`flex min-w-0 flex-col gap-2 ${className}`}>
      <label htmlFor={inputId} className="text-sm font-semibold">
        {label}
      </label>
      <div className="flex h-13.5 items-center gap-3 rounded-field border-2 border-line bg-field px-4 focus-within:border-ink focus-within:bg-surface">
        {prefixText && (
          <span className="border-r border-line-strong pr-3 text-base font-semibold">{prefixText}</span>
        )}
        <input
          id={inputId}
          className="h-full w-full min-w-0 bg-transparent text-base font-medium text-ink outline-none placeholder:text-placeholder"
          {...rest}
        />
      </div>
    </div>
  )
}

export default TextField