import { useEffect, useId, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Col from 'react-bootstrap/Col';
import Modal from 'react-bootstrap/Modal';
import Row from 'react-bootstrap/Row';
import { ambushOf, api, errorMessage } from '../api';
import campImage from '../assets/scenes/camp.webp';
import { CAMP_HP, campOutcome, isCampFood, isFirewood, missingForCamp } from '../camp';
import { sleepChangesAnything } from '../sleep';
import type { Combat, GameState, Inventory, InventoryEntry, Item, PlayerVitals } from '../types';
import { VITALS, vitalMax } from '../vitals';
import ItemIcon from './ItemIcon';
import StatBar from './StatBar';

interface CampModalProps {
  player: PlayerVitals;
  onClose: () => void;
  /** After camping: the new state, and what was eaten. */
  onCamped: (state: GameState, eaten: Item[]) => void;
  /** A hostile creature attacked before the camp was made: the fight it started. */
  onAmbushed: (combat: Combat) => void;
}

/** "A, B and C". */
function listOf(names: string[]): string {
  return names.length < 2 ? names.join('') : `${names.slice(0, -1).join(', ')} and ${names[names.length - 1]}`;
}

/** What camping with this meal will be like, sentence by sentence, or why it can't be done. */
function describeCamp(player: PlayerVitals, inventory: Inventory, meal: Item[]): { lines: string[]; canCamp: boolean } {
  const carried = [...inventory.backpack, ...inventory.equipped];
  const missing = missingForCamp(carried);
  if (missing) return { lines: [missing], canCamp: false };

  const firewood = inventory.backpack.filter((e) => isFirewood(e.item)).reduce((sum, e) => sum + e.quantity, 0);
  const lines = [
    `You pitch your tent and light a fire with one bundle of firewood (${firewood - 1} left after tonight). ` +
      `A night's sleep by the fire restores all your energy and heals up to ${CAMP_HP} HP.`,
  ];

  const fed = meal.some((i) => (i.nourishmentValue ?? 0) > 0);
  const watered = meal.some((i) => (i.hydrationValue ?? 0) > 0);
  if (meal.length === 0) {
    lines.push(
      'Choose food or drink below for a meal: anything nourishing fills you up, anything to drink quenches your thirst. ' +
        'One of each, or one that does both, is all you need.',
    );
  } else {
    const does = [fed && 'fills you up', watered && 'quenches your thirst'].filter(Boolean).join(' and ');
    lines.push(`You cook ${listOf(meal.map((i) => i.name))}, which ${does}.`);
    // More than needed when some food could be left out and the meal would still do as much.
    const spare = meal.some((_, i) => {
      const without = campOutcome(player, meal.filter((__, j) => j !== i));
      const all = campOutcome(player, meal);
      return without.nourishment === all.nourishment && without.hydration === all.hydration;
    });
    if (spare) lines.push('That is more than you need: everything chosen is eaten.');
  }

  if (!sleepChangesAnything(player, campOutcome(player, meal))) {
    lines.push('You are already in full health, rested, fed and watered: making camp now would only waste the firewood.');
    return { lines, canCamp: false };
  }
  return { lines, canCamp: true };
}

/**
 * Making camp, opened from the Camp button or by clicking firewood in the character window: the camp picture, the
 * stat bars as they will be after the night (gains striped), what will happen, and the food and drink that can go
 * into the meal. Clicking food chooses it or puts it back; Proceed camps, Back closes without camping.
 */
export default function CampModal({ player, onClose, onCamped, onAmbushed }: CampModalProps) {
  const titleId = useId();
  const [inventory, setInventory] = useState<Inventory | null>(null);
  const [chosen, setChosen] = useState<number[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    api.inventory().then(setInventory).catch((e: unknown) => setError(errorMessage(e)));
  }, []);

  const food = inventory?.backpack.filter((e) => isCampFood(e.item)).sort((a, b) => a.backpackCell! - b.backpackCell!) ?? [];
  const meal = food.filter((e) => chosen.includes(e.id));
  const mealItems = meal.map((e) => e.item);
  const after = campOutcome(player, mealItems);
  const projected = { ...player, ...after };
  const plan = inventory && describeCamp(player, inventory, mealItems);

  const toggle = (entry: InventoryEntry) => () => {
    if (busy) return;
    setChosen((ids) => (ids.includes(entry.id) ? ids.filter((id) => id !== entry.id) : [...ids, entry.id]));
  };

  const camp = async () => {
    setBusy(true);
    setError(null);
    try {
      onCamped(await api.camp(meal.map((e) => e.id)), mealItems);
    } catch (e) {
      const fight = ambushOf(e);
      if (fight) {
        onAmbushed(fight);
        return;
      }
      setError(errorMessage(e));
      setBusy(false);
    }
  };

  return (
    <Modal show onHide={onClose} size="lg" aria-labelledby={titleId}>
      <Modal.Header closeButton>
        <Modal.Title as="h2" className="h5" id={titleId}>Make camp</Modal.Title>
      </Modal.Header>

      <Modal.Body>
        {error && <Alert variant="warning" className="py-2">{error}</Alert>}
        <Row className="g-4 mb-4">
          <Col md={6}>
            <img className="camp-image" src={campImage} alt="A tent and a campfire under the night sky" />
          </Col>
          <Col md={6} className="d-flex flex-column">
            <section aria-label="Stats after camping">
              <h3 className="h6 text-center">Stats</h3>
              {VITALS.map((vital) => (
                <StatBar
                  key={vital.key}
                  abbreviation={vital.abbreviation}
                  name={vital.name}
                  value={projected[vital.key]}
                  before={player[vital.key]}
                  max={vitalMax(player, vital.key)}
                  variant={vital.variant}
                  help={vital.help}
                />
              ))}
            </section>
            <section className="camp-happening border rounded p-3 bg-body-tertiary flex-grow-1" aria-label="What happens" aria-live="polite">
              {plan ? plan.lines.map((line) => <p key={line} className="mb-2">{line}</p>) : <p className="mb-0">Unpacking…</p>}
            </section>
          </Col>
        </Row>

        <h3 className="h6">Food and drink</h3>
        {inventory && food.length === 0 ? (
          <p className="small text-body-secondary">You carry nothing to cook.</p>
        ) : (
          <div className="backpack-grid camp-food" role="grid" aria-label="Food and drink" aria-multiselectable="true">
            {food.map((entry) => {
              const selected = chosen.includes(entry.id);
              return (
                <div key={entry.id} role="gridcell" aria-selected={selected} className={`item-cell${selected ? ' selected' : ''}`}>
                  <ItemIcon entry={entry} placement="top" onClick={toggle(entry)} />
                </div>
              );
            })}
          </div>
        )}
        <p className="small text-body-secondary mt-2 mb-0">Click food or drink to put it into the meal, or to take it out again.</p>
      </Modal.Body>

      <Modal.Footer className="justify-content-start">
        <Button variant="outline-secondary" onClick={onClose} disabled={busy}>Back</Button>
        <Button variant="primary" onClick={camp} disabled={busy || !plan?.canCamp}>Proceed</Button>
      </Modal.Footer>
    </Modal>
  );
}
