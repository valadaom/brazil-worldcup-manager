import { AuthProvider } from './auth/AuthContext'
import { useAuth } from './auth/useAuth'
import { LoginPage } from './components/LoginPage'
import { TeamPitchPage } from './components/TeamPitchPage'

function App() {
  return (
    <AuthProvider>
      <AppContent />
    </AuthProvider>
  )
}

function AppContent() {
  const { user } = useAuth()

  return user ? <TeamPitchPage /> : <LoginPage />
}

export default App
