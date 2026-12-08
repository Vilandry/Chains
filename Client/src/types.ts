// The shapes the server sends and accepts (Chains/Controllers). JSON is camelCase; enums are strings.
// Optional fields are ones the server leaves null for some items or states.

// #region Enums

export type TileType = 'City' | 'Wilderness' | 'Road' | 'Water';
export type Direction = 'North' | 'East' | 'South' | 'West';
export type CreatureType = 'Goblin' | 'Bandit' | 'Skeleton' | 'Beast';
export type Hostility = 'Neutral' | 'Hostile';
export type BuildingType = 'Tavern' | 'Armorsmith' | 'Weaponsmith' | 'Jeweler' | 'TradingHall' | 'Other';
export type CombatStatus = 'Active' | 'Won' | 'Lost' | 'Fled';
export type EquipmentSlot =
  | 'Helmet' | 'Cape' | 'Body' | 'Arms' | 'Boots' | 'MainHand' | 'OffHand' | 'Necklace' | 'Ring1' | 'Ring2' | 'Ring3';
export type Rarity = 'Common' | 'Rare' | 'Epic' | 'Artifact';
export type ArmorClass = 'Cloth' | 'Light' | 'Medium' | 'Heavy';
export type ArmorSlot = 'Helmet' | 'Cape' | 'Body' | 'Arms' | 'Boots';
export type WeaponKind = 'Melee' | 'Ranged' | 'Shield' | 'Ammunition' | 'Other';
export type Handedness = 'OneHanded' | 'TwoHanded' | 'OffHand';
export type DamageType = 'Physical' | 'Magic';
export type GarmentSlot = 'Necklace' | 'Ring';
/** The item's class on the server (Data/Items); 'Ration' and the like are consumables. */
export type ItemType = 'Armor' | 'Weapon' | 'Garment' | 'Consumable' | 'Ration' | (string & {});

// #endregion

// #region Accounts

export interface CurrentUser {
  userName: string;
  email: string;
  hasPlayer: boolean;
  roles: string[];
}

export interface RegisterRequest {
  userName: string;
  email: string;
  confirmEmail: string;
  password: string;
  confirmPassword: string;
  acceptTerms: boolean;
}

export interface LoginRequest {
  identifier: string;
  password: string;
  rememberMe: boolean;
}

export interface CharacterStats {
  strength: number;
  agility: number;
  constitution: number;
  charisma: number;
  intelligence: number;
}

export type StatKey = keyof CharacterStats;

export interface CreatePlayerRequest extends CharacterStats {
  name: string;
  portraitIndex: number;
}

// #endregion

// #region Items and inventory

export interface Item {
  id: number;
  name: string;
  itemType: ItemType;
  weight: number;
  value: number;
  rarity: Rarity;
  imageKey: string;
  armorClass?: ArmorClass | null;
  armorSlot?: ArmorSlot | null;
  garmentSlot?: GarmentSlot | null;
  weaponKind?: WeaponKind | null;
  handedness?: Handedness | null;
  damage?: number | null;
  damageType?: DamageType | null;
  defense?: number | null;
  nourishmentValue?: number | null;
  hydrationValue?: number | null;
}

export interface InventoryEntry {
  id: number;
  slot?: EquipmentSlot | null;
  backpackCell?: number | null;
  quantity: number;
  item: Item;
}

export interface Inventory {
  equipped: InventoryEntry[];
  backpack: InventoryEntry[];
  carriedWeight: number;
  carryCapacity: number;
  overencumbered: boolean;
  backpackSize: number;
}

/** What api/game/gather answers: the new state, and whether firewood went into the backpack or was left. */
export interface GatherResult {
  state: GameState;
  firewood: boolean;
  /** Firewood was found, but the backpack was full. */
  firewoodLeft: boolean;
}

export interface ConsumeResult {
  nourishment: number;
  hydration: number;
  quantityLeft: number;
}

// #endregion

// #region Game state

/** The four bars and what they are measured against. */
export interface Vitals {
  hp: number;
  maxHp: number;
  energy: number;
  nourishment: number;
  hydration: number;
  maxVital: number;
}

/** Effects (Controllers/GameController.cs, EffectResponse). */
export type EffectKind = 'Overencumbered' | 'Poisoned' | 'Fortified' | 'Purified';
export type EffectPolarity = 'Buff' | 'Debuff';

/** An effect someone is under. */
export interface ActiveEffect {
  kind: EffectKind;
  /** With the level, e.g. "Poisoned II". */
  name: string;
  level: number;
  polarity: EffectPolarity;
  description: string;
  /** Steps until it wears off; null until cleansed, or for a condition. */
  stepsLeft?: number | null;
  /** Holds while its condition does (e.g. carrying too much), not for a number of steps. */
  isCondition: boolean;
}

export type VitalKey = 'hp' | 'energy' | 'nourishment' | 'hydration';

export interface PlayerVitals extends Vitals {
  name: string;
  portraitIndex: number;
  level: number;
}

export interface Tile {
  x: number;
  y: number;
  type: TileType;
  challengeRating: number;
  /** Names the picture in assets/tiles (see tileImages.ts); null on water. */
  imageKey?: string | null;
}

export interface Surrounding {
  direction: Direction;
  type?: TileType | null;
  wall: boolean;
  canMove: boolean;
}

