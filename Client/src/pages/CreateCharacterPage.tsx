import { useState, type ChangeEvent, type FormEvent } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Container from 'react-bootstrap/Container';
import Form from 'react-bootstrap/Form';
import { useNavigate } from 'react-router-dom';
import { ApiError, errorMessage } from '../api';
import { useAuth } from '../AuthContext';
import FormField from '../components/FormField';
import Portrait, { PORTRAIT_COUNT } from '../components/Portrait';
import {
  MAX_STAT,
  MIN_STAT,
  NAME_MAX_LENGTH,
  NAME_MAX_SPACES,
  STATS,
  canDecrease,
  canIncrease,
  initialStats,
  remainingPoints,
  validateCharacter,
} from '../character';
import type { StatKey } from '../types';
import { firstErrors, type FormErrors } from '../validation';

/**
 * Step 2 of registration: pick a name, a portrait and spend the stat points.
 * The arrows enforce the stat rules as you click; the server checks everything again on submit.
 */
export default function CreateCharacterPage() {
  const { createPlayer, logout } = useAuth();
  const navigate = useNavigate();
  const [name, setName] = useState('');
  const [portraitIndex, setPortraitIndex] = useState(0);
  const [stats, setStats] = useState(initialStats);
  const [errors, setErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);

  const remaining = remainingPoints(stats);

  // #region Portrait and stat arrows

  // Wraps around: "<" on the first portrait goes to the last one.
  const cyclePortrait = (step: number) =>
    setPortraitIndex((current) => (current + step + PORTRAIT_COUNT) % PORTRAIT_COUNT);

  const changeStat = (key: StatKey, step: number) =>
    setStats((current) => ({ ...current, [key]: current[key] + step }));

  // #endregion

  // #region Form submission

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const trimmedName = name.trim();
    const clientErrors = validateCharacter({ name: trimmedName, stats });
    setErrors(clientErrors);
    if (Object.keys(clientErrors).length > 0) {
      return;
    }

    setSubmitting(true);
    try {
      await createPlayer({ name: trimmedName, portraitIndex, ...stats });
      navigate('/');
    } catch (error) {
      // Field errors (e.g. a taken name) go next to their field; anything else is shown at the top.
      setErrors(
        error instanceof ApiError && Object.keys(error.fieldErrors).length > 0
          ? firstErrors(error.fieldErrors)
          : { _form: errorMessage(error) },
      );
    } finally {
      setSubmitting(false);
    }
  };

  // #endregion

  // Server errors for a single stat (e.g. "strength") are shown under the stats block too.
  const statErrors = [errors.stats, ...STATS.map(({ key }) => errors[key])].filter(Boolean);

  return (
    <Container as="main" className="py-5" style={{ maxWidth: 520 }}>
      <p className="text-body-secondary mb-1">Step 2 of 2</p>
      <h1 className="h2 mb-4">Create your character</h1>

      <Form onSubmit={handleSubmit} noValidate>
        {errors._form && <Alert variant="danger">{errors._form}</Alert>}

        <FormField
          id="name"
          label="Character name"
          maxLength={NAME_MAX_LENGTH}
          value={name}
          onChange={(event: ChangeEvent<HTMLInputElement>) => setName(event.target.value)}
          error={errors.name}
          hint={<>Letters, spaces (up to {NAME_MAX_SPACES}), ' and -. No numbers.</>}
        />

        <section className="mb-4" aria-label="Portrait">
          <div className="form-label">Portrait</div>
          <div className="d-flex align-items-center justify-content-center gap-3">
            <Button variant="outline-secondary" aria-label="Previous portrait" onClick={() => cyclePortrait(-1)}>
              &lt;
            </Button>
            <Portrait index={portraitIndex} label={`Portrait ${portraitIndex + 1} of ${PORTRAIT_COUNT}`} />
            <Button variant="outline-secondary" aria-label="Next portrait" onClick={() => cyclePortrait(1)}>
              &gt;
            </Button>
          </div>
          <div className="text-center text-body-secondary small mt-1">
            {portraitIndex + 1} / {PORTRAIT_COUNT}
          </div>
          {errors.portraitIndex && <div className="text-danger small">{errors.portraitIndex}</div>}
        </section>

        <section className="mb-4" aria-label="Stats">
          <div className="d-flex justify-content-between align-items-baseline">
            <div className="form-label mb-0">Stats</div>
            <div aria-live="polite">
              Points left: <strong data-testid="points-left">{remaining}</strong>
            </div>
          </div>
          <Form.Text as="div" className="mb-2">
            Stats range from {MIN_STAT} to {MAX_STAT}. Lowering a stat gives you a point back. Only one
            stat may go down to {MIN_STAT}.
          </Form.Text>

          {STATS.map(({ key, label }) => (
            <div key={key} className="d-flex align-items-center py-1 border-bottom">
              <span className="flex-grow-1">{label} :</span>
              <Button
                variant="outline-secondary"
                size="sm"
                aria-label={`Decrease ${label}`}
                disabled={!canDecrease(stats, key)}
                onClick={() => changeStat(key, -1)}
              >
                &lt;
              </Button>
              <span className="text-center fw-semibold" style={{ width: '3ch' }} data-testid={`${key}-value`}>
                {stats[key]}
              </span>
              <Button
                variant="outline-secondary"
                size="sm"
                aria-label={`Increase ${label}`}
                disabled={!canIncrease(stats, key)}
                onClick={() => changeStat(key, 1)}
              >
                &gt;
              </Button>
            </div>
          ))}

          {statErrors.map((message) => (
            <div key={message} className="text-danger small mt-2">
              {message}
            </div>
          ))}
        </section>

        <Button type="submit" variant="primary" className="w-100" disabled={submitting}>
          {submitting ? 'Creating character...' : 'Create character'}
        </Button>
      </Form>

      <p className="mt-3 text-center">
        <Button variant="link" onClick={logout}>
          Log out
        </Button>
      </p>
    </Container>
  );
}
