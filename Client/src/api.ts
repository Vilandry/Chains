// The only module that talks to the server. Every call goes through request(), which turns any failure
// into an ApiError, so pages only need one kind of catch.
import type {
  Building, Combat, ConsumeResult, CreatePlayerRequest, CurrentUser, Direction, EquipmentSlot, GameState, GatherResult, Inventory,
  DigFinds, DigResult, LoginRequest, Loot, Quest, RegisterRequest,
} from './types';

// #region Error handling

/** Validation errors keyed by form field, e.g. `{ name: ['This name is already taken.'] }`. */
export type FieldErrors = Record<string, string[]>;

/**
 * A failed API call.
 * - `status`: HTTP status, or 0 when the server could not be reached.
 * - `fieldErrors`: validation errors keyed by form field.
 * - `message`: a sentence that can be shown to the user as is.
 */
export class ApiError extends Error {
  readonly status: number;
  readonly fieldErrors: FieldErrors;
  /** The parsed error body, for answers that carry more than a message (see `ambushOf`). */
  readonly body: unknown;

  constructor(status: number, fieldErrors: FieldErrors, message: string, body: unknown = null) {
    super(message);
    this.status = status;
    this.fieldErrors = fieldErrors;
    this.body = body;
  }
}

/** The 409 answer of move, rest, gather and camp when a hostile creature attacked instead (AmbushResponse). */
interface AmbushBody {
  message: string;
  ambushed: true;
  combat: Combat;
}

/**
 * The fight a hostile creature started, when the error is its ambush (the action did not happen); else null.
 */
export function ambushOf(error: unknown): Combat | null {
  if (!(error instanceof ApiError) || error.status !== 409) return null;
  const body = error.body as Partial<AmbushBody> | null;
  return body?.ambushed && body.combat ? body.combat : null;
}

/** The message of anything a catch block can get, for showing to the user. */
export function errorMessage(error: unknown): string {
  return error instanceof Error ? error.message : 'Something went wrong. Please try again.';
}

// ASP.NET returns keys like "UserName"; the form uses "userName". An empty key means a general error.
function normalizeErrors(errors: FieldErrors = {}): FieldErrors {
  const result: FieldErrors = {};
  for (const [key, messages] of Object.entries(errors)) {
    const field = key ? key[0].toLowerCase() + key.slice(1) : '_form';
    result[field] = messages;
  }
  return result;
}

// #endregion

// #region Request helper

interface ErrorBody {
  message?: string;
  errors?: FieldErrors;
}

// Sends a JSON request with the auth cookie. Resolves with the parsed body (null for 204 No Content).
async function request<T>(method: 'GET' | 'POST', url: string, body?: unknown): Promise<T> {
  let response: Response;
  try {
    response = await fetch(url, {
      method,
      credentials: 'same-origin',
      headers: body ? { 'Content-Type': 'application/json' } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    });
  } catch {
    throw new ApiError(0, {}, 'Could not reach the server. Please try again.');
  }

  if (response.status === 204) {
    return null as T;
  }

  const data: unknown = await response.json().catch(() => null);
  if (response.ok) {
    return data as T;
  }

  const error = (data ?? {}) as ErrorBody;
  const message =
    error.message ??
    (response.status === 429
      ? 'Too many attempts. Please wait a minute and try again.'
      : 'Something went wrong. Please try again.');
  throw new ApiError(response.status, normalizeErrors(error.errors), message, data);
}

// #endregion

// #region Endpoints

