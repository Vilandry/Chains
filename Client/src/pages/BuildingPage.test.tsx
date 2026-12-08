import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError } from '../api';
import BuildingPage from './BuildingPage';
import { drag, expectTooltip, item } from '../test/helpers';
import type { Building, Item, PlayerVitals, Tile } from '../types';

vi.mock('../api', async (importOriginal) => {
  const actual = await importOriginal<typeof import('../api')>();
  return {
    ...actual,
    api: {
      building: vi.fn(), leaveBuilding: vi.fn(), buy: vi.fn(), buyBack: vi.fn(), sell: vi.fn(), moveItem: vi.fn(),
      restAtTavern: vi.fn(), quest: vi.fn(async () => null), acceptQuest: vi.fn(), teleportToDungeon: vi.fn(),
    },
  };
});

// #region Test data

const PLAYER: PlayerVitals = { name: 'Aragorn', portraitIndex: 0, level: 1, hp: 80, maxHp: 100, energy: 60, nourishment: 50, hydration: 40, maxVital: 100 };
const TILE: Tile = { x: 1, y: 0, type: 'City', challengeRating: 0 };

function ration(id: number, name: string, extra: Partial<Item> = {}): Item {
  return item({ id, name, itemType: 'Ration', weight: 0.5, value: 4, ...extra });
}

const APPLE = ration(33, 'Apple');
const PORK = ration(34, 'Salted Pork');
const SWORD = ration(27, 'Longsword', { itemType: 'Weapon', weaponKind: 'Melee', handedness: 'OneHanded', damage: 6, damageType: 'Physical' });

function armor(id: number, name: string, armorClass: Item['armorClass'], armorSlot: Item['armorSlot'], defense: number): Item {
  return item({ id, name, itemType: 'Armor', armorClass, armorSlot, defense, weight: 2, value: 20 });
}

function ring(id: number, name: string): Item {
  return item({ id, name, itemType: 'Garment', garmentSlot: 'Ring', weight: 0.1, value: 100 });
}

const IRON_HELM = armor(3, 'Iron Helm', 'Medium', 'Helmet', 4);
const ARMET = armor(94, 'Armet', 'Heavy', 'Helmet', 7);
const PLATE = armor(10, 'Plate Armor', 'Heavy', 'Body', 10);
const GAMBESON = armor(51, 'Gambeson', 'Light', 'Body', 3);
const RUBY_RING = ring(23, 'Ruby Ring');
const SAPPHIRE_RING = ring(24, 'Sapphire Ring');

/** An armorsmith with helmets and body armor of several classes, and a character wearing a helmet and two rings. */
function makeArmory(): Building {
  const base = makeBuilding();
  return makeBuilding({
    name: 'Hillward Armory', type: 'Armorsmith', tier: 9, purse: 1000,
    wares: [ARMET, PLATE, GAMBESON, RUBY_RING].map((w) => ({ item: w, price: 24, tier: 2 })),
    inventory: {
      ...base.inventory,
      equipped: [
        { id: 201, slot: 'Helmet', quantity: 1, item: IRON_HELM },
        { id: 202, slot: 'Ring1', quantity: 1, item: SAPPHIRE_RING },
        { id: 203, slot: 'Ring3', quantity: 1, item: RUBY_RING },
      ],
    },
  });
}

function makeBuilding(overrides: Partial<Building> = {}): Building {
  return {
    id: 2, name: "The Wayfarer's Rest", type: 'Tavern', tier: 1, isVendor: true, purse: 4,
    wares: [{ item: APPLE, price: 3, tier: 1 }, { item: PORK, price: 5, tier: 1 }],
    buyBack: [],
    sellOffers: [{ inventoryItemId: 101, price: 1 }],
    inventory: {
      equipped: [],
      backpack: [
        { id: 101, slot: null, backpackCell: 0, quantity: 5, item: APPLE },
        { id: 102, slot: null, backpackCell: 1, quantity: 1, item: SWORD },
      ],
      carriedWeight: 4, carryCapacity: 390, overencumbered: false, backpackSize: 64,
    },
    ...overrides,
  };
}

// #endregion

// #region Helpers

