import type { ComponentProps, ReactNode } from 'react';
import Form from 'react-bootstrap/Form';

type FormFieldProps = Omit<ComponentProps<typeof Form.Control>, 'id' | 'name'> & {
  id: string;
  label: string;
  error?: string;
  /** Help shown under the input, e.g. what a good password looks like. */
  hint?: ReactNode;
};

/**
 * A labelled input with its error message. Extra props go to the input.
 * The input's name is its id, so pages can use one change handler keyed by name.
 */
export default function FormField({ id, label, error, hint, ...inputProps }: FormFieldProps) {
  return (
    <Form.Group className="mb-3" controlId={id}>
      <Form.Label>{label}</Form.Label>
      <Form.Control
        name={id}
        isInvalid={!!error}
        aria-describedby={error ? `${id}-error` : undefined}
        {...inputProps}
      />
      {error && (
        <Form.Control.Feedback type="invalid" id={`${id}-error`}>
          {error}
        </Form.Control.Feedback>
      )}
      {hint && <Form.Text>{hint}</Form.Text>}
    </Form.Group>
  );
}
