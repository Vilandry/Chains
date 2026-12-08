import type { LoginRequest, RegisterRequest } from './types';

const USERNAME_PATTERN = /^[A-Za-z0-9_-]+$/;
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export const PASSWORD_MIN_LENGTH = 12;
export const PASSWORD_MAX_LENGTH = 128;

/** Error messages keyed by field name; empty when valid. `_form` is a message for the whole form. */
export type FormErrors<K extends string = string> = Partial<Record<K | '_form', string>>;

// #region Registration form

/**
 * Mirrors the server's registration rules (Controllers/AuthController.cs, Identity options in Program.cs)
 * for fast feedback. The server remains the source of truth.
 */
export function validateRegistration(values: RegisterRequest): FormErrors<keyof RegisterRequest> {
  const errors: FormErrors<keyof RegisterRequest> = {};

  if (values.userName.length < 3 || values.userName.length > 20) {
    errors.userName = 'Username must be 3-20 characters long.';
  } else if (!USERNAME_PATTERN.test(values.userName)) {
    errors.userName = "Username may only contain letters, digits, '_' and '-'.";
  }

  if (!EMAIL_PATTERN.test(values.email)) {
    errors.email = 'Enter a valid email address.';
  }

  if (values.confirmEmail.toLowerCase() !== values.email.toLowerCase()) {
    errors.confirmEmail = 'Email addresses do not match.';
  }

  if (values.password.length < PASSWORD_MIN_LENGTH) {
    errors.password = `Password must be at least ${PASSWORD_MIN_LENGTH} characters long.`;
  } else if (values.password.length > PASSWORD_MAX_LENGTH) {
    errors.password = `Password must be at most ${PASSWORD_MAX_LENGTH} characters long.`;
  }

  if (values.confirmPassword !== values.password) {
    errors.confirmPassword = 'Passwords do not match.';
  }

  if (!values.acceptTerms) {
    errors.acceptTerms = 'You must accept the terms and conditions.';
  }

  return errors;
}

// #endregion

// #region Login form

/** Only checks that both fields are filled in; whether the credentials are right is the server's call. */
export function validateLogin(values: Pick<LoginRequest, 'identifier' | 'password'>): FormErrors<'identifier' | 'password'> {
  const errors: FormErrors<'identifier' | 'password'> = {};
  if (!values.identifier.trim()) {
    errors.identifier = 'Enter your username or email.';
  }
  if (!values.password) {
    errors.password = 'Enter your password.';
  }
  return errors;
}

// #endregion

/** The server's field errors, first message of each, for showing next to their fields. */
export function firstErrors(fieldErrors: Record<string, string[]>): FormErrors {
  return Object.fromEntries(Object.entries(fieldErrors).map(([key, messages]) => [key, messages[0]]));
}
