import { useCallback, useEffect, useRef, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Badge from 'react-bootstrap/Badge';
import Button from 'react-bootstrap/Button';
import Card from 'react-bootstrap/Card';
import Col from 'react-bootstrap/Col';
import Container from 'react-bootstrap/Container';
import Row from 'react-bootstrap/Row';
import { ambushOf, api, errorMessage } from '../api';
import { useAuth } from '../AuthContext';
import CampModal from '../components/CampModal';
import DigModal from '../components/DigModal';
import PlayerModal from '../components/PlayerModal';
import BuildingPage from './BuildingPage';
import CombatPage from './CombatPage';
import LootPage from './LootPage';
import EffectList from '../components/EffectList';
import Portrait from '../components/Portrait';
import StatBar from '../components/StatBar';
import Tooltip from '../components/Tooltip';
import { describeTile } from '../describeTile';
import { tileImage } from '../tileImages';
import type { BuildingSummary, Combat, DigFinds, Direction, GameState, Item, TileType } from '../types';
import { VITALS, vitalMax } from '../vitals';
import '../game.css';

/** What one dig costs in energy (DigRules.EnergyCost on the server). */
const DIG_ENERGY = 10;

// #region Static data

// The ︎ after each arrow asks for the plain text glyph; without it Windows draws ◀ and ▶ as emoji.
const MOVES: readonly { direction: Direction; className: string; arrow: string; keys: string[] }[] = [
  { direction: 'North', className: 'north', arrow: '▲︎', keys: ['ArrowUp', 'w', 'W'] },
  { direction: 'West', className: 'west', arrow: '◀︎', keys: ['ArrowLeft', 'a', 'A'] },
  { direction: 'East', className: 'east', arrow: '▶︎', keys: ['ArrowRight', 'd', 'D'] },
  { direction: 'South', className: 'south', arrow: '▼︎', keys: ['ArrowDown', 's', 'S'] },
];

// #endregion

// #region Helpers

/** Whether the server said the way in `direction` is open (no wall, not the edge of the map). */
/**
 * Arrows pointing onto a road are brown, towards a city green, towards water blue (and disabled: nobody can walk
 * there): the extra class and the word for the label.
 */
const ARROW_MARKS: Partial<Record<TileType, { className: string; word: string }>> = {
  Road: { className: 'to-road', word: 'road' },
  City: { className: 'to-city', word: 'city' },
  Water: { className: 'to-water', word: 'water' },
};

function arrowMark(state: GameState | null, direction: Direction) {
  const type = state?.surroundings.find((s) => s.direction === direction)?.type;
  return type ? ARROW_MARKS[type] : undefined;
}

const OPPOSITE: Record<Direction, Direction> = { North: 'South', South: 'North', East: 'West', West: 'East' };

/**
 * The way back to where the player came from, remembered on this page only (lost on logout or reload). It holds
 * the tile it was walked onto, so it no longer counts once the player is elsewhere (e.g. sent home after a defeat).
 */
interface CameFrom {
  x: number;
  y: number;
  direction: Direction;
}

function canMoveIn(state: GameState | null, direction: Direction): boolean {
  return state?.surroundings.some((s) => s.direction === direction && s.canMove) ?? false;
}

/** True when a key press is meant for a text field, so it must not move the character. */
function isTyping(target: EventTarget | null): boolean {
  return target instanceof HTMLElement && (target.isContentEditable || /^(INPUT|TEXTAREA|SELECT)$/.test(target.tagName));
}

interface Message {
  kind: 'info' | 'warning';
  text: string;
}

// #endregion

/**
 * The main game screen: tile picture, movement pad and stats on the left, the description on the right.
 * All game state comes from the server; this page only shows it and sends moves.
 */
/**
 * What one gathering found: food and water from how much nourishment and hydration went up, and whether a bundle of
 * firewood went into the backpack (`firewood`) or had to be left for want of room (`firewoodLeft`).
 */
function describeGathering(food: number, water: number, firewood = false, firewoodLeft = false): string {
  const found = [food > 0 && `${food} food`, water > 0 && `${water} water`, firewood && 'a bundle of firewood']
    .filter((part): part is string => Boolean(part));
  const text = found.length === 0
    ? 'You search the area but find nothing to eat or drink.'
    : `You search the area and find ${found.slice(0, -1).join(', ')}${found.length > 1 ? ' and ' : ''}${found[found.length - 1]}.`;
  return firewoodLeft ? `${text} You find firewood too, but your backpack is full.` : text;
}

/** The morning after camping, and the meal of the night before. */
function describeCamping(eaten: Item[]): string {
  const meal = eaten.length > 0 ? ` after a meal of ${eaten.map((i) => i.name).join(' and ')}` : '';
  return `You make camp and sleep by the fire${meal}. You wake up fully rested.`;
}

export default function GamePage() {
  const { logout } = useAuth();
  const [state, setState] = useState<GameState | null>(null);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [message, setMessage] = useState<Message | null>(null);
  const [moving, setMoving] = useState(false);
  const [showPlayer, setShowPlayer] = useState(false);
  const [showCamp, setShowCamp] = useState(false);
  // What the last dig turned up, shown in the dig window, or null.
  const [dug, setDug] = useState<{ finds: DigFinds; message: string } | null>(null);
  // The fight in progress, or null on the map.
  const [combat, setCombat] = useState<Combat | null>(null);
  const [starting, setStarting] = useState(false);
  const movingRef = useRef(false);
  // Kept in this page's state, which outlives fights, loot and buildings (they render inside this page).
  const [cameFrom, setCameFrom] = useState<CameFrom | null>(null);
  // Bumped when the character window closes, so a building view reloads what may have changed there.
  const [inventoryVersion, setInventoryVersion] = useState(0);
  const closePlayer = useCallback(() => {
    setShowPlayer(false);
    setInventoryVersion((v) => v + 1);
  }, []);
  // Eating in the character window changes the vitals shown here too.
  const consumed = useCallback(
    (vitals: { nourishment: number; hydration: number }) =>
      setState((current) => current && { ...current, player: { ...current.player, ...vitals } }),
    [],
  );

  // #region Loading and moving

  // Loads the map state, and the fight too if the character is in one (e.g. after a page reload).
  const load = useCallback(async () => {
    try {
      const next = await api.gameState();
      setCombat(next.inCombat ? await api.combat() : null);
      setState(next);
    } catch (error) {
      setLoadError(errorMessage(error));
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  // A hostile creature here attacked instead of letting the action happen: straight to the fight it started.
  const ambushed = useCallback((fight: Combat) => {
    setShowCamp(false);
    setMessage(null);
    setCombat(fight);
  }, []);

  // A move, rest or gather that didn't happen: an ambush, or a reason to show.
  const failed = useCallback(
    (error: unknown) => {
      const fight = ambushOf(error);
      if (fight) ambushed(fight);
      else setMessage({ kind: 'warning', text: errorMessage(error) });
    },
    [ambushed],
  );

  const move = useCallback(async (direction: Direction) => {
    // A ref, not state: state updates are not visible until the next render,
    // so two quick presses could both pass a state check and send two moves.
    if (movingRef.current) return;
    movingRef.current = true;
    setMoving(true);
    try {
      // The server answers with the whole new state, so one request updates the entire page.
      const next = await api.move(direction);
      setState(next);
      setCameFrom({ x: next.tile.x, y: next.tile.y, direction: OPPOSITE[direction] });
      setMessage({ kind: 'info', text: `You walk ${direction.toLowerCase()}.` });
    } catch (error) {
      failed(error);
    } finally {
      movingRef.current = false;
      setMoving(false);
    }
  }, [failed]);

  // Resting stays on the tile, so it shares the moving guard: no rest and move at the same moment.
  const rest = useCallback(async () => {
    if (movingRef.current) return;
    movingRef.current = true;
    setMoving(true);
    try {
      const before = state?.player.hp ?? 0;
      const next = await api.rest();
      setState(next);
      setMessage({ kind: 'info', text: `You rest for a while and recover ${next.player.hp - before} HP.` });
    } catch (error) {
      failed(error);
    } finally {
      movingRef.current = false;
      setMoving(false);
    }
  }, [state, failed]);

  // Gathering stays on the tile too, under the same guard. The message says what was found, from the vitals.
  const gather = useCallback(async () => {
    if (movingRef.current) return;
    movingRef.current = true;
    setMoving(true);
    try {
      const before = state?.player;
      const { state: next, firewood, firewoodLeft } = await api.gather();
      setState(next);
      const food = next.player.nourishment - (before?.nourishment ?? next.player.nourishment);
      const water = next.player.hydration - (before?.hydration ?? next.player.hydration);
      setMessage({ kind: 'info', text: describeGathering(food, water, firewood, firewoodLeft) });
    } catch (error) {
      failed(error);
    } finally {
      movingRef.current = false;
      setMoving(false);
    }
  }, [state, failed]);

  // Digging stays on the tile too, under the same guard. Finds open the dig window; the vitals and effects come
  // from a fresh state (a dig is a step).
  const dig = useCallback(async () => {
    if (movingRef.current) return;
    movingRef.current = true;
    setMoving(true);
    try {
      const result = await api.dig();
      setState(await api.gameState());
      setMessage({ kind: result.outcome === 'ShovelBroke' ? 'warning' : 'info', text: result.message });
      if (result.finds.items.length > 0) setDug({ finds: result.finds, message: result.message });
    } catch (error) {
      failed(error);
    } finally {
      movingRef.current = false;
      setMoving(false);
    }
  }, [failed]);

  // Camping happens in its own window (CampModal); the Camp button and firewood in the character window open it.
  const openCamp = useCallback(() => {
    setShowPlayer(false);
    setShowCamp(true);
  }, []);

  const camped = useCallback((next: GameState, eaten: Item[]) => {
    setShowCamp(false);
    setState(next);
    setMessage({ kind: 'info', text: describeCamping(eaten) });
  }, []);

  // #endregion

  // #region Keyboard controls (arrow keys and WASD)

  useEffect(() => {
    const handleKey = (event: KeyboardEvent) => {
      // While the player or camp window or a fight is open, the keys belong to it; inside a building nobody walks.
      if (showPlayer || showCamp || dug || combat || state?.building || state?.hasLoot || event.ctrlKey || event.metaKey || event.altKey || isTyping(event.target)) return;
      const entry = MOVES.find((m) => m.keys.includes(event.key));
      if (!entry) return;
      event.preventDefault(); // stop the arrow keys from scrolling the page
      if (canMoveIn(state, entry.direction)) {
        move(entry.direction);
      }
    };
    window.addEventListener('keydown', handleKey);
    return () => window.removeEventListener('keydown', handleKey);
  }, [state, move, showPlayer, showCamp, dug, combat]);

  // #endregion

  // #region Combat

  const startCombat = async (creatureId: number) => {
    setStarting(true);
    try {
      setCombat(await api.startCombat(creatureId));
      setMessage(null);
    } catch (error) {
      setMessage({ kind: 'warning', text: errorMessage(error) });
    } finally {
      setStarting(false);
    }
  };

  // After the fight: back to the map, which may have changed (the creature is gone, or the player woke up elsewhere).
  // Whatever the creature left is left behind.
  const leaveCombat = useCallback(async () => {
    const hadLoot = (combat?.rewards?.loot.length ?? 0) > 0;
    setCombat(null);
    if (hadLoot) await api.leaveLoot().catch(() => {});
    load();
  }, [combat, load]);

  // On to the loot: the reloaded state says there is some, which shows the loot screen.
  const lootCombat = useCallback(() => {
    setCombat(null);
    load();
  }, [load]);

  // The loot screen is done (all taken or the rest left): back to the map.
  const leaveLoot = useCallback(() => {
    load();
  }, [load]);

  // #endregion

  // #region Buildings

  const enterBuilding = async (building: BuildingSummary) => {
    if (movingRef.current) return;
    movingRef.current = true;
    setMoving(true);
    try {
      await api.enterBuilding(building.id);
      setState(await api.gameState());
      setMessage(null);
    } catch (error) {
      setMessage({ kind: 'warning', text: errorMessage(error) });
    } finally {
      movingRef.current = false;
      setMoving(false);
    }
  };

  const leaveBuilding = useCallback(async () => {
    const name = state?.building?.name;
    await load();
    setMessage({ kind: 'info', text: `You leave ${name ?? 'the building'}.` });
  }, [load, state]);

  // TESTING ONLY: the tavern's quest panel put the character on the dungeon's tile.
  const teleported = useCallback(async () => {
    await load();
    setCameFrom(null);
    setMessage({ kind: 'info', text: 'In a blink you stand before the dungeon of your quest.' });
  }, [load]);

  // #endregion

  // #region Dungeons

  // Entering, leaving and (testing) going back to the tavern answer with nothing: the state is reloaded.
  const dungeonAction = async (call: () => Promise<unknown>, text: string) => {
    if (movingRef.current) return;
    movingRef.current = true;
    setMoving(true);
    try {
      await call();
      setState(await api.gameState());
      setCameFrom(null);
      setMessage({ kind: 'info', text });
    } catch (error) {
      setMessage({ kind: 'warning', text: errorMessage(error) });
    } finally {
      movingRef.current = false;
      setMoving(false);
    }
  };

  // #endregion

  if (loadError) {
    return (
      <Container as="main" className="py-5">
        <Alert variant="danger">{loadError}</Alert>
      </Container>
    );
  }

  if (!state) {
    return <Container as="main" className="py-5">Loading...</Container>;
  }

  const { player, tile, dungeonRoom } = state;
  const image = tileImage(tile.imageKey);
  const creature = state.creatures[0]; // a tile holds at most one

  if (combat) {
    return <CombatPage combat={combat} onChange={setCombat} onLeave={leaveCombat} onLoot={lootCombat} />;
  }

  if (state.hasLoot) {
    return <LootPage onLeave={leaveLoot} />;
  }

  return (
    <Container as="main" className="py-4">
      <header className="d-flex align-items-center gap-3 mb-4">
        <button
          type="button"
          className="portrait-button"
          title="Character and inventory"
          aria-haspopup="dialog"
          onClick={() => setShowPlayer(true)}
        >
          <Portrait index={player.portraitIndex} width={48} label={`Open ${player.name}'s character window`} />
        </button>
        <div className="flex-grow-1">
          <div className="fw-semibold">{player.name}</div>
          <div className="small text-body-secondary">Level {player.level}</div>
        </div>
        <Button variant="outline-secondary" size="sm" onClick={logout}>
          Log out
        </Button>
      </header>

      {state.building ? (
        <BuildingPage
          player={player}
          tile={tile}
          refreshKey={inventoryVersion}
          onLeave={leaveBuilding}
          onRested={load}
          onTeleported={teleported}
        />
      ) : (
        <Row className="g-4">
          {/* Left column: picture, movement and stats */}
          <Col md={5} lg={4}>
            {image ? (
              <img className="tile-image mb-3" src={image} alt={`${tile.type} at (${tile.x}, ${tile.y})`} />
            ) : (
              <div className="tile-image mb-3" role="img" aria-label="No picture for this place" />
            )}

            <div className="text-center mb-3">
              {dungeonRoom ? (
                <Badge bg="dark">Dungeon: {dungeonRoom.name}{dungeonRoom.isBossRoom ? ', boss room' : ''}</Badge>
              ) : (
              <Tooltip text="How dangerous this place is, from 0 (a city, always safe) to 20. It will decide what can happen here.">
                <Badge bg={tile.challengeRating === 0 ? 'success' : 'secondary'}>
                  {tile.challengeRating === 0
                    ? 'Safe: city'
                    : `${tile.type === 'Road' ? 'Road, danger' : 'Danger'} ${tile.challengeRating}`}
                </Badge>
              </Tooltip>
              )}
            </div>

            <nav className="move-pad mb-4" aria-label="Movement">
              {/* Top corners: actions on the spot. */}
              <Button
                variant="outline-success"
                className="rest"
                title="Rest: use 5 nourishment and 5 hydration to recover 5% HP"
                disabled={moving}
                onClick={rest}
              >
                Rest
              </Button>
              <Button
                variant="outline-success"
                className="camp"
                title="Camp: burn one firewood (camp supplies needed) to sleep by the fire and wake fully rested; a meal fills you up too"
                disabled={moving || !!dungeonRoom}
                onClick={openCamp}
              >
                Camp
              </Button>
              {/* Bottom left: searching the land for food and water. */}
              <Button
                variant="outline-success"
                className="gather"
                title="Gather: search for food and water here, for some energy. Rich, wet land gives more; rough land tires more."
                disabled={moving || !!dungeonRoom}
                onClick={gather}
              >
                Gather
              </Button>
              {/* Bottom right: digging for buried things, with a shovel. */}
              <Button
                variant="outline-success"
                className="dig"
                title={`Dig: look for buried things here with a shovel, for ${DIG_ENERGY} energy. The shovel may break.`}
                disabled={moving || !!dungeonRoom}
                onClick={dig}
              >
                Dig
              </Button>
              {/* In the middle of the arrows: a dot when a creature is here, yellow if neutral, red if hostile. */}
              {creature && (
                <span
                  className={`creature-marker ${creature.hostility === 'Hostile' ? 'hostile' : 'neutral'}`}
                  role="img"
                  aria-label={`A ${creature.hostility.toLowerCase()} ${creature.name.toLowerCase()} is here`}
                  title={`A ${creature.hostility.toLowerCase()} ${creature.name.toLowerCase()} is here`}
                />
              )}
              {/* Arrows pointing onto a road are brown, towards a city green, towards water blue. They are solid,
                  except the way back to where the player came from, which is only outlined. */}
              {MOVES.map(({ direction, className, arrow }) => {
                const mark = arrowMark(state, direction);
                const back =
                  cameFrom?.direction === direction && cameFrom.x === tile.x && cameFrom.y === tile.y;
                const label = `Go ${direction.toLowerCase()}${mark ? ` (${mark.word})` : ''}${back ? ', the way you came' : ''}`;
                return (
                  <Button
                    key={direction}
                    variant={back ? 'outline-secondary' : 'secondary'}
                    className={mark ? `${className} ${mark.className}` : className}
                    aria-label={label}
                    title={label}
                    disabled={moving || !canMoveIn(state, direction)}
                    onClick={() => move(direction)}
                  >
                    {arrow}
                  </Button>
                );
              })}
            </nav>

            <section aria-label="Stats">
              <h2 className="h6 text-center">Stats</h2>
              {VITALS.map((vital) => (
                <StatBar
                  key={vital.key}
                  abbreviation={vital.abbreviation}
                  name={vital.name}
                  variant={vital.variant}
                  help={vital.help}
                  value={player[vital.key]}
                  max={vitalMax(player, vital.key)}
                />
              ))}
            </section>

            <EffectList effects={state.effects} />
          </Col>

          {/* Right column: what is happening here */}
          <Col md={7} lg={8}>
            <Card as="section" body className="description-panel bg-body-tertiary" aria-label="What is happening">
              {message && (
                <Alert variant={message.kind} className="py-2" role="status" transition={false}>
                  {message.text}
                </Alert>
              )}
              {/* The paragraphs are always in the same order, so their position is a stable key. */}
              {describeTile(state).map((paragraph, index) => (
                <p key={index}>{paragraph}</p>
              ))}
              {state.buildings.length > 0 && (
                <div className="d-flex flex-wrap gap-2 mb-3">
                  {state.buildings.map((building) => (
                    <Button
                      key={building.id}
                      variant="outline-primary"
                      disabled={moving}
                      onClick={() => enterBuilding(building)}
                    >
                      Enter {building.name}
                    </Button>
                  ))}
                </div>
              )}
              {(state.dungeon || dungeonRoom?.isEntry || dungeonRoom?.bossDefeated) && (
                <div className="d-flex flex-wrap gap-2 mb-3">
                  {state.dungeon && (
                    <Button
                      variant="outline-dark"
                      disabled={moving}
                      onClick={() => dungeonAction(
                        () => api.enterDungeon(state.dungeon!.id),
                        `You climb down into the ${state.dungeon!.name.toLowerCase()}.`,
                      )}
                    >
                      Enter Dungeon
                    </Button>
                  )}
                  {dungeonRoom?.isEntry && (
                    <Button
                      variant="outline-primary"
                      disabled={moving}
                      onClick={() => dungeonAction(api.leaveDungeon, 'You climb back out into the daylight.')}
                    >
                      Leave the dungeon
                    </Button>
                  )}
                  {dungeonRoom?.bossDefeated && (
                    <Button
                      variant="outline-secondary"
                      disabled={moving}
                      title="Testing only"
                      onClick={() => dungeonAction(api.returnToTavern, 'You are back at the tavern. The innkeeper raises a mug to you.')}
                    >
                      Take me back to the Tavern (testing)
                    </Button>
                  )}
                </div>
              )}
              {creature && (creature.beingFought ? (
                <p className="text-body-secondary">Someone else is fighting it.</p>
              ) : (
                <div>
                  <Button variant="danger" disabled={starting} onClick={() => startCombat(creature.id)}>
                    Attack the {creature.name.toLowerCase()}
                  </Button>
                </div>
              ))}
            </Card>
          </Col>
        </Row>
      )}

      {showPlayer && <PlayerModal player={player} onClose={closePlayer} onConsumed={consumed} onCamp={openCamp} />}
      {dug && <DigModal finds={dug.finds} message={dug.message} onClose={() => setDug(null)} />}
      {showCamp && <CampModal player={player} onClose={() => setShowCamp(false)} onCamped={camped} onAmbushed={ambushed} />}
    </Container>
  );
}
