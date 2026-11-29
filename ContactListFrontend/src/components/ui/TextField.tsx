import { useId, type InputHTMLAttributes } from 'react'
import { fieldClass } from './fieldStyles'
import { FormField } from './FormField'

interface TextFieldProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string
  error?: string
  hint?: string
  containerClassName?: string
}

export function TextField({ label, error, hint, required, containerClassName, ...props }: TextFieldProps) {
  const id = useId()
  const describedBy = error ? `${id}-error` : hint ? `${id}-hint` : undefined
  return (
    <FormField id={id} label={label} error={error} hint={hint} required={required} className={containerClassName}>
      <input
        id={id}
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy}
        required={required}
        className={fieldClass(Boolean(error))}
        {...props}
      />
    </FormField>
  )
}