async function renderPage(onLeave = vi.fn(), heading = "The Wayfarer's Rest", onRested = vi.fn(), player = PLAYER) {
  render(<BuildingPage player={player} tile={TILE} refreshKey={0} onLeave={onLeave} onRested={onRested} />);
  await screen.findByRole('heading', { name: heading });
  return userEvent.setup();
}

async function renderArmory() {
  vi.mocked(api.building).mockResolvedValue(makeArmory());
  return renderPage(vi.fn(), 'Hillward Armory');
}

const counterNames = () =>
  [...screen.getByRole('grid', { name: 'Vendor items' }).querySelectorAll('.item-icon')].map((icon) => icon.textContent);

// #endregion

describe('BuildingPage', () => {
  beforeEach(() => {
    vi.mocked(api.building).mockReset().mockResolvedValue(makeBuilding());
    for (const call of [api.buy, api.buyBack, api.sell]) {
      vi.mocked(call).mockReset().mockResolvedValue(makeBuilding());
    }
    vi.mocked(api.moveItem).mockReset().mockResolvedValue(makeBuilding().inventory);
    vi.mocked(api.leaveBuilding).mockReset().mockResolvedValue(null);
  });

  it('shows the building, the purse, the backpack and the wares', async () => {
    await renderPage();

    expect(screen.getByText(/The common room is warm/)).toBeInTheDocument();
    expect(screen.getByText('4 coins', { selector: '.purse' })).toBeInTheDocument();
    expect(screen.getByTestId('item-101')).toBeInTheDocument();
    expect(screen.getByTestId('item-ware-33')).toBeInTheDocument();
    expect(screen.getByTestId('item-ware-34')).toHaveClass('too-dear'); // 5 coins, and the purse holds 4
    expect(screen.getByTestId('item-102')).toHaveClass('not-sellable'); // a tavern doesn't buy swords
  });

  it('buys a ware dropped on a backpack cell, into that cell', async () => {
    vi.mocked(api.buy).mockResolvedValue(makeBuilding({ purse: 1 }));
    await renderPage();

    expect(drag(screen.getByTestId('item-ware-33'), screen.getByTestId('cell-10'))).toBe(true);

    expect(api.buy).toHaveBeenCalledWith(33, 10);
    expect(await screen.findByText('1 coin', { selector: '.purse' })).toBeInTheDocument();
  });

  it('sells one item dropped on the counter, or the whole stack with Shift', async () => {
    await renderPage();

    expect(drag(screen.getByTestId('item-101'), screen.getByTestId('counter'))).toBe(true);
    await waitFor(() => expect(api.sell).toHaveBeenCalledWith(101, 1));

    drag(screen.getByTestId('item-101'), screen.getByTestId('counter'), { shiftKey: true });
    await waitFor(() => expect(api.sell).toHaveBeenCalledWith(101, 5));
  });

  it("won't take what the vendor doesn't buy", async () => {
    await renderPage();

    expect(drag(screen.getByTestId('item-102'), screen.getByTestId('counter'))).toBe(false);
    expect(api.sell).not.toHaveBeenCalled();
  });

  it('marks what the player sold, and buys it back when dragged home', async () => {
    vi.mocked(api.building).mockResolvedValue(makeBuilding({
      buyBack: [{ id: 9, quantity: 2, price: 3, item: PORK }],
    }));
    await renderPage();

    const soldPork = screen.getByTestId('item-buy-back-9');
    expect(soldPork).toHaveClass('buy-back');
    drag(soldPork, screen.getByTestId('cell-5'));

    expect(api.buyBack).toHaveBeenCalledWith(9, 5);
  });

  it('rearranges the backpack, then reloads the building', async () => {
    await renderPage();

    drag(screen.getByTestId('item-101'), screen.getByTestId('cell-20'));

    await waitFor(() => expect(api.moveItem).toHaveBeenCalledWith(101, 20));
    await waitFor(() => expect(api.building).toHaveBeenCalledTimes(2));
  });

  it('buys and sells by double-clicking too', async () => {
    const user = await renderPage();

    await user.dblClick(screen.getByTestId('item-ware-33'));
    await waitFor(() => expect(api.buy).toHaveBeenCalledWith(33, undefined));

    await user.dblClick(screen.getByTestId('item-101'));
    await waitFor(() => expect(api.sell).toHaveBeenCalledWith(101, 1));
  });

  it("shows why a trade failed", async () => {
    vi.mocked(api.buy).mockRejectedValue(new ApiError(400, {}, "You can't afford the Salted Pork: it costs 5 and you have 4."));
    await renderPage();

    drag(screen.getByTestId('item-ware-34'), screen.getByTestId('cell-10'));

    expect(await screen.findByText(/You can't afford the Salted Pork/)).toBeInTheDocument();
  });

  it('leaves through the Leave button', async () => {
    const onLeave = vi.fn();
    const user = await renderPage(onLeave);

    await user.click(screen.getByRole('button', { name: 'Leave' }));

    expect(api.leaveBuilding).toHaveBeenCalled();
    await waitFor(() => expect(onLeave).toHaveBeenCalled());
    expect(screen.getByRole('button', { name: /Action/ })).toBeDisabled();
  });

  it('has nothing to trade in a building that is not a vendor', async () => {
    vi.mocked(api.building).mockResolvedValue(makeBuilding({
      name: 'Town Hall', type: 'Other', tier: null, isVendor: false, wares: [], sellOffers: [],
    }));
    render(<BuildingPage player={PLAYER} tile={TILE} refreshKey={0} onLeave={vi.fn()} onRested={vi.fn()} />);

    expect(await screen.findByText('There is nothing to buy here yet.')).toBeInTheDocument();
    expect(screen.queryByRole('grid', { name: 'Vendor items' })).not.toBeInTheDocument();
  });

  describe('filters', () => {
    it('offers only the types and slots on the counter', async () => {
      await renderArmory();

      const types = [...screen.getByRole('combobox', { name: 'Type' }).querySelectorAll('option')].map((o) => o.textContent);
      expect(types).toEqual(['Any type', 'Light', 'Heavy', 'Jewelry']);
      const slots = screen.getAllByRole('checkbox').map((box) => box.closest('.form-check')?.textContent);
      expect(slots).toEqual(['Helmet', 'Body', 'Ring']);
      expect(screen.getByText('4 items')).toBeInTheDocument();
    });

    it('narrows the counter by type', async () => {
      const user = await renderArmory();

      await user.selectOptions(screen.getByRole('combobox', { name: 'Type' }), 'Heavy');

      expect(counterNames()).toEqual(['Armet', 'Plate Armor']);
      expect(screen.getByText('2 of 4 shown')).toBeInTheDocument();
    });

    it('narrows the counter by the ticked slots, and by type and slot together', async () => {
      const user = await renderArmory();

      await user.click(screen.getByRole('checkbox', { name: 'Body' }));
      expect(counterNames()).toEqual(['Plate Armor', 'Gambeson']);

      await user.click(screen.getByRole('checkbox', { name: 'Ring' }));
      expect(counterNames()).toEqual(['Plate Armor', 'Gambeson', 'Ruby Ring']);

      await user.selectOptions(screen.getByRole('combobox', { name: 'Type' }), 'Heavy');
      expect(counterNames()).toEqual(['Plate Armor']);
    });

    it('clears the filters', async () => {
      const user = await renderArmory();
      await user.click(screen.getByRole('checkbox', { name: 'Helmet' }));

      await user.click(screen.getByRole('button', { name: 'Clear filters' }));

      expect(counterNames()).toHaveLength(4);
      expect(screen.getByRole('checkbox', { name: 'Helmet' })).not.toBeChecked();
    });
  });

  describe('what you wear', () => {
    it('shows the equipped items', async () => {
      await renderArmory();

      const equipped = screen.getByRole('region', { name: 'Equipped' });
      expect(equipped).toHaveTextContent('Body');
      expect(screen.getByLabelText('Helmet: Iron Helm')).toBeInTheDocument();
      expect(screen.getByLabelText('Ring 2: empty')).toBeInTheDocument();
    });

    it('compares a ware with the item worn in its place', async () => {
      const user = await renderArmory();

      await expectTooltip(user, screen.getByTestId('item-ware-94'),
        /Armet.*Defense\s*7.*Equipped · Helmet.*Iron Helm.*Defense\s*4/);
    });

    it('compares a ring with every ring worn', async () => {
      const user = await renderArmory();

      await expectTooltip(user, screen.getByTestId('item-ware-23'),
        /Ruby Ring.*Equipped · Ring 1.*Sapphire Ring.*Equipped · Ring 3.*Ruby Ring/);
    });

    it('says when nothing is worn in that place', async () => {
      const user = await renderArmory();

      await expectTooltip(user, screen.getByTestId('item-ware-10'), /Plate Armor.*Nothing equipped there\./);
    });

    it('compares backpack items too, but not food', async () => {
      vi.mocked(api.building).mockResolvedValue(makeBuilding({
        inventory: { ...makeBuilding().inventory, equipped: [{ id: 301, slot: 'MainHand', quantity: 1, item: SWORD }] },
      }));
      const user = await renderPage();

      await expectTooltip(user, screen.getByTestId('item-102'), /Longsword.*Equipped · RH weapon.*Longsword/);
      await user.hover(screen.getByTestId('item-101'));
      await waitFor(() => expect(screen.getByRole('tooltip')).toBeInTheDocument());
      expect(screen.getByRole('tooltip')).not.toHaveTextContent('Equipped');
    });
  });
  describe('renting a room', () => {
    const ROOM = { tier: 1, name: 'Best room', price: 10, hp: 15 };
    const TAVERN = () => makeBuilding({ purse: 30, rooms: [ROOM] });

    beforeEach(() => {
      vi.mocked(api.building).mockResolvedValue(TAVERN());
      vi.mocked(api.restAtTavern).mockReset().mockResolvedValue({ ...TAVERN(), purse: 20 });
    });

    const value = (name: string) =>
      within(screen.getByRole('dialog')).getByRole('progressbar', { name: new RegExp(name) }).getAttribute('aria-valuenow');

    it('offers Rest only in a tavern with rooms', async () => {
      vi.mocked(api.building).mockResolvedValue(makeArmory());
      await renderPage(vi.fn(), 'Hillward Armory');

      expect(screen.queryByRole('button', { name: 'Rest' })).not.toBeInTheDocument();
      expect(screen.getByRole('button', { name: /Action/ })).toBeDisabled();
    });

    it('offers quests only in a tavern', async () => {
      await renderPage();
      expect(await screen.findByRole('button', { name: 'Ask for a quest' })).toBeInTheDocument();
    });

    it('has no quests in other buildings', async () => {
      vi.mocked(api.building).mockResolvedValue(makeArmory());
      await renderPage(vi.fn(), 'Hillward Armory');

      expect(screen.queryByRole('region', { name: 'Quests' })).not.toBeInTheDocument();
    });

    it('asks first, stating the price and the stats after the night', async () => {
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Rest' }));

      const dialog = await screen.findByRole('dialog', { name: 'Rent a room' });
      expect(dialog).toHaveTextContent("A room for the night at The Wayfarer's Rest costs 10 coins. You have 30 coins.");
      expect(dialog).toHaveTextContent('heals up to 15 HP');
      expect([value('Health'), value('Energy'), value('Nourishment'), value('Hydration')]).toEqual(['95', '100', '100', '100']);
      expect(api.restAtTavern).not.toHaveBeenCalled();
    });

    it('rents the room on confirming, and reloads the vitals', async () => {
      const onRested = vi.fn();
      const user = await renderPage(vi.fn(), "The Wayfarer's Rest", onRested);

      await user.click(screen.getByRole('button', { name: 'Rest' }));
      await user.click(await screen.findByRole('button', { name: 'Pay 10 coins and sleep' }));

      await waitFor(() => expect(onRested).toHaveBeenCalled());
      expect(api.restAtTavern).toHaveBeenCalledExactlyOnceWith(1);
      expect(screen.getByText(/You pay 10 coins, eat a hot supper and sleep soundly/)).toBeInTheDocument();
      await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument());
      expect(screen.getByLabelText('Purse')).toHaveTextContent('20 coins');
    });

    it('goes back without paying', async () => {
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Rest' }));
      await user.click(await screen.findByRole('button', { name: 'Back' }));

      await waitFor(() => expect(screen.queryByRole('dialog')).not.toBeInTheDocument());
      expect(api.restAtTavern).not.toHaveBeenCalled();
    });

    it("can't be confirmed without the coins", async () => {
      vi.mocked(api.building).mockResolvedValue(makeBuilding({ purse: 9, rooms: [ROOM] }));
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Rest' }));

      expect(await screen.findByRole('button', { name: 'Pay 10 coins and sleep' })).toBeDisabled();
      expect(screen.getByRole('dialog')).toHaveTextContent('You have only 9 coins.');
    });

    it("can't be confirmed with nothing to gain", async () => {
      const rested = { ...PLAYER, hp: 100, energy: 100, nourishment: 100, hydration: 100 };
      const user = await renderPage(vi.fn(), "The Wayfarer's Rest", vi.fn(), rested);

      await user.click(screen.getByRole('button', { name: 'Rest' }));

      expect(await screen.findByRole('button', { name: 'Pay 10 coins and sleep' })).toBeDisabled();
      expect(screen.getByRole('dialog')).toHaveTextContent('a room now would only waste your coins');
    });

    describe('in a better tavern, with cheaper rooms', () => {
      const ROOMS = [
        { tier: 5, name: 'Best room', price: 50, hp: 75 },
        { tier: 4, name: 'Plain room', price: 40, hp: 60 },
        { tier: 3, name: 'Cot in the common room', price: 30, hp: 45 },
      ];
      const room = () => within(screen.getByRole('dialog')).getByRole('combobox', { name: 'Room' });

      it('offers every room in a dropdown, starting on the best one the purse covers', async () => {
        vi.mocked(api.building).mockResolvedValue(makeBuilding({ purse: 45, rooms: ROOMS }));
        const user = await renderPage();

        await user.click(screen.getByRole('button', { name: 'Rest' }));

        await screen.findByRole('dialog', { name: 'Rent a room' });
        expect(within(room()).getAllByRole('option').map((o) => o.textContent)).toEqual([
          'Best room: 50 coins, heals 75 HP',
          'Plain room: 40 coins, heals 60 HP',
          'Cot in the common room: 30 coins, heals 45 HP',
        ]);
        expect(room()).toHaveValue('4');
        expect(screen.getByRole('dialog')).toHaveTextContent('The plain room for the night at');
        expect(screen.getByRole('dialog')).toHaveTextContent('costs 40 coins. You have 45 coins.');
      });

      it('rents the chosen room, for its price and healing', async () => {
        vi.mocked(api.building).mockResolvedValue(makeBuilding({ purse: 100, rooms: ROOMS }));
        const user = await renderPage();
        await user.click(screen.getByRole('button', { name: 'Rest' }));
        await screen.findByRole('dialog');
        expect(room()).toHaveValue('5');

        await user.selectOptions(room(), '3');

        expect(screen.getByRole('dialog')).toHaveTextContent('heals up to 45 HP');
        expect(value('Health')).toBe('100'); // 80 + 45, capped
        await user.click(screen.getByRole('button', { name: 'Pay 30 coins and sleep' }));
        await waitFor(() => expect(api.restAtTavern).toHaveBeenCalledExactlyOnceWith(3));
        expect(await screen.findByText(/You pay 30 coins/)).toBeInTheDocument();
      });
    });

    it('shows no dropdown when there is only one room', async () => {
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Rest' }));

      await screen.findByRole('dialog');
      expect(screen.queryByRole('combobox', { name: 'Room' })).not.toBeInTheDocument();
    });

    it('shows why the server refused, and stays open', async () => {
      vi.mocked(api.restAtTavern).mockRejectedValue(new ApiError(400, {}, 'A room here costs 10 coins and you have 5.'));
      const user = await renderPage();

      await user.click(screen.getByRole('button', { name: 'Rest' }));
      await user.click(await screen.findByRole('button', { name: 'Pay 10 coins and sleep' }));

      expect(await screen.findByText('A room here costs 10 coins and you have 5.')).toBeInTheDocument();
      expect(screen.getByRole('dialog')).toBeInTheDocument();
    });
  });
});
