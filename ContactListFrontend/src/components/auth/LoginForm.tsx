import { useState, type FormEvent } from 'react'
import { toast } from 'sonner'
import { getErrorMessage } from '../../api/errors'
import { useAuth } from '../../auth/useAuth'
import { Button } from '../ui/Button'
import { fieldBaseClass } from '../ui/fieldStyles'

export function LoginForm() {
  const { login } = useAuth()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [submitting, setSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    if (!email.trim() || !password) {
      toast.error('Podaj email i hasło.')
      return
    }
    setSubmitting(true)
    try {
      await login({ email: email.trim(), password })
      setPassword('')
      toast.success('Zalogowano pomyślnie.')
    } catch (error) {
      toast.error(getErrorMessage(error, 'Nie udało się zalogować.'))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className="flex flex-wrap items-end gap-2.5" aria-label="Logowanie" noValidate>
      <label className="flex flex-col gap-1.5 text-xs font-medium text-text-muted">
        Email
        <input
          type="email"
          autoComplete="username"
          value={email}
          onChange={(event) => setEmail(event.target.value)}
          placeholder="anna.kowalska@example.com"
          className={`${fieldBaseClass} border-slate-400/25 sm:w-[230px]`}
        />
      </label>
      <label className="flex flex-col gap-1.5 text-xs font-medium text-text-muted">
        Hasło
        <input
          type="password"
          autoComplete="current-password"
          value={password}
          onChange={(event) => setPassword(event.target.value)}
          placeholder="••••••••"
          className={`${fieldBaseClass} border-slate-400/25 sm:w-[170px]`}
        />
      </label>
      <Button type="submit" loading={submitting}>
        Zaloguj
      </Button>
    </form>
  )
}
