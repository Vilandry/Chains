import type { ActiveEffect } from '../types';
import Tooltip from './Tooltip';

/** Boxes shown even when empty, so the layout doesn't jump when an effect comes or goes. */
export const EFFECT_SLOTS = 4;

/** "3 steps left", "1 step left", "until cleansed", "while it lasts" (a condition). */
export function effectDuration(effect: ActiveEffect): string {
  if (effect.isCondition) return 'while it lasts';
  if (effect.stepsLeft == null) return 'until cleansed';
  return `${effect.stepsLeft} ${effect.stepsLeft === 1 ? 'step' : 'steps'} left`;
}

/** "Poisoned II" → "PII": the short label inside a box. */
function shortLabel(effect: ActiveEffect): string {
  const [first, ...rest] = effect.name.split(' ');
  return first.slice(0, 2) + rest.join('');
}

interface EffectListProps {
  effects: ActiveEffect[];
  /** The section's label, e.g. "Effects" or "Foe effects". */
  label?: string;
}

/**
 * The effects someone is under, as small boxes: green for buffs, red for debuffs. Hover or focus a box for its
 * name, what it does and how long it lasts.
 */
export default function EffectList({ effects, label = 'Effects' }: EffectListProps) {
  const empty = Math.max(0, EFFECT_SLOTS - effects.length);
  return (
    <section className="mb-3" aria-label={label}>
      <h3 className="h6">Effects</h3>
      <div className="effect-slots">
        {effects.map((effect) => (
          <Tooltip
            key={effect.kind}
            look="plain"
            text={
              <>
                <strong>{effect.name}</strong> ({effectDuration(effect)})
                <br />
                {effect.description}
              </>
            }
          >
            <span className={`effect-slot effect-${effect.polarity.toLowerCase()}`} aria-label={effect.name}>
              {shortLabel(effect)}
            </span>
          </Tooltip>
        ))}
        {Array.from({ length: empty }, (_, i) => (
          <span key={`empty-${i}`} className="effect-slot" title="No effect" />
        ))}
      </div>
      {effects.length === 0 && <span className="visually-hidden">None</span>}
    </section>
  );
}
