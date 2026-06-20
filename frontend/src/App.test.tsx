import { render, screen } from '@testing-library/react'
import { beforeEach, expect, test } from 'vitest'
import App from './App'

beforeEach(() => {
  localStorage.clear()
})

test('renders the demo coach login page', () => {
  render(<App />)

  expect(screen.getByRole('heading', { name: /manage brazil's starting eleven/i })).toBeInTheDocument()
  expect(screen.getByDisplayValue('coach@brazil.test')).toBeInTheDocument()
})
