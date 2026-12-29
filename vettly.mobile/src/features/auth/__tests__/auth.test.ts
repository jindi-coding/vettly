import { authErrorMessage, GOOGLE_SIGN_IN_ERROR, googleAuthErrorMessage } from '../authErrors';
import { decodeUser, isWorker } from '../decodeUser';
import { buildHref, loginHref, safeReturnTo } from '../returnTo';
import { loginSchema, registerSchema } from '../schemas';

jest.mock('expo-router', () => ({}));

const b64 = (value: object) =>
  btoa(JSON.stringify(value)).replace(/=+$/, '').replace(/\+/g, '-').replace(/\//g, '_');
const jwt = (claims: object) => `${b64({ alg: 'HS256' })}.${b64(claims)}.sig`;

describe('decodeUser', () => {
  it('reads the claims TokenService writes', () => {
    const user = decodeUser(
      jwt({
        nameid: 'u-1',
        email: 'ava@example.com',
        unique_name: 'ava@example.com',
        userType: 'Worker',
        accountStatus: 'Active',
        role: 'Worker',
        exp: 1700000000,
      }),
    );

    expect(user).toEqual({
      id: 'u-1',
      email: 'ava@example.com',
      userName: 'ava@example.com',
      userType: 'Worker',
      accountStatus: 'Active',
      roles: ['Worker'],
      expiresAt: 1700000000000,
    });
    expect(isWorker(user!)).toBe(true);
  });

  it('accepts the numeric worker value, as the web mapper does', () => {
    expect(isWorker({ userType: '0' })).toBe(true);
  });

  it('rejects employers and unreadable tokens', () => {
    expect(isWorker(decodeUser(jwt({ userType: 'Employer' }))!)).toBe(false);
    expect(isWorker({ userType: '1' })).toBe(false);
    expect(decodeUser('not-a-token')).toBeNull();
  });
});

describe('authErrorMessage', () => {
  it('maps the statuses AuthController returns', () => {
    expect(authErrorMessage({ status: 401, messages: [] })).toBe('Incorrect email or password.');
    expect(
      authErrorMessage({
        status: 409,
        messages: ['A user with this email already exists.'],
        validation: { code: 409, messages: ['A user with this email already exists.'] },
      }),
    ).toBe('A user with this email already exists.');
    expect(authErrorMessage({ status: 'FETCH_ERROR', messages: [] })).toMatch(/connection/);
    expect(authErrorMessage(new Error('boom'))).toMatch(/Unable to complete/);
  });
});

describe('googleAuthErrorMessage', () => {
  it('reports an unverifiable Google token or an SDK failure as a Google problem', () => {
    expect(googleAuthErrorMessage({ status: 401, messages: [] })).toBe(GOOGLE_SIGN_IN_ERROR);
    expect(googleAuthErrorMessage(new Error('DEVELOPER_ERROR'))).toBe(GOOGLE_SIGN_IN_ERROR);
  });

  it('falls back to the general mapping for other API failures', () => {
    expect(googleAuthErrorMessage({ status: 'FETCH_ERROR', messages: [] })).toMatch(/connection/);
    expect(googleAuthErrorMessage({ status: 503, messages: [] })).toMatch(/temporarily/);
  });
});

describe('safeReturnTo', () => {
  it.each(['/onboarding', '/documents', '/payments/callback?reference=abc'])(
    'accepts in-app path %s',
    (path) => {
      expect(safeReturnTo(path)).toBe(path);
    },
  );

  it.each([
    undefined,
    '',
    'onboarding',
    'https://evil.example',
    '//evil.example',
    '/\\evil.example',
    '/login',
    '/login?returnTo=/x',
    '/register',
    '/welcome',
  ])('rejects %s', (path) => {
    expect(safeReturnTo(path)).toBeNull();
  });

  it('uses the first value of a repeated param', () => {
    expect(safeReturnTo(['/a', '/b'])).toBe('/a');
  });
});

describe('loginHref', () => {
  it('carries returnTo only when given', () => {
    expect(loginHref()).toBe('/login');
    expect(loginHref('/documents')).toEqual({
      pathname: '/login',
      params: { returnTo: '/documents' },
    });
  });
});

describe('buildHref', () => {
  it('keeps query params but not the ones already in the path', () => {
    expect(
      buildHref('/items/42', ['(worker)', 'items', '[id]'], {
        id: '42',
        reference: 'abc',
        tag: ['a b', 'c'],
      }),
    ).toBe('/items/42?reference=abc&tag=a%20b&tag=c');
  });

  it('returns the bare path without params', () => {
    expect(buildHref('/onboarding', ['(worker)', 'onboarding'], {})).toBe('/onboarding');
  });
});

describe('schemas', () => {
  const registration = {
    firstName: 'Ava',
    lastName: 'Stone',
    email: 'ava@example.com',
    phoneNumber: '',
    password: 'Worker123',
    confirmPassword: 'Worker123',
  };

  it('requires both sign-in fields', () => {
    expect(loginSchema.isValidSync({ email: 'ava@example.com', password: '' })).toBe(false);
    expect(loginSchema.isValidSync({ email: 'ava@example.com', password: 'x' })).toBe(true);
  });

  it('accepts a password ASP.NET Identity accepts', () => {
    expect(registerSchema.isValidSync(registration)).toBe(true);
  });

  it.each([
    ['too short', 'Wo1'],
    ['no uppercase', 'worker123'],
    ['no lowercase', 'WORKER123'],
    ['no digit', 'Workerabc'],
  ])('rejects a password with %s', (_, password) => {
    expect(
      registerSchema.isValidSync({ ...registration, password, confirmPassword: password }),
    ).toBe(false);
  });

  it('rejects a mismatched confirmation', () => {
    expect(registerSchema.isValidSync({ ...registration, confirmPassword: 'Worker124' })).toBe(
      false,
    );
  });

  it.each(['firstName', 'lastName'])('rejects a blank or whitespace-only %s', (field) => {
    expect(registerSchema.isValidSync({ ...registration, [field]: '' })).toBe(false);
    expect(registerSchema.isValidSync({ ...registration, [field]: '   ' })).toBe(false);
  });

  it('rejects an invalid email', () => {
    expect(registerSchema.isValidSync({ ...registration, email: 'ava@' })).toBe(false);
  });

  it('trims names and email, and leaves the phone number optional', () => {
    const { phoneNumber: _phoneNumber, ...withoutPhone } = registration;
    expect(registerSchema.isValidSync(withoutPhone)).toBe(true);
    expect(
      registerSchema.cast({
        ...registration,
        firstName: ' Ava ',
        lastName: ' Stone ',
        email: ' ava@example.com ',
      }),
    ).toMatchObject({ firstName: 'Ava', lastName: 'Stone', email: 'ava@example.com' });
  });
});
