import { useEffect, useRef, useState } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Card from 'react-bootstrap/Card';
import Col from 'react-bootstrap/Col';
import Container from 'react-bootstrap/Container';
import Row from 'react-bootstrap/Row';
import { api, errorMessage } from '../api';
import EffectList from '../components/EffectList';
import Portrait from '../components/Portrait';
import StatBar from '../components/StatBar';
import Tooltip from '../components/Tooltip';
import { creatureImage } from '../creatureImages';
import { signed } from '../items';
import type { Combat, CombatHero, CombatRewards, CombatStatus } from '../types';
import { VITALS, vitalMax } from '../vitals';

// #region Static data

const ENDINGS: Record<Exclude<CombatStatus, 'Active'>, { variant: string; title: string }> = {
  Won: { variant: 'success', title: 'Victory!' },
  Lost: { variant: 'danger', title: 'Defeat' },
  Fled: { variant: 'secondary', title: 'You fled' },
};

// #endregion

// #region Pieces

/** "6 damage", or "6 damage, +1" when the stats add to hitting and damage (Agility for a bow...). */
function weaponLine(hero: CombatHero): string {
  const modifier = hero.attackModifier ?? 0;
  return modifier === 0 ? `${hero.weaponDamage} damage` : `${hero.weaponDamage} damage, ${signed(modifier)}`;
}

/** "No arrows", "1 arrow", "12 arrows". */
function arrowsLine(arrows: number): string {
  if (arrows === 0) return 'No arrows';
  return `${arrows} ${arrows === 1 ? 'arrow' : 'arrows'}`;
}

/** "a Dagger and 2 Apples" */
function lootLine(rewards: CombatRewards): string {
  const names = rewards.loot.map((l) => (l.quantity === 1 ? l.item.name : `${l.quantity} × ${l.item.name}`));
  return names.length < 2 ? names.join('') : `${names.slice(0, -1).join(', ')} and ${names[names.length - 1]}`;
}

/**
 * "Victory! +3 experience, +4 gold, +10 HP", what the creature left, and the way on: to the loot if it left
 * anything, else back to the map. Going back to the map leaves the loot behind.
 */
function Ending({ combat, onLeave, onLoot }: { combat: Combat; onLeave: () => void; onLoot: () => void }) {
  if (combat.status === 'Active') return null;
  const { variant, title } = ENDINGS[combat.status];
  const rewards = combat.rewards;
  const hasLoot = (rewards?.loot.length ?? 0) > 0;
  return (
    <Alert variant={variant} role="status" transition={false}>
      <Alert.Heading as="h2" className="h5">{title}</Alert.Heading>
      {rewards && (
        <p className="mb-2">
          +{rewards.experience} experience, +{rewards.gold} gold, +{rewards.healed} HP
        </p>
      )}
      {rewards && hasLoot && <p className="mb-2">It left {lootLine(rewards)}.</p>}
      <div className="d-flex gap-2">
        {hasLoot && (
          <Button variant="primary" onClick={onLoot} autoFocus>
            Loot
          </Button>
        )}
        <Button variant={hasLoot ? 'outline-secondary' : 'primary'} onClick={onLeave} autoFocus={!hasLoot}>
          {hasLoot ? 'Leave it, back to the map' : 'Back to the map'}
        </Button>
      </div>
    </Alert>
  );
}

// #endregion

interface CombatPageProps {
  combat: Combat;
  /** Gets the fight as the server answers after each action. */
  onChange: (combat: Combat) => void;
  /** Back to the map; anything the creature left is left behind. */
  onLeave: () => void;
  /** On to the loot screen after a win. */
  onLoot: () => void;
}

/**
 * The combat screen: the player on the left, the creature on the right, actions and the log below.
 * The server plays the creature's turns; each button sends one action and shows the fight it answers with.
 * When the fight ends, the answer's status (Won, Lost or Fled) is shown until the player goes back.
 */
