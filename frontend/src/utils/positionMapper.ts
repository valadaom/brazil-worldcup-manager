import type { Player, PlayerPosition } from '../types'

export function positionFromCoordinates(xCoordinate: number, yCoordinate: number): PlayerPosition {
  if (yCoordinate >= 85 && xCoordinate >= 35 && xCoordinate <= 65) {
    return 'Goalkeeper'
  }

  if (yCoordinate >= 65) {
    if (xCoordinate < 25) return 'LeftBack'
    if (xCoordinate > 75) return 'RightBack'
    return 'CenterBack'
  }

  if (yCoordinate >= 40) {
    if (xCoordinate < 25) return 'LeftMidfielder'
    if (xCoordinate > 75) return 'RightMidfielder'
    return 'DefensiveMidfielder'
  }

  return yCoordinate >= 25 ? 'AttackingMidfielder' : 'Forward'
}

export function calculateFormation(players: Player[]): string {
  const defenders = players.filter((player) =>
    ['LeftBack', 'CenterBack', 'RightBack'].includes(player.position),
  ).length

  const midfielders = players.filter((player) =>
    player.position.includes('Midfielder'),
  ).length

  const forwards = players.filter((player) => player.position === 'Forward').length

  return `${defenders}-${midfielders}-${forwards}`
}