export interface Creature {
  id: number;
  name: string;
  type: CreatureType;
  hostility: Hostility;
  challengeRating: number;
  hp: number;
  maxHp: number;
  imageKey: string;
  beingFought: boolean;
}

export interface BuildingSummary {
  id: number;
  name: string;
  type: BuildingType;
  isVendor: boolean;
}

/** One line of a road sign (only at road junctions): how far a city is along the roads, and which way to go first. */
export interface RoadSign {
  city: string;
  distance: number;
  direction: Direction;
}

export interface GameState {
  player: PlayerVitals;
  tile: Tile;
  happening: string;
  surroundings: Surrounding[];
  players: string[];
  creatures: Creature[];
  buildings: BuildingSummary[];
  building?: BuildingSummary | null;
  inCombat: boolean;
  /** A creature the character killed left something not yet picked up. */
  hasLoot: boolean;
  /** What the road sign says, nearest city first; empty unless the tile is a road junction (a Y, T or +). */
  roadSigns: RoadSign[];
  /** The going, food and water here in words; empty in cities. */
  terrain: string;
  /** What the character is under: stored effects, then conditions such as Overencumbered. */
  effects: ActiveEffect[];
  /** A dungeon opening from this tile that the character can see and enter; null if none (or inside one). */
  dungeon?: DungeonOpening | null;
  /** The dungeon room the character is in; null out on the map. Inside, surroundings are the neighbouring rooms. */
  dungeonRoom?: DungeonRoom | null;
}

// #endregion

// #region Dungeons and quests

/** A dungeon opening from the current tile (Controllers/GameController.cs, DungeonOpeningResponse). */
export interface DungeonOpening {
  id: number;
  name: string;
  theme: CreatureType;
}

/** The dungeon room the character is in (DungeonRoomResponse). */
export interface DungeonRoom {
  dungeonId: number;
  name: string;
  theme: CreatureType;
  isEntry: boolean;
  isBossRoom: boolean;
  /** The character's quest for this dungeon is done: its boss is dead. */
  bossDefeated: boolean;
}

export type QuestStatus = 'Active' | 'Completed';

/** A quest taken in a tavern: clear a dungeon by killing its boss (Controllers/QuestController.cs). */
export interface Quest {
  id: number;
  status: QuestStatus;
  tavernName: string;
  dungeonId: number;
  dungeonName: string;
  theme: CreatureType;
  bossChallengeRating: number;
  /** The tile the dungeon opens from. */
  x: number;
  y: number;
}

// #endregion

// #region Buildings

export interface Ware {
  item: Item;
  price: number;
  tier: number;
}

export interface BuyBack {
  id: number;
  quantity: number;
  price: number;
  item: Item;
}

export interface SellOffer {
  inventoryItemId: number;
  price: number;
}

export interface Building {
  id: number;
  name: string;
  type: BuildingType;
  tier?: number | null;
  isVendor: boolean;
  purse: number;
  wares: Ware[];
  buyBack: BuyBack[];
  sellOffers: SellOffer[];
  inventory: Inventory;
  /** A tavern's rooms for the night, the best first (at most 3); null in other buildings. */
  rooms?: TavernRoom[] | null;
}

/**
 * A tavern room (the server's TavernRules): of the tavern's tier or up to 2 below, for Tier × 10 coins and
 * Tier × 15 HP.
 */
export interface TavernRoom {
  tier: number;
  name: string;
  price: number;
  hp: number;
}

// #endregion

// #region Loot

/** Something a killed creature left, waiting to be picked up. */
export interface LootItem {
  id: number;
  quantity: number;
  item: Item;
}

/** What is still lying there, and the inventory to put it in. */
export interface Loot {
  items: LootItem[];
  inventory: Inventory;
}

// #endregion

// #region Digging

/** Something the last dig turned up: buried treasure (`treasure`), or loot that was never anyone's. */
export interface DugItem {
  id: number;
  quantity: number;
  treasure: boolean;
  item: Item;
}

/** What the last dig turned up and is still waiting, the inventory to put it in, and the energy left. */
export interface DigFinds {
  items: DugItem[];
  inventory: Inventory;
  energy: number;
}

export type DigOutcome = 'Nothing' | 'Loot' | 'ShovelBroke' | 'Treasure';

/** What one dig came to, in words too. */
export interface DigResult {
  outcome: DigOutcome;
  message: string;
  finds: DigFinds;
}

// #endregion

// #region Combat

export interface CombatHero extends PlayerVitals {
  effects: ActiveEffect[];
  defense: number;
  weaponDamage: number;
  weaponName?: string | null;
  arrows?: number | null;
  attackModifier: number;
  offHandName?: string | null;
  offHandDamage?: number | null;
}

export interface CombatFoe {
  id: number;
  name: string;
  type: CreatureType;
  hostility: Hostility;
  challengeRating: number;
  hp: number;
  maxHp: number;
  morale: number;
  fullMorale: number;
  imageKey: string;
  /** Creatures shake off every effect when a fight starts. */
  effects: ActiveEffect[];
}

export interface CombatRewards {
  experience: number;
  gold: number;
  healed: number;
  /** What the creature left, to pick up on the loot screen. */
  loot: LootItem[];
}

export interface Combat {
  status: CombatStatus;
  hero: CombatHero;
  foe: CombatFoe;
  log: string[];
  rewards?: CombatRewards | null;
}

// #endregion
