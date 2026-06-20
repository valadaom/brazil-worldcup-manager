import type { DragEvent } from 'react'
import type { Player } from '../types'
import { PlayerCard } from './PlayerCard'

interface FootballPitchProps {
  players: Player[]
  draggedPlayerId: string | null
  onDragStart: (playerId: string) => void
  onDragEnd: () => void
  onDropPlayer: (player: Player, xCoordinate: number, yCoordinate: number) => Promise<void>
  onEdit: (player: Player) => void
  onDelete: (player: Player) => void
}

export function FootballPitch({
  players,
  draggedPlayerId,
  onDragStart,
  onDragEnd,
  onDropPlayer,
  onEdit,
  onDelete,
}: FootballPitchProps) {
  async function handleDrop(event: DragEvent<HTMLDivElement>) {
    event.preventDefault()

    const playerId = event.dataTransfer.getData('text/plain') || draggedPlayerId
    const player = players.find((current) => current.id === playerId)
    if (!player) {
      onDragEnd()
      return
    }

    const bounds = event.currentTarget.getBoundingClientRect()
    const xCoordinate = clamp(((event.clientX - bounds.left) / bounds.width) * 100)
    const yCoordinate = clamp(((event.clientY - bounds.top) / bounds.height) * 100)

    void onDropPlayer(player, xCoordinate, yCoordinate)
    onDragEnd()
  }

  return (
    <section
      className="football-pitch"
      aria-label="Brazil tactical pitch"
      onDragOver={(event) => event.preventDefault()}
      onDrop={handleDrop}
    >
      <div className="pitch-line halfway-line" />
      <div className="pitch-line center-circle" />
      <div className="pitch-box defensive-box" />
      <div className="pitch-box offensive-box" />
      {players.map((player) => (
        <PlayerCard
          key={player.id}
          player={player}
          isDragging={draggedPlayerId === player.id}
          onDragStart={onDragStart}
          onEdit={onEdit}
          onDelete={onDelete}
        />
      ))}
    </section>
  )
}

function clamp(value: number) {
  return Math.min(100, Math.max(0, Number(value.toFixed(2))))
}
