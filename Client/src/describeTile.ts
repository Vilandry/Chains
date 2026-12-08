// Turns the game state from the server into the paragraphs shown in the description panel.
import type { Direction, GameState, RoadSign, Surrounding, TileType } from './types';

const DIRECTION_WORDS: Record<Direction, string> = { North: 'north', East: 'east', South: 'south', West: 'west' };

const TILE_INTRO: Record<TileType, string> = {
  City: 'You are inside the city walls. Stone streets, chatter and the smell of bread surround you.',
  Wilderness: 'You are out in the wilderness. The wind carries the sounds of the wild.',
  Road: 'You are on the road. Wheel ruts and hoofprints show that travellers pass this way often.',
  Water: 'You are in the water.',
};

const TILE_NAME: Record<TileType, string> = {
  City: 'the city', Wilderness: 'the wilderness', Road: 'the road', Water: 'open water',
};

// ["a", "b", "c"] → "a, b and c"
function list(items: string[]): string {
  if (items.length <= 1) return items.join('');
  return `${items.slice(0, -1).join(', ')} and ${items.at(-1)}`;
}

function describeSurrounding({ direction, type, wall }: Surrounding): string {
  const where = `To the ${DIRECTION_WORDS[direction]}`;
  if (wall) return `${where}, a wall blocks the way.`;
  if (!type) return `${where}, the land ends.`;
  return `${where} lies ${TILE_NAME[type] ?? 'unknown land'}.`;
}

// "Westhold is 1 tile away to the north"
function describeSign({ city, distance, direction }: RoadSign): string {
  return `${city} is ${distance} ${distance === 1 ? 'tile' : 'tiles'} away to the ${DIRECTION_WORDS[direction]}`;
}

/**
 * Builds the description panel's text from the server's game state (GET /api/game/state or POST /api/game/move).
 * Paragraphs come in reading order: the place, the road sign (at road junctions), what is happening with the lie of
 * the land (rough going, food, water), buildings, players, surroundings.
 * Creatures are part of what is happening ("You see a goblin.").
 */
/** The ways on from a dungeon room: passages to neighbouring rooms, rock elsewhere. */
function describePassages(surroundings: Surrounding[]): string {
  const open = surroundings.filter((s) => s.canMove).map((s) => DIRECTION_WORDS[s.direction]);
  return open.length === 0 ? 'There is no way on from here.' : `Passages lead ${list(open)}.`;
}

/** Inside a dungeon: the room instead of the land around it. */
function describeDungeonRoom(state: GameState): string[] {
  const room = state.dungeonRoom!;
  const paragraphs = [
    room.isBossRoom
      ? `You are deep inside the ${room.name.toLowerCase()}, in the lair of its master.`
      : `You are inside the ${room.name.toLowerCase()}. Torchlight flickers on damp stone walls.`,
    state.happening,
  ];
  if (state.players.length > 0) paragraphs.push(`Also here: ${list(state.players)}.`);
  paragraphs.push(describePassages(state.surroundings));
  return paragraphs;
}

export function describeTile(state: GameState): string[] {
  if (state.dungeonRoom) return describeDungeonRoom(state);

  // The server decides what is happening (Chains/Game/HappeningService.cs): a creature here,
  // noises from next door, or peace.
  const paragraphs = [TILE_INTRO[state.tile.type] ?? 'You look around.'];

  // Where roads split (a Y, T or +) a sign tells how far each city is along the roads.
  if (state.roadSigns?.length) {
    paragraphs.push(`You see a road sign: ${state.roadSigns.map(describeSign).join('; ')}.`);
  }

  paragraphs.push(state.terrain ? `${state.happening} ${state.terrain}` : state.happening);

  // A dungeon only the character can see (their quest's), or one everybody knows.
  if (state.dungeon) {
    paragraphs.push(`You find the opening of a dungeon here: the ${state.dungeon.name.toLowerCase()}. A dark way leads down.`);
  }

  if (state.buildings.length > 0) {
    paragraphs.push(`Buildings here: ${list(state.buildings.map((b) => b.name))}.`);
  }

  paragraphs.push(
    state.players.length > 0
      ? `Also here: ${list(state.players)}.`
      : 'There is nobody else here.',
  );

  paragraphs.push(state.surroundings.map(describeSurrounding).join(' '));

  return paragraphs;
}