export const api = {
  // Accounts (Controllers/AuthController.cs)
  me: () => request<CurrentUser>('GET', '/api/auth/me'),
  register: (payload: RegisterRequest) => request<CurrentUser>('POST', '/api/auth/register', payload),
  login: (payload: LoginRequest) => request<CurrentUser>('POST', '/api/auth/login', payload),
  logout: () => request<null>('POST', '/api/auth/logout'),

  // Character (Controllers/PlayerController.cs)
  createPlayer: (payload: CreatePlayerRequest) => request<unknown>('POST', '/api/player', payload),

  // Game (Controllers/GameController.cs)
  gameState: () => request<GameState>('GET', '/api/game/state'),
  move: (direction: Direction) => request<GameState>('POST', '/api/game/move', { direction }),
  rest: () => request<GameState>('POST', '/api/game/rest'),
  gather: () => request<GatherResult>('POST', '/api/game/gather'),
  /** Burns one firewood (camp supplies needed) and eats one of each backpack entry in `foodEntryIds`. */
  camp: (foodEntryIds: number[]) => request<GameState>('POST', '/api/game/camp', { foodEntryIds }),

  // Inventory (Controllers/InventoryController.cs). Every call answers with the whole new inventory.
  inventory: () => request<Inventory>('GET', '/api/inventory'),
  /** `slot` is where it was dropped; leave it out to let the server choose. */
  equip: (entryId: number, slot?: EquipmentSlot) =>
    request<Inventory>('POST', `/api/inventory/${entryId}/equip`, slot ? { slot } : undefined),
  /** `cell` is the backpack cell it was dropped on; leave it out for the first free one. */
  unequip: (slot: EquipmentSlot, cell?: number) => request<Inventory>('POST', '/api/inventory/unequip', { slot, cell }),
  moveItem: (entryId: number, cell: number) => request<Inventory>('POST', `/api/inventory/${entryId}/move`, { cell }),
  /** Throws away the whole entry: it is left on the tile as hidden treasure, or lost. */
  discard: (entryId: number) => request<Inventory>('POST', `/api/inventory/${entryId}/discard`),

  // Consuming (Controllers/ConsumeController.cs). Uses up one of the stack.
  consume: (entryId: number) => request<ConsumeResult>('POST', '/api/consume', { inventoryItemId: entryId }),

  // Buildings and vendors (Controllers/BuildingController.cs). Every call but leave answers with the whole
  // building: wares and prices, buy-back items, what the vendor pays for each backpack item, purse, inventory.
  /** The building the character is in, or null when outside. */
  building: () => request<Building | null>('GET', '/api/building'),
  enterBuilding: (buildingId: number) => request<unknown>('POST', '/api/building/enter', { buildingId }),
  /** Answers with nothing: reload the game state. */
  leaveBuilding: () => request<null>('POST', '/api/building/leave'),
  /**
   * Rents one of the rooms (by its tier) in the tavern the character is in: a night's sleep, supper included,
   * paid from the purse.
   */
  restAtTavern: (tier: number) => request<Building>('POST', '/api/building/rest', { tier }),
  /** `cell` is the backpack cell it was dropped on; leave it out for the first free one. */
  buy: (itemId: number, cell?: number) => request<Building>('POST', '/api/building/buy', { itemId, cell }),
  buyBack: (buyBackId: number, cell?: number) =>
    request<Building>('POST', '/api/building/buy-back', { temporaryItemId: buyBackId, cell }),
  sell: (entryId: number, quantity = 1) =>
    request<Building>('POST', '/api/building/sell', { inventoryItemId: entryId, quantity }),

  // Combat (Controllers/CombatController.cs). Every call answers with the fight as it stands after it.
  /** The current fight, or null when not fighting. */
  combat: () => request<Combat | null>('GET', '/api/combat'),
  startCombat: (creatureId: number) => request<Combat>('POST', '/api/combat/start', { creatureId }),
  attack: () => request<Combat>('POST', '/api/combat/attack'),
  flee: () => request<Combat>('POST', '/api/combat/flee'),

  // Loot (Controllers/LootController.cs): what a killed creature left. Every call but leave answers with what is
  // left and the inventory.
  loot: () => request<Loot>('GET', '/api/loot'),
  /** Takes the whole stack; `cell` is the backpack cell it was dropped on. */
  takeLoot: (lootItemId: number, cell?: number) => request<Loot>('POST', '/api/loot/take', { lootItemId, cell }),
  takeAllLoot: () => request<Loot>('POST', '/api/loot/take-all'),
  /** Leaves the rest behind for good. */
  leaveLoot: () => request<null>('POST', '/api/loot/leave'),

  // Digging (Controllers/DigController.cs): needs a shovel. Every call but leave answers with what is waiting.
  // dig may answer 409 like move (an ambush): see ambushOf.
  dig: () => request<DigResult>('POST', '/api/dig'),
  digFinds: () => request<DigFinds>('GET', '/api/dig'),
  takeDug: (dugItemId: number, cell?: number) => request<DigFinds>('POST', '/api/dig/take', { dugItemId, cell }),
  /** Leaves the rest: treasure stays buried, loot is lost. */
  leaveDig: () => request<null>('POST', '/api/dig/leave'),

  // Quests (Controllers/QuestController.cs), given in taverns.
  /** The active quest, or null. */
  quest: () => request<Quest | null>('GET', '/api/quest'),
  /** Takes a quest in the tavern the character is in; makes its dungeon. */
  acceptQuest: () => request<Quest>('POST', '/api/quest/accept'),
  /** TESTING ONLY: to the tile the quest's dungeon opens from. Answers with nothing: reload the game state. */
  teleportToDungeon: () => request<null>('POST', '/api/quest/teleport'),
  /** TESTING ONLY: after the boss is dead, from the dungeon into the quest's tavern. Reload the game state. */
  returnToTavern: () => request<null>('POST', '/api/quest/return-to-tavern'),

  // Dungeons (Controllers/QuestController.cs, DungeonController). Walking inside is move. Both answer with nothing.
  enterDungeon: (dungeonId: number) => request<null>('POST', '/api/dungeon/enter', { dungeonId }),
  /** Only from the entry room. */
  leaveDungeon: () => request<null>('POST', '/api/dungeon/leave'),
};

// #endregion
