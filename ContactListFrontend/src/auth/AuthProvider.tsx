import { useCallback, useEffect, useMemo, useRef, useState, type ReactNode } from 'react'
import { toast } from 'sonner'
import { getCurrentUser, login as loginRequest, logout as logoutRequest } from '../api/authApi'
import { setUnauthorizedHandler } from '../api/client'
import type { AuthUser, LoginRequest } from '../types/auth'
import { AuthContext, type AuthContextValue } from './AuthContext'

const SESSION_EXPIRED_MESSAGE = 'Sesja wygasła. Zaloguj się ponownie.'
const LEGACY_SESSION_KEY = 'contactlist.session'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null)
  const [initializing, setInitializing] = useState(true)
  const userRef = useRef<AuthUser | null>(null)

  useEffect(() => {
    userRef.current = user
  }, [user])

  useEffect(() => {
    localStorage.removeItem(LEGACY_SESSION_KEY)
    let active = true
    getCurrentUser()
      .then((currentUser) => {
        if (active) {
          setUser(currentUser)
        }
      })
      .catch(() => {
        if (active) {
          setUser(null)
        }
      })
      .finally(() => {
        if (active) {
          setInitializing(false)
        }
      })
    return () => {
      active = false
    }
  }, [])

  const login = useCallback(async (request: LoginRequest) => {
    const loggedUser = await loginRequest(request)
    setUser(loggedUser)
  }, [])

  const logout = useCallback(async () => {
    setUser(null)
    try {
      await logoutRequest()
    } catch {
      return
    }
  }, [])

  const expireSession = useCallback(() => {
    if (!userRef.current) {
      return
    }
    void logout()
    toast.error(SESSION_EXPIRED_MESSAGE)
  }, [logout])

  useEffect(() => {
    setUnauthorizedHandler(expireSession)
    return () => setUnauthorizedHandler(null)
  }, [expireSession])

  useEffect(() => {
    if (!user) {
      return
    }
    const remaining = new Date(user.expiresAt).getTime() - Date.now()
    const timer = window.setTimeout(expireSession, Math.max(remaining, 0))
    return () => window.clearTimeout(timer)
  }, [user, expireSession])

  const value = useMemo<AuthContextValue>(
    () => ({ user, isAuthenticated: user !== null, initializing, login, logout }),
    [user, initializing, login, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
