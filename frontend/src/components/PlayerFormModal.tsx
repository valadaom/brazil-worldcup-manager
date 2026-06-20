import { useState } from 'react'
import type { FormEvent } from 'react'
import type { Player, PlayerInput } from '../types'

interface PlayerFormModalProps {
  player?: Player
  onClose: () => void
  onSubmit: (input: PlayerInput) => Promise<void>
}

export function PlayerFormModal({ player, onClose, onSubmit }: PlayerFormModalProps) {
  const [name, setName] = useState(player?.name ?? '')
  const [age, setAge] = useState(player?.age?.toString() ?? '24')
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setIsSaving(true)

    try {
      await onSubmit({
        name,
        age: Number(age),
        xCoordinate: player?.xCoordinate ?? 50,
        yCoordinate: player?.yCoordinate ?? 10,
      })
      onClose()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unable to save player.')
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <div className="modal-backdrop" role="presentation">
      <form className="modal" onSubmit={handleSubmit}>
        <h2>{player ? 'Edit player' : 'Create player'}</h2>
        <label>
          Name
          <input value={name} onChange={(event) => setName(event.target.value)} required />
        </label>
        <label>
          Age
          <input
            type="number"
            min="16"
            max="45"
            value={age}
            onChange={(event) => setAge(event.target.value)}
            required
          />
        </label>
        {error && <p className="error">{error}</p>}
        <div className="modal-actions">
          <button type="button" className="button secondary" onClick={onClose}>Cancel</button>
          <button type="submit" className="button primary" disabled={isSaving}>
            {isSaving ? 'Saving...' : 'Save player'}
          </button>
        </div>
      </form>
    </div>
  )
}
