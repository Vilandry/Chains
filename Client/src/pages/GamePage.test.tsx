import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import { expectTooltip, item, mockAuth } from '../test/helpers';
import GamePage from './GamePage';
import type { Building, BuildingSummary, Combat, Creature, GameState, Loot } from '../types';

vi.mock('../AuthContext', () => ({ useAuth: vi.fn() }));
vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return { ...actual, api: {
    gameState: vi.fn(), move: vi.fn(), rest: vi.fn(), gather: vi.fn(), camp: vi.fn(), consume: vi.fn(), inventory: vi.fn(), combat: vi.fn(), startCombat: vi.fn(),
    building: vi.fn(), enterBuilding: vi.fn(), leaveBuilding: vi.fn(), attack: vi.fn(),
    loot: vi.fn(), takeLoot: vi.fn(), takeAllLoot: vi.fn(), leaveLoot: vi.fn(),
    dig: vi.fn(), digFinds: vi.fn(), takeDug: vi.fn(), leaveDig: vi.fn(), moveItem: vi.fn(),
    quest: vi.fn(async () => null), acceptQuest: vi.fn(), teleportToDungeon: vi.fn(),
    enterDungeon: vi.fn(), leaveDungeon: vi.fn(), returnToTavern: vi.fn(),
  } };
});

function makeState(overrides: Partial<GameState> = {}): GameState {
  return {
    player: {
      name: 'Aragorn', portraitIndex: 0, level: 1,
      hp: 80, maxHp: 100, energy: 60, nourishment: 50, hydration: 40, maxVital: 100,
    },
    tile: { x: 2, y: 0, type: 'Wilderness', challengeRating: 1 },
    happening: 'It is peaceful here now.',
    surroundings: [
      { direction: 'North', type: null, wall: false, canMove: false },
      { direction: 'East', type: null, wall: false, canMove: false },
      { direction: 'South', type: 'Wilderness', wall: false, canMove: true },
      { direction: 'West', type: 'City', wall: true, canMove: false },
    ],
    players: [],
    creatures: [],
    buildings: [],
    inCombat: false,
    hasLoot: false,
    roadSigns: [],
    terrain: '',
    effects: [],
    ...overrides,
  };
}

function creature(fields: Partial<Creature>): Creature {
  return {
    id: 1, name: 'Goblin', type: 'Goblin', hostility: 'Neutral', challengeRating: 1, hp: 10, maxHp: 10,
    imageKey: 'goblin-1', beingFought: false, ...fields,
  };
}

const INN: BuildingSummary = { id: 2, name: 'Inn', type: 'Tavern', isVendor: true };

function makeBuilding(): Building {
  return {
    id: 2, name: 'Inn', type: 'Tavern', tier: 1, isVendor: true, purse: 5, wares: [], buyBack: [], sellOffers: [],
    inventory: { equipped: [], backpack: [], carriedWeight: 0, carryCapacity: 390, overencumbered: false, backpackSize: 64 },
  };
}

function makeCombat(): Combat {
  return {
    status: 'Active',
    hero: { name: 'Aragorn', portraitIndex: 0, level: 1, hp: 80, maxHp: 100, energy: 60, nourishment: 50, hydration: 40,
      maxVital: 100, defense: 2, weaponDamage: 3, weaponName: 'Dagger', attackModifier: 0, effects: [] },
    foe: { id: 7, name: 'Goblin', type: 'Goblin', hostility: 'Neutral', challengeRating: 1, hp: 10, maxHp: 10,
      morale: 100, fullMorale: 100, imageKey: 'goblin-1', effects: [] },
    log: ['You attack the goblin.'],
    rewards: null,
  };
}

async function renderPage() {
  render(<GamePage />);
  await screen.findByText('Aragorn');
  return userEvent.setup();
}

