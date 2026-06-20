import { useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { api } from '../api/client'
import type { AuthResponse } from '../types'
import { AuthContext } from './auth-context'
import type { AuthContextValue } from './auth-context'
const storageKey = 'football-team-manager-auth'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthResponse | null>(() => {
    const stored = localStorage.getItem(storageKey)
    return stored ? JSON.parse(stored) as AuthResponse : null
  })

  const value = useMemo<AuthContextValue>(() => ({
    user,
    async login(email: string, password: string) {
      const response = await api.login(email, password)
      localStorage.setItem(storageKey, JSON.stringify(response))
      setUser(response)
    },
    logout() {
      localStorage.removeItem(storageKey)
      setUser(null)
    },
  }), [user])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
