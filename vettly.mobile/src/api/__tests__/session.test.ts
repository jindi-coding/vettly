import * as SecureStore from 'expo-secure-store';
import { router } from 'expo-router';

import { API_BASE_URL } from '@/api/config';
import {
  isAccessTokenExpired,
  refreshAccessToken,
  restoreSession,
  SessionExpiredError,
  signOut,
} from '@/api/session';
import { tokenStorage } from '@/api/tokenStorage';
import { signOutOfGoogle } from '@/features/auth/google';
import { makeStore, type AppStore, type RootState } from '@/store';

jest.mock('expo-secure-store', () => {
  const items = new Map<string, string>();
  return {
    __items: items,
    getItemAsync: jest.fn(async (key: string) => items.get(key) ?? null),
    setItemAsync: jest.fn(async (key: string, value: string) => void items.set(key, value)),
    deleteItemAsync: jest.fn(async (key: string) => void items.delete(key)),
  };
});

jest.mock('expo-router', () => ({ router: { replace: jest.fn() } }));

jest.mock('@/features/auth/google', () => ({ signOutOfGoogle: jest.fn(async () => undefined) }));

jest.mock('../config', () => ({
  API_URL: 'https://api.vettly.test',
  API_BASE_URL: 'https://api.vettly.test/api/v1/',
}));

const secureItems = (SecureStore as unknown as { __items: Map<string, string> }).__items;

