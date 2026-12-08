import type { ReactElement } from 'react';
import Container from 'react-bootstrap/Container';
import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './AuthContext';
import HomePage from './pages/HomePage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import CreateCharacterPage from './pages/CreateCharacterPage';

// Signed-in users have no reason to see the login or register forms.
function GuestOnly({ children }: { children: ReactElement }) {
  const { user } = useAuth();
  return user ? <Navigate to="/" replace /> : children;
}

// Character creation is only for signed-in users who don't have a character yet.
function NeedsCharacter({ children }: { children: ReactElement }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  return user.hasPlayer ? <Navigate to="/" replace /> : children;
}

// Routes:
//   /                 landing page, or the game for signed-in users with a character
//   /login, /register  only for guests
//   /create-character step 2 of registration, only for signed-in users without a character
export default function App() {
  const { loading } = useAuth();

  // Wait for the session check, so a signed-in user doesn't see the login page flash up first.
  if (loading) {
    return <Container className="py-5">Loading...</Container>;
  }

  return (
    <Routes>
      <Route path="/" element={<HomePage />} />
      <Route path="/login" element={<GuestOnly><LoginPage /></GuestOnly>} />
      <Route path="/register" element={<GuestOnly><RegisterPage /></GuestOnly>} />
      <Route path="/create-character" element={<NeedsCharacter><CreateCharacterPage /></NeedsCharacter>} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
