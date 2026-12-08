import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ApiError } from '../api';
import { mockAuth } from '../test/helpers';
import RegisterPage from './RegisterPage';

vi.mock('../AuthContext', () => ({ useAuth: vi.fn() }));

const register = vi.fn();

function renderPage() {
  render(
    <MemoryRouter>
      <RegisterPage />
    </MemoryRouter>,
  );
  return userEvent.setup();
}

async function fillValidForm(user: ReturnType<typeof userEvent.setup>) {
  await user.type(screen.getByLabelText('Username'), 'alice');
  await user.type(screen.getByLabelText('Email'), 'alice@example.com');
  await user.type(screen.getByLabelText('Confirm email'), 'alice@example.com');
  await user.type(screen.getByLabelText('Password'), 'correct-horse-battery');
  await user.type(screen.getByLabelText('Confirm password'), 'correct-horse-battery');
  await user.click(screen.getByLabelText('I accept the terms and conditions'));
}

describe('RegisterPage', () => {
  beforeEach(() => {
    register.mockReset();
    mockAuth({ register });
  });

  it('shows all required fields', () => {
    renderPage();

    for (const label of ['Username', 'Email', 'Confirm email', 'Password', 'Confirm password']) {
      expect(screen.getByLabelText(label)).toBeInTheDocument();
    }
    expect(screen.getByLabelText('I accept the terms and conditions')).toBeInTheDocument();
  });

  it('shows validation errors and does not call the API for an empty form', async () => {
    const user = renderPage();

    await user.click(screen.getByRole('button', { name: 'Register' }));

    expect(screen.getByText('You must accept the terms and conditions.')).toBeInTheDocument();
    expect(register).not.toHaveBeenCalled();
  });

  it('flags mismatched passwords', async () => {
    const user = renderPage();
    await fillValidForm(user);
    await user.clear(screen.getByLabelText('Confirm password'));
    await user.type(screen.getByLabelText('Confirm password'), 'something-else-1');

    await user.click(screen.getByRole('button', { name: 'Register' }));

    expect(screen.getByText('Passwords do not match.')).toBeInTheDocument();
    expect(register).not.toHaveBeenCalled();
  });

  it('submits valid values to the API', async () => {
    register.mockResolvedValue(undefined);
    const user = renderPage();
    await fillValidForm(user);

    await user.click(screen.getByRole('button', { name: 'Register' }));

    await waitFor(() =>
      expect(register).toHaveBeenCalledWith({
        userName: 'alice',
        email: 'alice@example.com',
        confirmEmail: 'alice@example.com',
        password: 'correct-horse-battery',
        confirmPassword: 'correct-horse-battery',
        acceptTerms: true,
      }),
    );
  });

  it('shows server-side field errors', async () => {
    register.mockRejectedValue(new ApiError(400, { userName: ['Username is already taken.'] }, 'invalid'));
    const user = renderPage();
    await fillValidForm(user);

    await user.click(screen.getByRole('button', { name: 'Register' }));

    expect(await screen.findByText('Username is already taken.')).toBeInTheDocument();
  });

  it('shows a general error when the server is unreachable', async () => {
    register.mockRejectedValue(new ApiError(0, {}, 'Could not reach the server. Please try again.'));
    const user = renderPage();
    await fillValidForm(user);

    await user.click(screen.getByRole('button', { name: 'Register' }));

    expect(await screen.findByRole('alert')).toHaveTextContent('Could not reach the server');
  });
});
