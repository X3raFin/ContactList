import { useAuth } from '../../auth/useAuth'
import { LoginForm } from '../auth/LoginForm'
import { UserMenu } from '../auth/UserMenu'
import { UsersIcon } from '../ui/icons'

export function Header() {
  const { isAuthenticated, initializing } = useAuth()

  return (
    <header className="flex flex-wrap items-center justify-between gap-5 border-b border-slate-400/15 pt-7 pb-6">
      <div className="flex items-center gap-3">
        <span
          aria-hidden="true"
          className="inline-flex size-9 items-center justify-center rounded-[10px] border border-blue-400/35 bg-blue-500/15 text-blue-300"
        >
          <UsersIcon width={18} height={18} />
        </span>
        <span className="font-display text-2xl font-bold tracking-tight text-text-strong">ContactList</span>
      </div>
      {initializing ? (
        <div aria-hidden="true" className="h-11 w-56 animate-pulse rounded-[10px] bg-slate-400/10" />
      ) : isAuthenticated ? (
        <UserMenu />
      ) : (
        <LoginForm />
      )}
    </header>
  )
}
