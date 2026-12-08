import { useId, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Form from 'react-bootstrap/Form';
import Modal from 'react-bootstrap/Modal';
import { errorMessage } from '../api';
import { sleepChangesAnything, sleepOutcome } from '../sleep';
import type { PlayerVitals, TavernRoom } from '../types';
import { VITALS, vitalMax } from '../vitals';
import StatBar from './StatBar';

interface RestModalProps {
  tavernName: string;
  player: PlayerVitals;
  /** The tavern's rooms, the best first: what each costs and heals (the server's TavernRules). */
  rooms: TavernRoom[];
  purse: number;
  onClose: () => void;
  /** Rents the chosen room; a rejection is shown here and the window stays open. */
  onConfirm: (room: TavernRoom) => Promise<void>;
}

function coins(amount: number): string {
  return `${amount} ${amount === 1 ? 'coin' : 'coins'}`;
}

/**
 * Asks before renting a tavern room: which room (a dropdown when there are cheaper ones), its price against the
 * purse, and the stats as they will be in the morning (gains striped). Supper and drink come with every room, so
 * Nourishment and Hydration fill up as well as Energy. It starts on the best room the purse covers.
 */
export default function RestModal({ tavernName, player, rooms, purse, onClose, onConfirm }: RestModalProps) {
  const titleId = useId();
  const roomId = useId();
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const [tier, setTier] = useState(() => (rooms.find((r) => r.price <= purse) ?? rooms[0]).tier);
  const room = rooms.find((r) => r.tier === tier) ?? rooms[0];

  const after = sleepOutcome(player, room.hp, true, true);
  const projected = { ...player, ...after };
  const affordable = purse >= room.price;
  const worthIt = sleepChangesAnything(player, after);
  const why = !affordable
    ? `You have only ${coins(purse)}.`
    : !worthIt
      ? 'You are already in full health, rested, fed and watered: a room now would only waste your coins.'
      : null;

  const confirm = async () => {
    setBusy(true);
    setError(null);
    try {
      await onConfirm(room);
    } catch (e) {
      setError(errorMessage(e));
      setBusy(false);
    }
  };

  return (
    <Modal show onHide={onClose} aria-labelledby={titleId}>
      <Modal.Header closeButton>
        <Modal.Title as="h2" className="h5" id={titleId}>Rent a room</Modal.Title>
      </Modal.Header>

      <Modal.Body>
        {error && <Alert variant="warning" className="py-2">{error}</Alert>}
        {rooms.length > 1 && (
          <Form.Group className="mb-3" controlId={roomId}>
            <Form.Label>Room</Form.Label>
            <Form.Select
              value={tier}
              disabled={busy}
              onChange={(e) => { setTier(Number(e.target.value)); setError(null); }}
            >
              {rooms.map((r) => (
                <option key={r.tier} value={r.tier}>{`${r.name}: ${coins(r.price)}, heals ${r.hp} HP`}</option>
              ))}
            </Form.Select>
          </Form.Group>
        )}
        <p>
          {rooms.length > 1 ? `The ${room.name.toLowerCase()}` : 'A room'} for the night at {tavernName} costs{' '}
          <strong>{coins(room.price)}</strong>. You have {coins(purse)}.
        </p>
        <p>
          A night's sleep restores all your energy and heals up to {room.hp} HP. Supper and drink come with the room,
          so you wake up fed and watered.
        </p>
        <section aria-label="Stats after the night">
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
        {why && <p className="text-warning-emphasis mb-0 mt-2" role="status">{why}</p>}
      </Modal.Body>

      <Modal.Footer className="justify-content-start">
        <Button variant="outline-secondary" onClick={onClose} disabled={busy}>Back</Button>
        <Button variant="primary" onClick={confirm} disabled={busy || why !== null}>
          Pay {coins(room.price)} and sleep
        </Button>
      </Modal.Footer>
    </Modal>
  );
}
