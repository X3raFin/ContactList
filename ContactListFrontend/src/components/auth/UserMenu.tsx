import { toast } from 'sonner'
import { useAuth } from '../../auth/useAuth'
import { Avatar } from '../ui/Avatar'
import { Button } from '../ui/Button'

export function UserMenu() {
  const { user, logout } = useAuth()

  const handleLogout = async () => {
    await logout()
    toast.success('Wylogowano.')
  }

  return (
    <div className="flex flex-wrap items-center gap-3.5">
      {user && (
        <div className="flex items-center gap-2.5">
          <Avatar name={user.name} size="md" />
          <div className="flex flex-col leading-tight">
            <span className="text-sm font-semibold text-text-strong">{user.name}</span>
            <span className="text-xs text-text-muted">{user.email}</span>
          </div>
        </div>
      )}
      <Button variant="secondary" onClick={handleLogout}>
        Wyloguj
      </Button>
    </div>
  )
}
