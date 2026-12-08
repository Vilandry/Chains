import { describe, expect, it } from 'vitest';
import { validateLogin, validateRegistration } from './validation';

const valid = {
  userName: 'alice_1',
  email: 'alice@example.com',
  confirmEmail: 'ALICE@example.com',
  password: 'correct-horse-battery',
  confirmPassword: 'correct-horse-battery',
  acceptTerms: true,
};

describe('validateRegistration', () => {
  it('accepts valid values, ignoring email case in the confirmation', () => {
    expect(validateRegistration(valid)).toEqual({});
  });

  it.each(['ab', 'has space', 'bad@name', 'x'.repeat(21)])('rejects username "%s"', (userName) => {
    expect(validateRegistration({ ...valid, userName })).toHaveProperty('userName');
  });

  it('rejects an invalid email', () => {
    expect(validateRegistration({ ...valid, email: 'nope', confirmEmail: 'nope' })).toHaveProperty('email');
  });

  it('rejects mismatched emails', () => {
    expect(validateRegistration({ ...valid, confirmEmail: 'other@example.com' })).toHaveProperty('confirmEmail');
  });

  it('rejects short and overlong passwords', () => {
    expect(validateRegistration({ ...valid, password: 'short', confirmPassword: 'short' })).toHaveProperty('password');
    const long = 'x'.repeat(129);
    expect(validateRegistration({ ...valid, password: long, confirmPassword: long })).toHaveProperty('password');
  });

  it('rejects mismatched passwords', () => {
    expect(validateRegistration({ ...valid, confirmPassword: 'different-password-1' })).toHaveProperty(
      'confirmPassword',
    );
  });

  it('requires accepting the terms', () => {
    expect(validateRegistration({ ...valid, acceptTerms: false })).toHaveProperty('acceptTerms');
  });
});

describe('validateLogin', () => {
  it('requires both fields', () => {
    expect(validateLogin({ identifier: ' ', password: '' })).toEqual({
      identifier: expect.any(String),
      password: expect.any(String),
    });
  });

  it('accepts filled fields', () => {
    expect(validateLogin({ identifier: 'alice', password: 'x' })).toEqual({});
  });
});
