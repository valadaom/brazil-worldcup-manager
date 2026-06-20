export type PlayerPosition =
  | 'Goalkeeper'
  | 'CenterBack'
  | 'LeftBack'
  | 'RightBack'
  | 'DefensiveMidfielder'
  | 'LeftMidfielder'
  | 'RightMidfielder'
  | 'AttackingMidfielder'
  | 'Forward'

export interface Player {
  id: string
  name: string
  age: number
  xCoordinate: number
  yCoordinate: number
  position: PlayerPosition
  createdAt: string
  updatedAt: string
}

export interface Team {
  name: string
  formation: string
  players: Player[]
}

export interface AuthResponse {
  id: string
  email: string
  displayName: string
  token: string
}

export interface PlayerInput {
  name: string
  age: number
  xCoordinate: number
  yCoordinate: number
}

export interface TeamConfirmation {
  formation: string
  players: Array<{
    name: string
    position: string
  }>
  confirmedAt: string
}
