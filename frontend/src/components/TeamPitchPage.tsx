import { useCallback, useEffect, useState } from 'react'
import { api } from '../api/client'
import { useAuth } from '../auth/useAuth'
import type { Player, PlayerInput, Team } from '../types'
import { calculateFormation, positionFromCoordinates } from '../utils/positionMapper'
import { FootballPitch } from './FootballPitch'
import { FormationBadge } from './FormationBadge'
import { PlayerFormModal } from './PlayerFormModal'

export function TeamPitchPage() {
  const { user, logout } = useAuth()
  const [team, setTeam] = useState<Team | null>(null)
  const [draggedPlayerId, setDraggedPlayerId] = useState<string | null>(null)
  const [editingPlayer, setEditingPlayer] = useState<Player | undefined>()
  const [isModalOpen, setIsModalOpen] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [successMessage, setSuccessMessage] = useState<string | null>(null)
  const [isConfirming, setIsConfirming] = useState(false)

  const token = user?.token ?? ''

  const loadTeam = useCallback(async () => {
    if (!token) {
      return
    }

    try {
      setTeam(await api.getTeam(token))
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unable to load team.')
    }
  }, [token])

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    void loadTeam()
  }, [loadTeam])

  async function handleSavePlayer(input: PlayerInput) {
    if (editingPlayer) {
      await api.updatePlayer(editingPlayer.id, input, token)
    } else {
      await api.createPlayer(input, token)
    }

    await loadTeam()
  }

  function applyOptimisticMove(currentTeam: Team, playerId: string, xCoordinate: number, yCoordinate: number): Team {
    const players = currentTeam.players.map((player) => {
      if (player.id !== playerId) {
        return player
      }

      return {
        ...player,
        xCoordinate,
        yCoordinate,
        position: positionFromCoordinates(xCoordinate, yCoordinate),
      }
    })

    return {
      ...currentTeam,
      players,
      formation: calculateFormation(players),
    }
  }

  async function handleDropPlayer(player: Player, xCoordinate: number, yCoordinate: number) {
    setError(null)

    const snapshot = team
    if (snapshot) {
      setTeam(applyOptimisticMove(snapshot, player.id, xCoordinate, yCoordinate))
    }

    try {
      await api.updatePlayer(player.id, {
        name: player.name,
        age: player.age,
        xCoordinate,
        yCoordinate,
      }, token)

      const freshTeam = await api.getTeam(token)
      setTeam(freshTeam)
    } catch (err) {
      if (snapshot) {
        setTeam(snapshot)
      }
      setError(err instanceof Error ? err.message : 'Unable to move player.')
    }
  }

  async function handleDeletePlayer(player: Player) {
    setError(null)

    try {
      await api.deletePlayer(player.id, token)
      await loadTeam()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unable to delete player.')
    }
  }

  async function handleConfirmTeam() {
    setError(null)
    setSuccessMessage(null)
    setIsConfirming(true)

    try {
      const confirmation = await api.confirmTeam(token)
      setSuccessMessage(`Lineup confirmed as ${confirmation.formation}.`)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unable to confirm team.')
    } finally {
      setIsConfirming(false)
    }
  }

  function openCreateModal() {
    setEditingPlayer(undefined)
    setIsModalOpen(true)
  }

  function openEditModal(player: Player) {
    setEditingPlayer(player)
    setIsModalOpen(true)
  }

  return (
    <main className="team-page">
      <div className="team-layout">
        {team ? (
          <FootballPitch
            players={team.players}
            draggedPlayerId={draggedPlayerId}
            onDragStart={setDraggedPlayerId}
            onDragEnd={() => setDraggedPlayerId(null)}
            onDropPlayer={handleDropPlayer}
            onEdit={openEditModal}
            onDelete={handleDeletePlayer}
          />
        ) : (
          <div className="pitch-loading">Loading Brazil...</div>
        )}

        <aside className="team-sidebar">
          {team && (
            <FormationBadge
              teamName={team.name}
              formation={team.formation}
              playerCount={team.players.length}
            />
          )}
          <button
            type="button"
            className="button primary"
            onClick={handleConfirmTeam}
            disabled={(team?.players.length ?? 0) !== 11 || isConfirming}
          >
            {isConfirming ? 'Confirming...' : 'Confirm lineup'}
          </button>
          <button
            type="button"
            className="button primary"
            onClick={openCreateModal}
            disabled={(team?.players.length ?? 0) >= 11}
          >
            Add player
          </button>
          <button type="button" className="button secondary" onClick={logout}>
            Logout
          </button>
          {successMessage && <p className="sidebar-success">{successMessage}</p>}
          {error && <p className="sidebar-error">{error}</p>}
        </aside>
      </div>

      {isModalOpen && (
        <PlayerFormModal
          player={editingPlayer}
          onClose={() => setIsModalOpen(false)}
          onSubmit={handleSavePlayer}
        />
      )}
    </main>
  )
}