export default function CombatPage({ combat, onChange, onLeave, onLoot }: CombatPageProps) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const logRef = useRef<HTMLOListElement>(null);
  const { hero, foe } = combat;
  const active = combat.status === 'Active';
  const foeImage = creatureImage(foe.imageKey);

  // Keep the newest log line in view.
  useEffect(() => {
    logRef.current?.scrollTo?.({ top: logRef.current.scrollHeight });
  }, [combat.log.length]);

  const act = async (call: () => Promise<Combat>) => {
    if (busy) return;
    setBusy(true);
    setError(null);
    try {
      onChange(await call());
    } catch (e) {
      setError(errorMessage(e));
    } finally {
      setBusy(false);
    }
  };

  return (
    <Container as="main" className="py-4">
      {error && <Alert variant="warning" className="py-2">{error}</Alert>}
      <Ending combat={combat} onLeave={onLeave} onLoot={onLoot} />

      <Row className="g-4">
        {/* The player */}
        <Col as="section" md={6} aria-label={hero.name}>
          <div className="combat-picture mb-2">
            <Portrait index={hero.portraitIndex} width={200} label={`${hero.name}'s portrait`} />
          </div>
          <h2 className="h5 text-center">{hero.name}</h2>
          <p className="text-center small text-body-secondary">
            Level {hero.level} · Defense {hero.defense} · {hero.weaponName ?? 'Bare hands'} ({weaponLine(hero)})
            {hero.arrows != null && <> · {arrowsLine(hero.arrows)}</>}
            {hero.offHandName && <> · {hero.offHandName} ({hero.offHandDamage} damage)</>}
          </p>

          <section className="mb-3" aria-label="Stats">
            <h3 className="h6 text-center">Stats</h3>
            {VITALS.map((vital) => (
              <StatBar
                key={vital.key}
                abbreviation={vital.abbreviation}
                name={vital.name}
                variant={vital.variant}
                help={vital.help}
                value={hero[vital.key]}
                max={vitalMax(hero, vital.key)}
              />
            ))}
          </section>

          <EffectList effects={hero.effects} />

          {active && (
            <div className="combat-actions" role="group" aria-label="Actions">
              <Button variant="danger" disabled={busy} onClick={() => act(api.attack)}>
                Main hand attack
              </Button>
              <Tooltip text="Spells are not here yet." look="plain">
                <Button variant="outline-secondary" className="w-100 h-100" disabled>
                  Spell attack
                </Button>
              </Tooltip>
              <Button variant="outline-secondary" disabled={busy} onClick={() => act(api.flee)}>
                Flee
              </Button>
            </div>
          )}
        </Col>

        {/* The creature */}
        <Col as="section" md={6} aria-label={foe.name}>
          <div className="combat-picture mb-2">
            {foeImage ? (
              <img src={foeImage} alt={foe.name} />
            ) : (
              <div className="combat-picture-empty" role="img" aria-label={foe.name} />
            )}
          </div>
          <h2 className="h5 text-center">{foe.name}</h2>
          <p className="text-center small text-body-secondary">
            Challenge {foe.challengeRating} · {foe.hostility}
          </p>

          <section className="mb-3" aria-label="Foe stats">
            <h3 className="h6 text-center">Stats</h3>
            <StatBar abbreviation="HP" name="Foe health" variant="danger" help="If it reaches 0, it dies."
              value={foe.hp} max={foe.maxHp} />
            <StatBar abbreviation="MO" name="Foe morale" variant="primary"
              help="Its will to fight. Set by its health when the fight starts; critical hits lower it. At 0 it gives up and dies."
              value={foe.morale} max={foe.fullMorale} />
          </section>

          <EffectList effects={foe.effects} label="Foe effects" />
        </Col>
      </Row>

      <Card as="section" body className="bg-body-tertiary mt-4" aria-label="Combat log">
        <h3 className="h6">What happens</h3>
        <ol className="combat-log list-unstyled mb-0" ref={logRef} aria-live="polite">
          {combat.log.map((line, index) => (
            // The log only grows (old lines drop off the top), so the position is a fine key.
            <li key={index}>{line}</li>
          ))}
        </ol>
      </Card>
    </Container>
  );
}
