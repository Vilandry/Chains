import { useState, type ChangeEvent, type FormEvent } from 'react';
import Alert from 'react-bootstrap/Alert';
import Button from 'react-bootstrap/Button';
import Container from 'react-bootstrap/Container';
import Form from 'react-bootstrap/Form';
import { Link, useNavigate } from 'react-router-dom';
import { errorMessage } from '../api';
import { useAuth } from '../AuthContext';
import FormField from '../components/FormField';
import type { LoginRequest } from '../types';
import { validateLogin, type FormErrors } from '../validation';

/** Log in with a username or an email address. */
export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [values, setValues] = useState<LoginRequest>({ identifier: '', password: '', rememberMe: false });
  const [errors, setErrors] = useState<FormErrors<'identifier' | 'password'>>({});
  const [submitting, setSubmitting] = useState(false);

  // #region Form state and submission

  const handleChange = (event: ChangeEvent<HTMLInputElement>) => {
    const { name, type, checked, value } = event.target;
    setValues((current) => ({ ...current, [name]: type === 'checkbox' ? checked : value }));
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    const clientErrors = validateLogin(values);
    setErrors(clientErrors);
    if (Object.keys(clientErrors).length > 0) {
      return;
    }

    setSubmitting(true);
    try {
      await login(values);
      navigate('/');
    } catch (error) {
      // The server answers "Invalid credentials" for both unknown accounts and wrong passwords on purpose,
      // so the message never reveals which accounts exist.
      setErrors({ _form: errorMessage(error) });
    } finally {
      setSubmitting(false);
    }
  };

  // #endregion

  return (
    <Container as="main" className="py-5" style={{ maxWidth: 520 }}>
      <h1 className="h2 mb-4">Log in</h1>

      <Form onSubmit={handleSubmit} noValidate>
        {errors._form && <Alert variant="danger">{errors._form}</Alert>}

        <FormField
          id="identifier"
          label="Username or email"
          autoComplete="username"
          value={values.identifier}
          onChange={handleChange}
          error={errors.identifier}
        />
        <FormField
          id="password"
          label="Password"
          type="password"
          autoComplete="current-password"
          value={values.password}
          onChange={handleChange}
          error={errors.password}
        />

        <Form.Check
          id="rememberMe"
          name="rememberMe"
          className="mb-3"
          label="Remember me"
          checked={values.rememberMe}
          onChange={handleChange}
        />

        <Button type="submit" variant="primary" className="w-100" disabled={submitting}>
          {submitting ? 'Logging in...' : 'Log in'}
        </Button>
      </Form>

      <p className="mt-3 text-center">
        New here? <Link to="/register">Create an account</Link>
      </p>
    </Container>
  );
}
