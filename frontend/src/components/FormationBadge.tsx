interface FormationBadgeProps {
  teamName: string
  formation: string
  playerCount: number
}

export function FormationBadge({ teamName, formation, playerCount }: FormationBadgeProps) {
  return (
    <div className="formation-badge" aria-label={`${teamName} formation`}>
      <span>{teamName}</span>
      <strong>{formation}</strong>
      <small>{playerCount}/11 players</small>
    </div>
  )
}
