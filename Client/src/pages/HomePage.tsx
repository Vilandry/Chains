import Container from 'react-bootstrap/Container';
import { Navigate } from 'react-router-dom';
import { useAuth } from '../AuthContext';
import ButtonLink from '../components/ButtonLink';
import GamePage from './GamePage';

export default function HomePage() {
  const { user } = useAuth();

  // A signed-in user can't play without a character, so send them to step 2 of registration.
  if (user && !user.hasPlayer) {
    return <Navigate to="/create-character" replace />;
  }

  if (user) {
    return <GamePage />;
  }

  return (
    <Container as="main" className="py-5">
      <h1 className="display-5">Chains</h1>

      <p className="lead">A text-based game of loose alliances.</p>
      <ButtonLink to="/login" variant="primary" className="me-2">
        Log in
      </ButtonLink>
      <ButtonLink to="/register" variant="outline-primary">
        Register
      </ButtonLink>
    </Container>
  );
}
