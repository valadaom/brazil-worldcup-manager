import type { MouseEvent } from 'react'
import type { Player } from '../types'

interface PlayerCardProps {
  player: Player
  isDragging: boolean
  onDragStart: (playerId: string) => void
  onEdit: (player: Player) => void
  onDelete: (player: Player) => void
}

const positionLabels: Record<Player['position'], string> = {
  Goalkeeper: 'GK',
  CenterBack: 'CB',
  LeftBack: 'LB',
  RightBack: 'RB',
  DefensiveMidfielder: 'DM',
  LeftMidfielder: 'LM',
  RightMidfielder: 'RM',
  AttackingMidfielder: 'AM',
  Forward: 'FW',
}

function stopCardDrag(event: MouseEvent) {
  event.stopPropagation()
}

export function PlayerCard({ player, isDragging, onDragStart, onEdit, onDelete }: PlayerCardProps) {
  return (
    <article
      className={`player-card ${isDragging ? 'dragging' : ''}`}
      draggable
      onDragStart={(event) => {
        event.dataTransfer.effectAllowed = 'move'
        event.dataTransfer.setData('text/plain', player.id)
        onDragStart(player.id)
      }}
      style={{
        left: `${player.xCoordinate}%`,
        top: `${player.yCoordinate}%`,
      }}
    >
      <div className="player-card-top">
        <span className="player-card-position">{positionLabels[player.position]}</span>
        <div className="player-card-actions">
          <button
            type="button"
            className="player-card-icon-button"
            aria-label={`Edit ${player.name}`}
            onMouseDown={stopCardDrag}
            onClick={() => onEdit(player)}
          >
            <svg viewBox="0 0 24 24" aria-hidden="true">
              <path d="M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25zm2.92 2.83H5v-.92l9.06-9.06.92.92L5.92 20.08zM20.71 7.04a1 1 0 0 0 0-1.41l-2.34-2.34a1 1 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83z" />
            </svg>
          </button>
          <button
            type="button"
            className="player-card-icon-button player-card-icon-button-danger"
            aria-label={`Delete ${player.name}`}
            onMouseDown={stopCardDrag}
            onClick={() => onDelete(player)}
          >
            <svg viewBox="0 0 24 24" aria-hidden="true">
              <path d="M6 19c0 1.1.9 2 2 2h8c1.1 0 2-.9 2-2V7H6v12zM19 4h-3.5l-1-1h-5l-1 1H5v2h14V4z" />
            </svg>
          </button>
        </div>
      </div>
      <h3 title={player.name}>{player.name}</h3>
      <p>{player.age}y</p>
    </article>
  )
}
