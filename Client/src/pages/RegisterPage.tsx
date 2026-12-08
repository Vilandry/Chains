import { useState, type ChangeEvent, type FormEvent } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Container from 'react-bootstrap/Container';
import Form from 'react-bootstrap/Form';
import { Link, useNavigate } from 'react-router-dom';
import { ApiError, errorMessage } from '../api';
import { useAuth } from '../AuthContext';
import FormField from '../components/FormField';
import type { RegisterRequest } from '../types';
import { firstErrors, validateRegistration, PASSWORD_MIN_LENGTH, type FormErrors } from '../validation';

const initialValues: RegisterRequest = {
  userName: '',
  email: '',
  confirmEmail: '',
  password: '',
  confirmPassword: '',
  acceptTerms: false,
};

/** Step 1 of registration: the account. After it succeeds the user goes on to create a character. */
export default function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [values, setValues] = useState(initialValues);
  const [errors, setErrors] = useState<FormErrors>({});
  const [submitting, setSubmitting] = useState(false);

  // #region Form state and submission

  // One handler for every field: inputs are named after the keys in `values`.
  const handleChange = (event: ChangeEvent<HTMLInputElement>) => {
    const { name, type, checked, value } = event.target;
    setValues((current) => ({ ...current, [name]: type === 'checkbox' ? checked : value }));
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    // Check locally first for instant feedback; the server repeats every check.
    const clientErrors = validateRegistration(values);
    setErrors(clientErrors);
    if (Object.keys(clientErrors).length > 0) {
      return;
    }

    setSubmitting(true);
    try {
      await register(values);
      navigate('/create-character');
    } catch (error) {
      // Show the server's field errors next to their fields, or one general error at the top.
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

  return (
    <Container as="main" className="py-5" style={{ maxWidth: 520 }}>
      <h1 className="h2 mb-4">Create your account</h1>

      <Form onSubmit={handleSubmit} noValidate>
        {errors._form && <Alert variant="danger">{errors._form}</Alert>}

        <FormField
          id="userName"
          label="Username"
          autoComplete="username"
          maxLength={20}
          value={values.userName}
          onChange={handleChange}
          error={errors.userName}
        />
        <FormField
          id="email"
          label="Email"
          type="email"
          autoComplete="email"
          value={values.email}
          onChange={handleChange}
          error={errors.email}
        />
        <FormField
          id="confirmEmail"
          label="Confirm email"
          type="email"
          autoComplete="off"
          value={values.confirmEmail}
          onChange={handleChange}
          error={errors.confirmEmail}
        />
        <FormField
          id="password"
          label="Password"
          type="password"
          autoComplete="new-password"
          value={values.password}
          onChange={handleChange}
          error={errors.password}
          hint={`Use at least ${PASSWORD_MIN_LENGTH} characters. A long passphrase works well.`}
        />
        <FormField
          id="confirmPassword"
          label="Confirm password"
          type="password"
          autoComplete="new-password"
          value={values.confirmPassword}
          onChange={handleChange}
          error={errors.confirmPassword}
        />

        <Form.Check
          id="acceptTerms"
          name="acceptTerms"
          className="mb-3"
          label="I accept the terms and conditions"
          checked={values.acceptTerms}
          onChange={handleChange}
          isInvalid={!!errors.acceptTerms}
          feedback={errors.acceptTerms}
          feedbackType="invalid"
        />

        <Button type="submit" variant="primary" className="w-100" disabled={submitting}>
          {submitting ? 'Creating account...' : 'Register'}
        </Button>
      </Form>

      <p className="mt-3 text-center">
        Already have an account? <Link to="/login">Log in</Link>
      </p>
    </Container>
  );
}
