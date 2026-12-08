import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import type { ActiveEffect } from '../types';
import EffectList, { EFFECT_SLOTS, effectDuration } from './EffectList';

const poisoned: ActiveEffect = {
  kind: 'Poisoned', name: 'Poisoned II', level: 2, polarity: 'Debuff',
  description: 'Loses 4 HP every step.', stepsLeft: 3, isCondition: false,
};

const fortified: ActiveEffect = {
  kind: 'Fortified', name: 'Fortified', level: 1, polarity: 'Buff',
  description: '+2 defense.', stepsLeft: null, isCondition: false,
};

describe('EffectList', () => {
  it('shows each effect as a box coloured by polarity, and fills the rest with empty boxes', () => {
    const { container } = render(<EffectList effects={[poisoned, fortified]} />);

    expect(screen.getByLabelText('Poisoned II')).toHaveClass('effect-debuff');
    expect(screen.getByLabelText('Fortified')).toHaveClass('effect-buff');
    expect(container.querySelectorAll('.effect-slot')).toHaveLength(EFFECT_SLOTS);
  });

  it('says what an effect does and how long it lasts on hover', async () => {
    render(<EffectList effects={[poisoned]} />);

    await userEvent.hover(screen.getByLabelText('Poisoned II'));

    expect(await screen.findByText('Loses 4 HP every step.', { exact: false })).toBeInTheDocument();
    expect(screen.getByText(/3 steps left/)).toBeInTheDocument();
  });

  it('describes every kind of duration', () => {
    expect(effectDuration({ ...poisoned, stepsLeft: 1 })).toBe('1 step left');
    expect(effectDuration(fortified)).toBe('until cleansed');
    expect(effectDuration({ ...fortified, isCondition: true })).toBe('while it lasts');
  });

  it('says None to screen readers when there are no effects', () => {
    render(<EffectList effects={[]} />);
    expect(screen.getByText('None')).toBeInTheDocument();
  });
});
