import { useId, type SelectHTMLAttributes } from 'react'
import { fieldClass } from './fieldStyles'
import { FormField } from './FormField'

export interface SelectOption {
  value: string
  label: string
}

interface SelectFieldProps extends SelectHTMLAttributes<HTMLSelectElement> {
  label: string
  options: SelectOption[]
  placeholder?: string
  error?: string
  hint?: string
  containerClassName?: string
}

export function SelectField({
  label,
  options,
  placeholder,
  error,
  hint,
  required,
  containerClassName,
  ...props
}: SelectFieldProps) {
  const id = useId()
  const describedBy = error ? `${id}-error` : hint ? `${id}-hint` : undefined
  return (
    <FormField id={id} label={label} error={error} hint={hint} required={required} className={containerClassName}>
      <select
        id={id}
        aria-invalid={error ? true : undefined}
        aria-describedby={describedBy}
        required={required}
        className={`${fieldClass(Boolean(error))} cursor-pointer`}
        {...props}
      >
        {placeholder !== undefined && <option value="">{placeholder}</option>}
        {options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </FormField>
  )
}
