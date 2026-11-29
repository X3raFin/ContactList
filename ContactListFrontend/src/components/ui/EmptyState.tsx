import type { ReactNode } from 'react'
import { UsersIcon } from './icons'

interface EmptyStateProps {
  title: string
  description: string
  action?: ReactNode
}

export function EmptyState({ title, description, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center gap-3 px-6 py-16 text-center">
      <span className="inline-flex size-12 items-center justify-center rounded-xl border border-blue-400/30 bg-blue-500/10 text-blue-300">
        <UsersIcon width={22} height={22} />
      </span>
      <h3 className="font-display text-lg font-semibold text-text-strong">{title}</h3>
      <p className="max-w-sm text-sm text-text-muted">{description}</p>
      {action}
    </div>
  )
}
