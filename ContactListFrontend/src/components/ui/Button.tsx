import type { ButtonHTMLAttributes, ReactNode } from 'react'
import { Spinner } from './Spinner'

type Variant = 'primary' | 'secondary' | 'ghost' | 'danger' | 'dangerOutline'
type Size = 'md' | 'sm' | 'icon'

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: Variant
  size?: Size
  loading?: boolean
  icon?: ReactNode
}

const variantClasses: Record<Variant, string> = {
  primary:
    'bg-blue-500 text-white shadow-[0_0_24px_rgba(59,130,246,0.35)] hover:bg-blue-400 disabled:bg-blue-500/50',
  secondary:
    'border border-slate-400/30 bg-transparent text-text hover:border-slate-300/50 hover:bg-white/5',
  ghost: 'bg-transparent text-blue-300 hover:bg-blue-400/10 hover:text-blue-200',
  danger: 'bg-red-500 text-white hover:bg-red-400 disabled:bg-red-500/50',
  dangerOutline: 'border border-red-400/30 bg-transparent text-red-300 hover:bg-red-400/10',
}

const sizeClasses: Record<Size, string> = {
  md: 'h-11 px-5 text-sm',
  sm: 'h-9 px-3 text-[13px]',
  icon: 'size-9 justify-center',
}

export function Button({
  variant = 'primary',
  size = 'md',
  loading = false,
  icon,
  className = '',
  disabled,
  children,
  type = 'button',
  ...props
}: ButtonProps) {
  return (
    <button
      type={type}
      disabled={disabled || loading}
      className={`inline-flex shrink-0 cursor-pointer items-center gap-2 rounded-[10px] font-semibold transition-colors focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-blue-400 disabled:cursor-not-allowed disabled:opacity-70 ${variantClasses[variant]} ${sizeClasses[size]} ${className}`}
      {...props}
    >
      {loading ? <Spinner /> : icon}
      {children}
    </button>
  )
}
