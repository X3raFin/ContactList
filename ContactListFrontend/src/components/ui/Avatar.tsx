import { initials } from '../../utils/format'

interface AvatarProps {
  name: string
  lastName?: string
  size?: 'sm' | 'md' | 'lg'
}

const sizeClasses = {
  sm: 'size-[34px] text-xs',
  md: 'size-9 text-[13px]',
  lg: 'size-14 text-lg',
}

export function Avatar({ name, lastName = '', size = 'sm' }: AvatarProps) {
  const label = lastName ? initials(name, lastName) : initials(...name.split(' '))
  return (
    <span
      aria-hidden="true"
      className={`inline-flex shrink-0 items-center justify-center rounded-full border border-blue-400/25 bg-blue-500/15 font-semibold text-blue-200 ${sizeClasses[size]}`}
    >
      {label}
    </span>
  )
}
