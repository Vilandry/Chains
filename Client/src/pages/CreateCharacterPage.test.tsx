import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { ApiError } from '../api';
import { mockAuth } from '../test/helpers';
import CreateCharacterPage from './CreateCharacterPage';

vi.mock('../AuthContext', () => ({ useAuth: vi.fn() }));

const createPlayer = vi.fn();

function renderPage() {
  render(
    <MemoryRouter>
      <CreateCharacterPage />
    </MemoryRouter>,
  );
  return userEvent.setup();
}

const value = (key: string) => screen.getByTestId(`${key}-value`).textContent;
const pointsLeft = () => screen.getByTestId('points-left').textContent;

describe('CreateCharacterPage', () => {
  beforeEach(() => {
    createPlayer.mockReset();
    mockAuth({ user: { userName: 'alice', email: 'alice@example.com', hasPlayer: false, roles: [] }, createPlayer, logout: vi.fn() });
  });

  it('starts every stat at 10 with 3 points to spend and an empty name', () => {
    renderPage();

    for (const key of ['strength', 'agility', 'constitution', 'charisma', 'intelligence']) {
      expect(value(key)).toBe('10');
    }
    expect(pointsLeft()).toBe('3');
    expect(screen.getByLabelText('Character name')).toHaveValue('');
  });

  it('cycles through portraits in both directions', async () => {
    const user = renderPage();

    await user.click(screen.getByRole('button', { name: 'Previous portrait' }));
    expect(screen.getByRole('img', { name: 'Portrait 12 of 12' })).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Next portrait' }));
    await user.click(screen.getByRole('button', { name: 'Next portrait' }));
    expect(screen.getByRole('img', { name: 'Portrait 2 of 12' })).toBeInTheDocument();
  });

  it('disables the arrows at the limits', async () => {
    const user = renderPage();
    const decreaseStrength = screen.getByRole('button', { name: 'Decrease Strength' });

    await user.click(decreaseStrength);
    await user.click(decreaseStrength);
    await user.click(decreaseStrength);
    expect(value('strength')).toBe('7');
    expect(decreaseStrength).toBeDisabled();
    expect(pointsLeft()).toBe('6');

    // Strength is already 7, so Agility may only go down to 8.
    const decreaseAgility = screen.getByRole('button', { name: 'Decrease Agility' });
    await user.click(decreaseAgility);
    await user.click(decreaseAgility);
    expect(value('agility')).toBe('8');
    expect(decreaseAgility).toBeDisabled();

    const increaseCharisma = screen.getByRole('button', { name: 'Increase Charisma' });
    for (let i = 0; i < 4; i++) await user.click(increaseCharisma);
    expect(value('charisma')).toBe('14');
    expect(increaseCharisma).toBeDisabled();
  });

  it('rejects names with numbers', async () => {
    const user = renderPage();
    await user.type(screen.getByLabelText('Character name'), 'Hero2');

    await user.click(screen.getByRole('button', { name: 'Create character' }));

    expect(screen.getByText(/Name may only contain letters/)).toBeInTheDocument();
    expect(createPlayer).not.toHaveBeenCalled();
  });

  it('refuses to submit with unspent points', async () => {
    const user = renderPage();

    await user.click(screen.getByRole('button', { name: 'Create character' }));

    expect(screen.getByText('You still have 3 point(s) to spend.')).toBeInTheDocument();
    expect(createPlayer).not.toHaveBeenCalled();
  });

  it('submits the name, portrait and stats', async () => {
    createPlayer.mockResolvedValue(undefined);
    const user = renderPage();

    await user.type(screen.getByLabelText('Character name'), "  Sir Bran O'Neil-Ash  ");
    await user.click(screen.getByRole('button', { name: 'Next portrait' }));
    for (let i = 0; i < 3; i++) await user.click(screen.getByRole('button', { name: 'Increase Strength' }));
    await user.click(screen.getByRole('button', { name: 'Create character' }));

    await waitFor(() =>
      expect(createPlayer).toHaveBeenCalledWith({
        name: "Sir Bran O'Neil-Ash",
        portraitIndex: 1,
        strength: 13,
        agility: 10,
        constitution: 10,
        charisma: 10,
        intelligence: 10,
      }),
    );
  });

  it('shows server-side errors', async () => {
    createPlayer.mockRejectedValue(new ApiError(400, { name: ['This name is already taken.'] }, 'invalid'));
    const user = renderPage();
    await user.type(screen.getByLabelText('Character name'), 'Aragorn');

    for (let i = 0; i < 3; i++) await user.click(screen.getByRole('button', { name: 'Increase Strength' }));
    await user.click(screen.getByRole('button', { name: 'Create character' }));

    expect(await screen.findByText('This name is already taken.')).toBeInTheDocument();
  });
});