const b64 = (value: object) =>
  btoa(JSON.stringify(value)).replace(/=+$/, '').replace(/\+/g, '-').replace(/\//g, '_');
const jwt = (claims: object) => `${b64({ alg: 'HS256', typ: 'JWT' })}.${b64(claims)}.sig`;

const nowSeconds = () => Math.floor(Date.now() / 1000);
const claims = { nameid: 'u-1', email: 'thandi@example.com', userType: 'Worker' };
const tokenExpiringIn = (seconds: number, extra: object = {}) =>
  jwt({ ...claims, exp: nowSeconds() + seconds, ...extra });

const json = (status: number, body: unknown) =>
  new Response(body === undefined ? '' : JSON.stringify(body), {
    status,
    headers: { 'Content-Type': 'application/json' },
  });
const ok = (data: unknown) => json(200, { data, validation: { code: 200, messages: [] } });
const tokenPair = (token: string, refreshToken: string) =>
  ok({ token, refreshToken, userId: 'u-1', userType: 'Worker', displayName: 'Thandi' });

const fetchMock = jest.fn();
const urlOf = (req: RequestInfo | URL) => (typeof req === 'string' ? req : (req as Request).url);
const callsTo = (path: string) =>
  fetchMock.mock.calls.filter(([req]) => urlOf(req) === `${API_BASE_URL}${path}`);
const bodyOf = (call: unknown[]) => JSON.parse((call[1] as RequestInit).body as string);

/** Answers `auth/refresh-token` with `refresh` and accepts revokes; anything else fails the test. */
function serveRefresh(refresh: () => Response | Promise<Response>) {
  fetchMock.mockImplementation(async (req: RequestInfo | URL) => {
    const url = urlOf(req);
    if (url === `${API_BASE_URL}auth/refresh-token`) return refresh();
    if (url === `${API_BASE_URL}auth/revoke-refresh-token`) return ok(true);
    throw new Error(`Unexpected request to ${url}`);
  });
}

/** Simulates a cold start: tokens are on disk, nothing is in memory or in Redux yet. */
async function persist(token: string, refreshToken = 'refresh-1') {
  await tokenStorage.clear();
  secureItems.set('vettly.accessToken', token);
  secureItems.set('vettly.refreshToken', refreshToken);
}

/** Every auth state the store passes through, so "never published the stale user" is checkable. */
function recordAuth(target: AppStore) {
  const initial = target.getState().auth;
  const states: RootState['auth'][] = [];
  target.subscribe(() => {
    if (target.getState().auth === initial) return;
    const auth = target.getState().auth;
    if (states.at(-1) !== auth) states.push(auth);
  });
  return states;
}

let store: AppStore;

beforeEach(async () => {
  globalThis.fetch = fetchMock as typeof fetch;
  fetchMock.mockReset();
  jest.mocked(router.replace).mockClear();
  jest.mocked(signOutOfGoogle).mockClear();
  await tokenStorage.clear();
  secureItems.clear();
  store = makeStore();
});

describe('isAccessTokenExpired', () => {
  const now = 1_700_000_000_000;

  it('treats a token as expired from 30 seconds before its exp', () => {
    expect(isAccessTokenExpired({ expiresAt: now + 31_000 }, now)).toBe(false);
    expect(isAccessTokenExpired({ expiresAt: now + 30_000 }, now)).toBe(true);
    expect(isAccessTokenExpired({ expiresAt: now - 1 }, now)).toBe(true);
  });

  it('never expires a token without an exp claim', () => {
    expect(isAccessTokenExpired({ expiresAt: null }, now)).toBe(false);
  });
});

describe('restoreSession', () => {
  it('publishes the stored user without a request while the access token is valid', async () => {
    await persist(tokenExpiringIn(3600));

    await restoreSession(store.dispatch);

    expect(fetchMock).not.toHaveBeenCalled();
    expect(store.getState().auth).toMatchObject({
      status: 'authenticated',
      user: { id: 'u-1', email: 'thandi@example.com', userType: 'Worker' },
    });
    expect(tokenStorage.getRefreshToken()).toBe('refresh-1');
  });

  it('signs out when nothing is stored', async () => {
    await restoreSession(store.dispatch);

    expect(fetchMock).not.toHaveBeenCalled();
    expect(store.getState().auth).toEqual({ status: 'anonymous', user: null });
  });

  it('signs out when only one of the tokens is stored', async () => {
    secureItems.set('vettly.accessToken', tokenExpiringIn(3600));

    await restoreSession(store.dispatch);

    expect(store.getState().auth.status).toBe('anonymous');
  });

  it('clears an unreadable stored token and signs out', async () => {
    await persist('not-a-jwt');

    await restoreSession(store.dispatch);

    expect(fetchMock).not.toHaveBeenCalled();
    expect(secureItems.size).toBe(0);
    expect(tokenStorage.getAccessToken()).toBeNull();
    expect(store.getState().auth.status).toBe('anonymous');
  });

  it('does not refresh a token without an exp claim', async () => {
    await persist(jwt(claims));

    await restoreSession(store.dispatch);

    expect(fetchMock).not.toHaveBeenCalled();
    expect(store.getState().auth.status).toBe('authenticated');
  });

  describe('with an expired access token', () => {
    const expired = tokenExpiringIn(-60, { v: 'old' });
    const fresh = tokenExpiringIn(3600, { v: 'new', role: ['Worker', 'Verified'] });

    beforeEach(() => persist(expired));

    it('refreshes with both tokens, persists the new pair and publishes only the new user', async () => {
      serveRefresh(() => tokenPair(fresh, 'refresh-2'));
      const states = recordAuth(store);

      await restoreSession(store.dispatch);

      const refreshes = callsTo('auth/refresh-token');
      expect(refreshes).toHaveLength(1);
      expect(bodyOf(refreshes[0])).toEqual({ accessToken: expired, refreshToken: 'refresh-1' });
      expect(tokenStorage.getAccessToken()).toBe(fresh);
      expect(secureItems.get('vettly.accessToken')).toBe(fresh);
      expect(secureItems.get('vettly.refreshToken')).toBe('refresh-2');
      // The stale user is never published, so no screen fires a request with the expired token.
      expect(states).toHaveLength(1);
      expect(states[0]).toMatchObject({
        status: 'authenticated',
        user: { roles: ['Worker', 'Verified'] },
      });
    });

    it('also refreshes a token inside the 30-second expiry margin', async () => {
      await persist(tokenExpiringIn(10));
      serveRefresh(() => tokenPair(fresh, 'refresh-2'));

      await restoreSession(store.dispatch);

      expect(callsTo('auth/refresh-token')).toHaveLength(1);
      expect(tokenStorage.getAccessToken()).toBe(fresh);
    });

    it.each([
      ['401', () => json(401, { data: null, validation: { code: 401, messages: [] } })],
      ['400', () => json(400, { data: null, validation: { code: 400, messages: [] } })],
      ['an unusable token pair', () => ok({ token: 'not-a-jwt', refreshToken: 'refresh-2' })],
      ['an empty body', () => json(200, undefined)],
    ])('ends the session without redirecting when refresh returns %s', async (_, response) => {
      serveRefresh(response);

      await restoreSession(store.dispatch);

      expect(store.getState().auth).toEqual({ status: 'anonymous', user: null });
      expect(secureItems.size).toBe(0);
      expect(tokenStorage.getRefreshToken()).toBeNull();
      // The index route and RequireAuth send a signed-out user on; a replace here would race them.
      expect(router.replace).not.toHaveBeenCalled();
    });

    it.each([
      ['the network fails', () => Promise.reject(new TypeError('Network request failed'))],
      ['the API returns 503', () => json(503, undefined)],
    ])('keeps the stored session when %s', async (_, response) => {
      serveRefresh(response);

      await restoreSession(store.dispatch);

      expect(store.getState().auth).toMatchObject({
        status: 'authenticated',
        user: { id: 'u-1' },
      });
      expect(tokenStorage.getAccessToken()).toBe(expired);
      expect(secureItems.get('vettly.refreshToken')).toBe('refresh-1');
      expect(router.replace).not.toHaveBeenCalled();
    });

    it('shares one refresh with a request that hits a 401 at the same time', async () => {
      let release!: () => void;
      const gate = new Promise<void>((resolve) => (release = resolve));
      serveRefresh(async () => {
        await gate;
        return tokenPair(fresh, 'refresh-2');
      });

      const restoring = restoreSession(store.dispatch);
      // Let restore load the tokens and start its refresh before the second caller joins.
      await new Promise((resolve) => setTimeout(resolve, 0));
      const retrying = refreshAccessToken(store.dispatch);
      release();

      await expect(retrying).resolves.toBe(fresh);
      await restoring;
      // Refresh tokens are single use: a second request would have been rejected.
      expect(callsTo('auth/refresh-token')).toHaveLength(1);
    });
  });
});

describe('refreshAccessToken', () => {
  it('rejects with SessionExpiredError when no refresh token is stored', async () => {
    await expect(refreshAccessToken(store.dispatch)).rejects.toBeInstanceOf(SessionExpiredError);
    expect(fetchMock).not.toHaveBeenCalled();
  });

  it('keeps the session on a 5xx, rejecting with a plain error', async () => {
    await tokenStorage.save({ token: tokenExpiringIn(-60), refreshToken: 'refresh-1' });
    serveRefresh(() => json(500, undefined));

    const failure = await refreshAccessToken(store.dispatch).catch((error: unknown) => error);

    expect(failure).toBeInstanceOf(Error);
    expect(failure).not.toBeInstanceOf(SessionExpiredError);
    expect(tokenStorage.getRefreshToken()).toBe('refresh-1');
  });
});

describe('signOut', () => {
  it('revokes the refresh token, forgets the Google account and routes to /login', async () => {
    const token = tokenExpiringIn(3600);
    await persist(token);
    await restoreSession(store.dispatch);
    serveRefresh(() => json(500, undefined));

    await signOut(store.dispatch);

    const revokes = callsTo('auth/revoke-refresh-token');
    expect(revokes).toHaveLength(1);
    expect(bodyOf(revokes[0])).toEqual({ refreshToken: 'refresh-1' });
    expect(new Headers((revokes[0][1] as RequestInit).headers).get('Authorization')).toBe(
      `Bearer ${token}`,
    );
    expect(signOutOfGoogle).toHaveBeenCalledTimes(1);
    expect(secureItems.size).toBe(0);
    expect(store.getState().auth.status).toBe('anonymous');
    expect(router.replace).toHaveBeenCalledWith('/login');
  });

  it('still signs out when the revoke request fails', async () => {
    await persist(tokenExpiringIn(3600));
    await restoreSession(store.dispatch);
    fetchMock.mockRejectedValue(new TypeError('Network request failed'));

    await signOut(store.dispatch);

    expect(store.getState().auth.status).toBe('anonymous');
    expect(secureItems.size).toBe(0);
  });
});
