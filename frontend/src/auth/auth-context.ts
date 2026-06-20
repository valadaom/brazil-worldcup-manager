import { createContext } from 'react'
import type { AuthResponse } from '../types'

export interface AuthContextValue {
  user: AuthResponse | null
  login: (email: string, password: string) => Promise<void>
  logout: () => void
}

export const AuthContext = createContext<AuthContextValue | undefined>(undefined)
