import type { AuthResponse, Player, PlayerInput, Team, TeamConfirmation } from '../types'

async function request<T>(path: string, options: RequestInit = {}, token?: string): Promise<T> {
  const response = await fetch(path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  })

  if (!response.ok) {
    const payload = await response.json().catch(() => ({ message: response.statusText }))
    throw new Error(payload.message ?? response.statusText)
  }

  if (response.status === 204) {
    return undefined as T
  }

  return response.json() as Promise<T>
}

export const api = {
  login(email: string, password: string) {
    return request<AuthResponse>('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })
  },
  getTeam(token: string) {
    return request<Team>('/api/team', {}, token)
  },
  createPlayer(input: PlayerInput, token: string) {
    return request<Player>('/api/players', {
      method: 'POST',
      body: JSON.stringify(input),
    }, token)
  },
  updatePlayer(id: string, input: PlayerInput, token: string) {
    return request<Player>(`/api/players/${id}`, {
      method: 'PUT',
      body: JSON.stringify(input),
    }, token)
  },
  deletePlayer(id: string, token: string) {
    return request<void>(`/api/players/${id}`, { method: 'DELETE' }, token)
  },
  confirmTeam(token: string) {
    return request<TeamConfirmation>('/api/team/confirm', { method: 'POST' }, token)
  },
}