describe('GamePage', () => {
  beforeEach(() => {
    vi.mocked(api.gameState).mockReset().mockResolvedValue(makeState());
    vi.mocked(api.move).mockReset();
    mockAuth({ logout: vi.fn() });
    vi.mocked(api.inventory).mockReset().mockResolvedValue({
      equipped: [], backpack: [], carriedWeight: 0, carryCapacity: 390, overencumbered: false, backpackSize: 64,
    });
  });

  it('attacks a creature on the tile and switches to the combat screen', async () => {
    const goblin = creature({ id: 7 });
    vi.mocked(api.gameState).mockResolvedValue(makeState({ creatures: [goblin] }));
    vi.mocked(api.startCombat).mockResolvedValue(makeCombat());
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Attack the goblin' }));

    expect(api.startCombat).toHaveBeenCalledWith(7);
    expect(await screen.findByRole('button', { name: 'Main hand attack' })).toBeInTheDocument();
    expect(screen.queryByRole('navigation', { name: 'Movement' })).not.toBeInTheDocument();
  });

  it('goes to the fight when a hostile creature attacks instead of letting the player move', async () => {
    const fight = { ...makeCombat(), log: ['The goblin attacks you!', 'The goblin hits you for 3.'] };
    vi.mocked(api.move).mockRejectedValue(
      new ApiError(409, {}, 'The goblin attacks you!', { message: 'The goblin attacks you!', ambushed: true, combat: fight }));
    const user = await renderPage();

    await user.keyboard('{ArrowDown}');

    expect(await screen.findByRole('button', { name: 'Main hand attack' })).toBeInTheDocument();
    expect(screen.getByText('The goblin hits you for 3.')).toBeInTheDocument();
    expect(screen.queryByRole('navigation', { name: 'Movement' })).not.toBeInTheDocument();
  });

  it('cannot attack a creature someone else is fighting', async () => {
    const goblin = creature({ id: 7, beingFought: true });
    vi.mocked(api.gameState).mockResolvedValue(makeState({ creatures: [goblin] }));
    await renderPage();

    expect(screen.queryByRole('button', { name: 'Attack the goblin' })).not.toBeInTheDocument();
    expect(screen.getByText('Someone else is fighting it.')).toBeInTheDocument();
  });

  it('goes straight back into a fight that is still on', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({ inCombat: true }));
    vi.mocked(api.combat).mockResolvedValue(makeCombat());
    render(<GamePage />);

    expect(await screen.findByRole('button', { name: 'Main hand attack' })).toBeInTheDocument();
  });

  it('rests on the spot and says how much HP came back', async () => {
    const rested = makeState();
    rested.player = { ...rested.player, hp: 85, nourishment: 45, hydration: 35 };
    vi.mocked(api.rest).mockResolvedValue(rested);
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Rest' }));

    expect(api.rest).toHaveBeenCalled();
    expect(await screen.findByText('You rest for a while and recover 5 HP.')).toBeInTheDocument();
    expect(screen.getByRole('progressbar', { name: 'Health' })).toHaveAttribute('aria-valuenow', '85');
  });

  it("shows why resting isn't possible", async () => {
    vi.mocked(api.rest).mockRejectedValue(new ApiError(400, {}, 'You are already fully rested.'));
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Rest' }));

    expect(await screen.findByText('You are already fully rested.')).toBeInTheDocument();
  });

  it('gathers on the spot and says what was found', async () => {
    const gathered = makeState(); // before: 60 energy, 50 nourishment, 40 hydration
    gathered.player = { ...gathered.player, energy: 57, nourishment: 58, hydration: 43 };
    vi.mocked(api.gather).mockResolvedValue({ state: gathered, firewood: false, firewoodLeft: false });
    const user = await renderPage();

    const button = screen.getByRole('button', { name: 'Gather' });
    expect(button).toHaveClass('gather');
    await user.click(button);

    expect(api.gather).toHaveBeenCalled();
    expect(await screen.findByText('You search the area and find 8 food and 3 water.')).toBeInTheDocument();
    expect(screen.getByRole('progressbar', { name: 'Nourishment' })).toHaveAttribute('aria-valuenow', '58');
  });

  describe('digging', () => {
    const EMPTY_INVENTORY = { equipped: [], backpack: [], carriedWeight: 0, carryCapacity: 390, overencumbered: false, backpackSize: 64 };
    const COIN = item({ id: 7, name: 'Ancient Coin', imageKey: 'ancient-coin' });

    it('digs from the bottom right of the wheel and says when nothing turns up', async () => {
      vi.mocked(api.dig).mockResolvedValue({
        outcome: 'Nothing', message: 'You dig for a while, but find nothing.',
        finds: { items: [], inventory: EMPTY_INVENTORY, energy: 50 },
      });
      const user = await renderPage();

      const button = screen.getByRole('button', { name: 'Dig' });
      expect(button).toHaveClass('dig');
      await user.click(button);

      expect(await screen.findByText('You dig for a while, but find nothing.')).toBeInTheDocument();
      expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
    });

    it('opens the dig window on finds, takes one, and leaves the rest on closing', async () => {
      const finds = { items: [{ id: 3, quantity: 2, treasure: true, item: COIN }], inventory: EMPTY_INVENTORY, energy: 50 };
      vi.mocked(api.dig).mockResolvedValue({ outcome: 'Treasure', message: 'Someone buried things here!', finds });
      vi.mocked(api.takeDug).mockResolvedValue({ ...finds, items: [] });
      vi.mocked(api.leaveDig).mockResolvedValue(null);
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Dig' }));
      const dialog = await screen.findByRole('dialog', { name: 'Digging' });
      await user.dblClick(within(dialog).getByTestId('item-dug-3'));

      expect(api.takeDug).toHaveBeenCalledWith(3, undefined);
      await user.click(await within(dialog).findByRole('button', { name: 'Done' }));
      expect(api.leaveDig).toHaveBeenCalled();
      await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument());
    });
  });

  it('says so when gathering finds nothing', async () => {
    const gathered = makeState();
    gathered.player = { ...gathered.player, energy: 59 };
    vi.mocked(api.gather).mockResolvedValue({ state: gathered, firewood: false, firewoodLeft: false });
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Gather' }));

    expect(await screen.findByText('You search the area but find nothing to eat or drink.')).toBeInTheDocument();
  });

  it('says only what was found, water alone in a city', async () => {
    const gathered = makeState();
    gathered.player = { ...gathered.player, hydration: 100 };
    vi.mocked(api.gather).mockResolvedValue({ state: gathered, firewood: false, firewoodLeft: false });
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Gather' }));

    expect(await screen.findByText('You search the area and find 60 water.')).toBeInTheDocument();
  });

  it("shows why gathering isn't possible", async () => {
    vi.mocked(api.gather).mockRejectedValue(new ApiError(400, {}, 'You are too tired for gathering. Rest first.'));
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Gather' }));

    expect(await screen.findByText('You are too tired for gathering. Rest first.')).toBeInTheDocument();
  });

  it('tells when gathering found firewood too', async () => {
    const gathered = makeState();
    gathered.player = { ...gathered.player, nourishment: 52, hydration: 41 };
    vi.mocked(api.gather).mockResolvedValue({ state: gathered, firewood: true, firewoodLeft: false });
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Gather' }));

    expect(await screen.findByText('You search the area and find 2 food, 1 water and a bundle of firewood.')).toBeInTheDocument();
  });

  it('tells when firewood had to be left for a full backpack', async () => {
    vi.mocked(api.gather).mockResolvedValue({ state: makeState(), firewood: false, firewoodLeft: true });
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Gather' }));

    expect(await screen.findByText(
      'You search the area but find nothing to eat or drink. You find firewood too, but your backpack is full.')).toBeInTheDocument();
  });

  describe('camping', () => {
    const APPLE = item({ id: 33, name: 'Apple', imageKey: 'apple', itemType: 'Ration', nourishmentValue: 2, hydrationValue: 2 });
    const CAMP_KIT = {
      equipped: [], carriedWeight: 0, carryCapacity: 390, overencumbered: false, backpackSize: 64,
      backpack: [
        { id: 1, backpackCell: 0, quantity: 3, item: item({ id: 173, name: 'Firewood', imageKey: 'firewood', itemType: 'Consumable' }) },
        { id: 2, backpackCell: 1, quantity: 1, item: item({ id: 174, name: 'Camp Supplies', itemType: 'Loot' }) },
        { id: 3, backpackCell: 2, quantity: 5, item: APPLE },
      ],
    };

    beforeEach(() => {
      vi.mocked(api.inventory).mockResolvedValue(CAMP_KIT);
    });

    it('opens the camp window from the Camp button, and Back closes it without camping', async () => {
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Camp' }));
      expect(await screen.findByRole('dialog', { name: 'Make camp' })).toBeInTheDocument();
      await user.click(screen.getByRole('button', { name: 'Back' }));

      await waitFor(() => expect(screen.queryByRole('dialog', { name: 'Make camp' })).not.toBeInTheDocument());
      expect(api.camp).not.toHaveBeenCalled();
    });

    it('camps with the chosen meal, then shows the new stats and says so', async () => {
      const after = makeState();
      after.player = { ...after.player, energy: 100, nourishment: 100, hydration: 100 };
      vi.mocked(api.camp).mockResolvedValue(after);
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Camp' }));
      await user.click(await screen.findByRole('img', { name: 'Apple' }));
      await user.click(screen.getByRole('button', { name: 'Proceed' }));

      expect(api.camp).toHaveBeenCalledWith([3]);
      expect(await screen.findByText('You make camp and sleep by the fire after a meal of Apple. You wake up fully rested.'))
        .toBeInTheDocument();
      expect(screen.queryByRole('dialog', { name: 'Make camp' })).not.toBeInTheDocument();
      expect(screen.getByRole('progressbar', { name: 'Energy' })).toHaveAttribute('aria-valuenow', '100');
    });

    it('opens the camp window when firewood is clicked in the character window', async () => {
      const user = await renderPage();
      await user.click(screen.getByRole('button', { name: /character window/ }));

      await user.click(await screen.findByRole('img', { name: 'Firewood' }));

      expect(await screen.findByRole('dialog', { name: 'Make camp' })).toBeInTheDocument();
      expect(screen.queryByRole('dialog', { name: 'Aragorn' })).not.toBeInTheDocument();
      expect(api.consume).not.toHaveBeenCalled();
    });

    it('keeps the arrow keys still while the camp window is open', async () => {
      vi.mocked(api.move).mockResolvedValue(makeState());
      const user = await renderPage();
      await user.click(screen.getByRole('button', { name: 'Camp' }));
      await screen.findByRole('dialog', { name: 'Make camp' });

      await user.keyboard('{ArrowDown}');

      expect(api.move).not.toHaveBeenCalled();
    });
  });

  it('opens the character window from the portrait, and the arrow keys stay still while it is open', async () => {
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: "Open Aragorn's character window" }));
    expect(await screen.findByRole('dialog', { name: 'Aragorn' })).toBeInTheDocument();

    await user.keyboard('{ArrowDown}');
    expect(api.move).not.toHaveBeenCalled();

    await user.keyboard('{Escape}');
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
  });

  it('shows the four stat bars with their values', async () => {
    await renderPage();

    expect(screen.getByRole('progressbar', { name: 'Health' })).toHaveAttribute('aria-valuenow', '80');
    expect(screen.getByRole('progressbar', { name: 'Energy' })).toHaveAttribute('aria-valuenow', '60');
    expect(screen.getByRole('progressbar', { name: 'Nourishment' })).toHaveAttribute('aria-valuenow', '50');
    expect(screen.getByRole('progressbar', { name: 'Hydration' })).toHaveAttribute('aria-valuenow', '40');
  });

  it('explains each stat in a tooltip', async () => {
    const user = await renderPage();

    await expectTooltip(user, screen.getByText('HP'), 'Health Slowly regenerates over time. If it reaches 0, you die.');
    await expectTooltip(user, screen.getByText('EN'), 'Energy Slowly drains over time. If it reaches 0, you fall unconscious.');
    await expectTooltip(user, screen.getByText('NO'), /drains.*you die/);
    await expectTooltip(user, screen.getByText('HY'), /drains.*you die/);
  });

  it('describes the tile and what lies around it', async () => {
    await renderPage();

    expect(screen.getByText(/You are out in the wilderness/)).toBeInTheDocument();
    expect(screen.getByText('It is peaceful here now.')).toBeInTheDocument();
    expect(screen.getByText(/To the west, a wall blocks the way\./)).toBeInTheDocument();
    expect(screen.getByText(/To the south lies the wilderness\./)).toBeInTheDocument();
    expect(screen.getByText('There is nobody else here.')).toBeInTheDocument();
  });

  it('shows how dangerous the tile is', async () => {
    await renderPage();

    expect(screen.getByText('Danger 1')).toBeInTheDocument();
  });

  it('shows city tiles as safe', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({ tile: { x: 1, y: 0, type: 'City', challengeRating: 0 } }));
    await renderPage();

    expect(screen.getByText('Safe: city')).toBeInTheDocument();
    expect(screen.getByText(/You are inside the city walls/)).toBeInTheDocument();
  });

  it('lists other players and buildings', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({ players: ['Boromir', 'Gimli'], buildings: [INN] }));
    await renderPage();

    expect(screen.getByText('Also here: Boromir and Gimli.')).toBeInTheDocument();
    expect(screen.getByText('Buildings here: Inn.')).toBeInTheDocument();
  });

  it('shows what the server says is happening, e.g. a creature', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({
      happening: 'You see a goblin.',
      creatures: [creature({})],
    }));
    await renderPage();

    expect(screen.getByText('You see a goblin.')).toBeInTheDocument();
  });

  it('marks a creature in the middle of the move pad: yellow when neutral, red when hostile', async () => {
    const goblin = creature({});
    vi.mocked(api.gameState).mockResolvedValue(makeState({ creatures: [goblin] }));
    const { unmount } = render(<GamePage />);

    expect(await screen.findByRole('img', { name: 'A neutral goblin is here' })).toHaveClass('neutral');
    unmount();

    vi.mocked(api.gameState).mockResolvedValue(makeState({ creatures: [{ ...goblin, hostility: 'Hostile' }] }));
    render(<GamePage />);
    expect(await screen.findByRole('img', { name: 'A hostile goblin is here' })).toHaveClass('hostile');
  });

  it('shows no creature mark on an empty tile', async () => {
    await renderPage();

    expect(screen.queryByRole('img', { name: /is here/ })).not.toBeInTheDocument();
  });

  it('draws arrows that point onto a road brown', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({
      surroundings: [
        { direction: 'North', type: null, wall: false, canMove: false },
        { direction: 'East', type: 'Wilderness', wall: false, canMove: true },
        { direction: 'South', type: 'Road', wall: false, canMove: true },
        { direction: 'West', type: 'City', wall: true, canMove: false },
      ],
    }));
    await renderPage();

    const south = screen.getByRole('button', { name: 'Go south (road)' });
    expect(south).toHaveClass('to-road');
    expect(south).toBeEnabled();
    expect(screen.getByRole('button', { name: 'Go east' })).not.toHaveClass('to-road');
    expect(screen.getByText(/To the south lies the road\./)).toBeInTheDocument();
  });

  it('draws arrows that point towards a city green', async () => {
    await renderPage(); // the city lies west, behind a wall

    const west = screen.getByRole('button', { name: 'Go west (city)' });
    expect(west).toHaveClass('to-city');
    expect(west).toBeDisabled();
    expect(screen.getByRole('button', { name: 'Go south' })).not.toHaveClass('to-city');
  });

  it('draws arrows that point towards water blue, and never lets you walk there', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({
      surroundings: [
        { direction: 'North', type: 'Wilderness', wall: false, canMove: true },
        { direction: 'East', type: 'Wilderness', wall: false, canMove: true },
        { direction: 'South', type: 'Wilderness', wall: false, canMove: true },
        { direction: 'West', type: 'Water', wall: false, canMove: false },
      ],
    }));
    const user = await renderPage();

    const west = screen.getByRole('button', { name: 'Go west (water)' });
    expect(west).toHaveClass('to-water');
    expect(west).toBeDisabled();
    expect(screen.getByRole('button', { name: 'Go north' })).not.toHaveClass('to-water');
    expect(screen.getByText(/To the west lies open water\./)).toBeInTheDocument();
    await user.keyboard('{ArrowLeft}');
    expect(api.move).not.toHaveBeenCalled();
  });

  it('shows no picture where the place has none', async () => {
    await renderPage(); // the fixture tile has no picture key

    expect(screen.getByRole('img', { name: 'No picture for this place' })).toBeInTheDocument();
  });

  it('reads the road sign at a junction', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({
      tile: { x: 1, y: 1, type: 'Road', challengeRating: 1 },
      roadSigns: [
        { city: 'Westhold', distance: 1, direction: 'North' },
        { city: 'Eastgate', distance: 3, direction: 'East' },
      ],
    }));
    await renderPage();

    expect(screen.getByText(/You are on the road\./)).toBeInTheDocument();
    expect(screen.getByText(
      'You see a road sign: Westhold is 1 tile away to the north; Eastgate is 3 tiles away to the east.',
    )).toBeInTheDocument();
    expect(screen.getByText('Road, danger 1')).toBeInTheDocument();
  });

  it('tells what the land is like after what is happening', async () => {
    vi.mocked(api.gameState).mockResolvedValue(makeState({ terrain: 'The going is easy here. Food is scarce.' }));
    await renderPage();

    expect(screen.getByText('It is peaceful here now. The going is easy here. Food is scarce.')).toBeInTheDocument();
  });

  it('shows no road sign away from junctions', async () => {
    await renderPage();

    expect(screen.queryByText(/road sign/)).not.toBeInTheDocument();
  });

  it('only enables arrows for open directions', async () => {
    await renderPage();

    expect(screen.getByRole('button', { name: 'Go south' })).toBeEnabled();
    for (const name of ['Go north', 'Go east', 'Go west (city)']) {
      expect(screen.getByRole('button', { name })).toBeDisabled();
    }
  });

  it('moves when an arrow is clicked', async () => {
    vi.mocked(api.move).mockResolvedValue(makeState({ tile: { x: 2, y: 1, type: 'Wilderness', challengeRating: 4, imageKey: 'open-grassland' } }));
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Go south' }));

    expect(api.move).toHaveBeenCalledWith('South');
    expect(await screen.findByText('You walk south.')).toBeInTheDocument();
    expect(screen.getByRole('img', { name: 'Wilderness at (2, 1)' })).toBeInTheDocument();
  });

  it('moves with the arrow keys, but not into walls', async () => {
    vi.mocked(api.move).mockResolvedValue(makeState());
    const user = await renderPage();

    await user.keyboard('{ArrowLeft}');
    expect(api.move).not.toHaveBeenCalled();

    await user.keyboard('{ArrowDown}');
    await waitFor(() => expect(api.move).toHaveBeenCalledWith('South'));
  });

  it('shows why a move failed', async () => {
    vi.mocked(api.move).mockRejectedValue(new ApiError(400, {}, 'A wall blocks your way.'));
    const user = await renderPage();

    await user.click(screen.getByRole('button', { name: 'Go south' }));

    expect(await screen.findByText('A wall blocks your way.')).toBeInTheDocument();
  });

  describe('the way back', () => {
    // Walked south from (2, 0) onto (2, 1), with every way open.
    function arrived(overrides: Partial<GameState> = {}): GameState {
      return makeState({
        tile: { x: 2, y: 1, type: 'Wilderness', challengeRating: 1, imageKey: 'open-grassland' },
        surroundings: (['North', 'East', 'South', 'West'] as const).map((direction) => (
          { direction, type: 'Wilderness', wall: false, canMove: true })),
        ...overrides,
      });
    }

    function arrow(name: RegExp) {
      return screen.getByRole('button', { name });
    }

    async function walkSouth(state: GameState = arrived()) {
      vi.mocked(api.move).mockResolvedValue(state);
      vi.mocked(api.gameState).mockResolvedValue(state);
      const user = await renderPage();
      await user.click(arrow(/^Go south/));
      await screen.findByText('You walk south.');
      return user;
    }

    function expectWayBack(direction: 'north' | null) {
      for (const d of ['north', 'east', 'south', 'west']) {
        const button = arrow(new RegExp(`^Go ${d}`));
        if (d === direction) {
          expect(button).toHaveClass('btn-outline-secondary');
          expect(button).toHaveAccessibleName(`Go ${d}, the way you came`);
        } else {
          expect(button).toHaveClass('btn-secondary');
          expect(button).not.toHaveClass('btn-outline-secondary');
        }
      }
    }

    it('draws every arrow solid before the first step', async () => {
      await renderPage();

      expectWayBack(null);
    });

    it('outlines only the arrow back the way the player came', async () => {
      await walkSouth();

      expectWayBack('north');
    });

    it('still knows the way back after a fight', async () => {
      const goblin = creature({ id: 7 });
      const user = await walkSouth(arrived({ creatures: [goblin] }));
      vi.mocked(api.startCombat).mockResolvedValue(makeCombat());
      vi.mocked(api.attack).mockResolvedValue({ ...makeCombat(), status: 'Won', rewards: { experience: 1, gold: 2, healed: 3, loot: [] } });
      vi.mocked(api.leaveLoot).mockResolvedValue(null);

      await user.click(screen.getByRole('button', { name: 'Attack the goblin' }));
      await user.click(await screen.findByRole('button', { name: 'Main hand attack' }));
      await screen.findByText('Victory!');
      vi.mocked(api.gameState).mockResolvedValue(arrived());
      await user.click(screen.getByRole('button', { name: 'Back to the map' }));
      await screen.findByRole('navigation', { name: 'Movement' });

      expectWayBack('north');
    });

    it('still knows the way back after leaving a building', async () => {
      const user = await walkSouth(arrived({ buildings: [INN] }));
      vi.mocked(api.enterBuilding).mockResolvedValue(null);
      vi.mocked(api.building).mockResolvedValue(makeBuilding());
      vi.mocked(api.leaveBuilding).mockResolvedValue(null);

      vi.mocked(api.gameState).mockResolvedValue(arrived({ buildings: [INN], building: INN }));
      await user.click(screen.getByRole('button', { name: 'Enter Inn' }));
      await screen.findByRole('heading', { name: 'Inn' });
      vi.mocked(api.gameState).mockResolvedValue(arrived({ buildings: [INN] }));
      await user.click(screen.getByRole('button', { name: 'Leave' }));
      await screen.findByText('You leave Inn.');

      expectWayBack('north');
    });

    it('forgets the way back once the player is somewhere else, e.g. sent home after a defeat', async () => {
      const user = await walkSouth(arrived({ buildings: [INN] }));
      vi.mocked(api.enterBuilding).mockResolvedValue(null);
      vi.mocked(api.building).mockResolvedValue(makeBuilding());
      vi.mocked(api.leaveBuilding).mockResolvedValue(null);

      vi.mocked(api.gameState).mockResolvedValue(arrived({ buildings: [INN], building: INN }));
      await user.click(screen.getByRole('button', { name: 'Enter Inn' }));
      await screen.findByRole('heading', { name: 'Inn' });
      vi.mocked(api.gameState).mockResolvedValue(
        arrived({ tile: { x: 8, y: 5, type: 'City', challengeRating: 0, imageKey: 'open-grassland' } }));
      await user.click(screen.getByRole('button', { name: 'Leave' }));
      await screen.findByText('You leave Inn.');

      expectWayBack(null);
    });
  });

  describe('dungeons', () => {
    const OPENING = { id: 4, name: 'Goblin Warren', theme: 'Goblin' as const };
    const ROOM = { dungeonId: 4, name: 'Goblin Warren', theme: 'Goblin' as const, isEntry: true, isBossRoom: false, bossDefeated: false };
    const PASSAGE_SOUTH = [
      { direction: 'North' as const, type: null, wall: true, canMove: false },
      { direction: 'East' as const, type: null, wall: true, canMove: false },
      { direction: 'South' as const, type: null, wall: false, canMove: true },
      { direction: 'West' as const, type: null, wall: true, canMove: false },
    ];

    it('shows a dungeon opening here in the description, with a button to enter it', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ dungeon: OPENING }));
      vi.mocked(api.enterDungeon).mockReset().mockResolvedValue(null);
      const user = await renderPage();
      expect(screen.getByText(/You find the opening of a dungeon here: the goblin warren/)).toBeInTheDocument();

      vi.mocked(api.gameState).mockResolvedValue(makeState({ dungeonRoom: ROOM, surroundings: PASSAGE_SOUTH }));
      await user.click(screen.getByRole('button', { name: 'Enter Dungeon' }));

      expect(api.enterDungeon).toHaveBeenCalledWith(4);
      expect(await screen.findByText('You climb down into the goblin warren.')).toBeInTheDocument();
      expect(screen.getByText('Passages lead south.')).toBeInTheDocument();
      expect(screen.getByRole('button', { name: 'Leave the dungeon' })).toBeInTheDocument();
      expect(screen.getByRole('button', { name: 'Gather' })).toBeDisabled();
    });

    it('has no Enter Dungeon button where there is no dungeon to see', async () => {
      await renderPage();

      expect(screen.queryByRole('button', { name: 'Enter Dungeon' })).not.toBeInTheDocument();
    });

    it('offers the way back to the tavern once the boss is dead', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({
        dungeonRoom: { ...ROOM, isEntry: false, isBossRoom: true, bossDefeated: true }, surroundings: PASSAGE_SOUTH,
      }));
      vi.mocked(api.returnToTavern).mockReset().mockResolvedValue(null);
      const user = await renderPage();
      expect(screen.queryByRole('button', { name: 'Leave the dungeon' })).not.toBeInTheDocument();

      vi.mocked(api.gameState).mockResolvedValue(makeState({ buildings: [INN], building: INN }));
      vi.mocked(api.building).mockReset().mockResolvedValue(makeBuilding());
      await user.click(screen.getByRole('button', { name: 'Take me back to the Tavern (testing)' }));

      expect(api.returnToTavern).toHaveBeenCalled();
      expect(await screen.findByRole('heading', { name: 'Inn' })).toBeInTheDocument();
    });
  });

  describe('buildings', () => {
    it('has a button to enter each building here, and shows the building after going in', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ buildings: [INN] }));
      vi.mocked(api.enterBuilding).mockReset().mockResolvedValue(null);
      vi.mocked(api.building).mockReset().mockResolvedValue(makeBuilding());
      const user = await renderPage();

      vi.mocked(api.gameState).mockResolvedValue(makeState({ buildings: [INN], building: INN }));
      await user.click(screen.getByRole('button', { name: 'Enter Inn' }));

      expect(api.enterBuilding).toHaveBeenCalledWith(2);
      expect(await screen.findByRole('heading', { name: 'Inn' })).toBeInTheDocument();
      expect(screen.queryByRole('navigation', { name: 'Movement' })).not.toBeInTheDocument();
    });

    it('stays inside after a reload, and the arrow keys do not walk', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ buildings: [INN], building: INN }));
      vi.mocked(api.building).mockReset().mockResolvedValue(makeBuilding());
      const user = await renderPage();
      await screen.findByRole('heading', { name: 'Inn' });

      await user.keyboard('{ArrowDown}');

      expect(api.move).not.toHaveBeenCalled();
    });

    it('goes back to the map on leaving', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ buildings: [INN], building: INN }));
      vi.mocked(api.building).mockReset().mockResolvedValue(makeBuilding());
      vi.mocked(api.leaveBuilding).mockReset().mockResolvedValue(null);
      const user = await renderPage();
      await screen.findByRole('heading', { name: 'Inn' });

      vi.mocked(api.gameState).mockResolvedValue(makeState({ buildings: [INN] }));
      await user.click(screen.getByRole('button', { name: 'Leave' }));

      expect(await screen.findByText('You leave Inn.')).toBeInTheDocument();
      expect(screen.getByRole('navigation', { name: 'Movement' })).toBeInTheDocument();
    });
  });

  describe('loot', () => {
    const DAGGER = item({ id: 25, name: 'Dagger', itemType: 'Weapon' });
    const EMPTY_INVENTORY = { equipped: [], backpack: [], carriedWeight: 0, carryCapacity: 390, overencumbered: false, backpackSize: 64 };
    const LOOT: Loot = { items: [{ id: 5, quantity: 1, item: DAGGER }], inventory: EMPTY_INVENTORY };

    function won(): Combat {
      return {
        ...makeCombat(), status: 'Won',
        rewards: { experience: 1, gold: 2, healed: 3, loot: LOOT.items },
      };
    }

    async function winAFight() {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ inCombat: true }));
      vi.mocked(api.combat).mockResolvedValue(makeCombat());
      vi.mocked(api.attack).mockResolvedValue(won());
      render(<GamePage />);
      const user = userEvent.setup();
      await user.click(await screen.findByRole('button', { name: 'Main hand attack' }));
      await screen.findByText('Victory!');
      return user;
    }

    beforeEach(() => {
      vi.mocked(api.loot).mockReset().mockResolvedValue(LOOT);
      vi.mocked(api.leaveLoot).mockReset().mockResolvedValue(null);
    });

    it('goes from a won fight to the loot screen', async () => {
      const user = await winAFight();

      vi.mocked(api.gameState).mockResolvedValue(makeState({ hasLoot: true }));
      await user.click(screen.getByRole('button', { name: 'Loot' }));

      expect(await screen.findByRole('heading', { name: 'Loot' })).toBeInTheDocument();
      expect(await screen.findByRole('grid', { name: 'Loot items' })).toBeInTheDocument();
      expect(api.leaveLoot).not.toHaveBeenCalled();
    });

    it('leaves the loot behind when going straight back to the map', async () => {
      const user = await winAFight();

      vi.mocked(api.gameState).mockResolvedValue(makeState());
      await user.click(screen.getByRole('button', { name: 'Leave it, back to the map' }));

      expect(await screen.findByRole('navigation', { name: 'Movement' })).toBeInTheDocument();
      expect(api.leaveLoot).toHaveBeenCalled();
    });

    it('comes back to the loot after a reload, and the arrow keys do not walk', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ hasLoot: true }));
      render(<GamePage />);
      const user = userEvent.setup();
      await screen.findByRole('grid', { name: 'Loot items' });

      await user.keyboard('{ArrowDown}');

      expect(api.move).not.toHaveBeenCalled();
    });

    it('goes back to the map after leaving the rest', async () => {
      vi.mocked(api.gameState).mockResolvedValue(makeState({ hasLoot: true }));
      render(<GamePage />);
      const user = userEvent.setup();
      await screen.findByRole('grid', { name: 'Loot items' });

      vi.mocked(api.gameState).mockResolvedValue(makeState());
      await user.click(screen.getByRole('button', { name: 'Leave the rest' }));

      expect(api.leaveLoot).toHaveBeenCalled();
      expect(await screen.findByRole('navigation', { name: 'Movement' })).toBeInTheDocument();
    });
  });
});
