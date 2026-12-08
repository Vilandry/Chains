import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ApiError } from '../api';
import { mockAuth } from '../test/helpers';
import LoginPage from './LoginPage';

vi.mock('../AuthContext', () => ({ useAuth: vi.fn() }));

const login = vi.fn();

function renderPage() {
  render(
    <MemoryRouter>
      <LoginPage />
    </MemoryRouter>,
  );
  return userEvent.setup();
}

describe('LoginPage', () => {
  beforeEach(() => {
    login.mockReset();
    mockAuth({ login });
  });

  it('requires both fields before calling the API', async () => {
    const user = renderPage();

    await user.click(screen.getByRole('button', { name: 'Log in' }));

    expect(screen.getByText('Enter your username or email.')).toBeInTheDocument();
    expect(screen.getByText('Enter your password.')).toBeInTheDocument();
    expect(login).not.toHaveBeenCalled();
  });

  it('submits the identifier and password', async () => {
    login.mockResolvedValue(undefined);
    const user = renderPage();

    await user.type(screen.getByLabelText('Username or email'), 'alice');
    await user.type(screen.getByLabelText('Password'), 'correct-horse-battery');
    await user.click(screen.getByRole('button', { name: 'Log in' }));

    await waitFor(() =>
      expect(login).toHaveBeenCalledWith({
        identifier: 'alice',
        password: 'correct-horse-battery',
        rememberMe: false,
      }),
    );
  });

  it('shows the server error for invalid credentials', async () => {
    login.mockRejectedValue(new ApiError(401, {}, 'Invalid credentials.'));
    const user = renderPage();

    await user.type(screen.getByLabelText('Username or email'), 'alice');
    await user.type(screen.getByLabelText('Password'), 'wrong');
    await user.click(screen.getByRole('button', { name: 'Log in' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Invalid credentials.');
  });
});
