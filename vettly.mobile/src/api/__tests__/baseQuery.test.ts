import type { BaseQueryApi } from '@reduxjs/toolkit/query';
import * as SecureStore from 'expo-secure-store';
import { router } from 'expo-router';

import { baseQuery } from '@/api/baseQuery';
import { API_BASE_URL } from '@/api/config';
import { refreshAccessToken, startSession } from '@/api/session';
import { tokenStorage } from '@/api/tokenStorage';
import type { ApiExtraOptions } from '@/api/types';
import { makeStore, type AppStore } from '@/store';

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

jest.mock('../config', () => ({
  API_URL: 'https://api.vettly.test',
  API_BASE_URL: 'https://api.vettly.test/api/v1/',
}));

const secureItems = (SecureStore as unknown as { __items: Map<string, string> }).__items;

const b64 = (value: object) =>
  btoa(JSON.stringify(value)).replace(/=+$/, '').replace(/\+/g, '-').replace(/\//g, '_');
const jwt = (claims: object) =>
  `${b64({ alg: 'HS256', typ: 'JWT' })}.${b64({ exp: 4102444800, ...claims })}.sig`;

const claims = { nameid: 'u-1', email: 'thandi@example.com', userType: 'Worker' };
const OLD = jwt({ ...claims, role: 'Worker', v: 'old' });
const NEW = jwt({ ...claims, role: ['Worker', 'Verified'], v: 'new' });

const json = (status: number, body: unknown) =>
  new Response(body === undefined ? '' : JSON.stringify(body), {
    status,
    headers: { 'Content-Type': 'application/json' },
  });

const ok = (data: unknown) => json(200, { data, validation: { code: 200, messages: [] } });
const tokenPair = (token: string, refreshToken: string) =>
  ok({ token, refreshToken, userId: 'u-1', userType: 'Worker', displayName: 'Thandi' });

type Handler = (
  url: string,
  init: { auth: string | null; body: unknown },
) => Response | Promise<Response>;

const fetchMock = jest.fn();
const urlOf = (req: RequestInfo | URL) => (typeof req === 'string' ? req : (req as Request).url);
const refreshCalls = () =>
  fetchMock.mock.calls.filter(([req]) => urlOf(req).endsWith('auth/refresh-token'));

function serve(handler: Handler) {
  fetchMock.mockImplementation(async (req: RequestInfo | URL, init?: RequestInit) => {
    const request = new Request(req, init);
    const text = await request.text();
    return handler(request.url.replace(API_BASE_URL, ''), {
      auth: request.headers.get('Authorization'),
      body: text ? JSON.parse(text) : undefined,
    });
  });
}

/** A backend where NEW is accepted and refresh issues NEW/refresh-2. */
const backend =
  (overrides: Partial<Record<'refresh', Handler>> = {}): Handler =>
  (path, init) => {
    if (path === 'auth/refresh-token') {
      return overrides.refresh?.(path, init) ?? tokenPair(NEW, 'refresh-2');
    }
    return init.auth === `Bearer ${NEW}`
      ? ok({ path })
      : json(401, { status: 401, title: 'Unauthorized' });
  };

let store: AppStore;

const call = (args: string, extraOptions: ApiExtraOptions = {}) =>
  baseQuery(
    args,
    {
      signal: new AbortController().signal,
      abort: jest.fn(),
      dispatch: store.dispatch,
      getState: store.getState,
      extra: undefined,
      endpoint: 'test',
      type: 'query',
    } as BaseQueryApi,
    extraOptions,
  );

beforeEach(async () => {
  globalThis.fetch = fetchMock as typeof fetch;
  fetchMock.mockReset();
  jest.mocked(router.replace).mockClear();
  secureItems.clear();
  store = makeStore();
  await tokenStorage.clear();
  await startSession(store.dispatch, { token: OLD, refreshToken: 'refresh-1' });
});

describe('baseQuery', () => {
  it('sends the bearer token and unwraps ApiResponse.data', async () => {
    serve((path, init) => (init.auth === `Bearer ${OLD}` ? ok({ id: 7 }) : json(401, {})));

    const result = await call('workers/profile');

    expect(result).toMatchObject({ data: { id: 7 } });
    expect(refreshCalls()).toHaveLength(0);
  });

  it('passes bare bodies through, as the capability controllers send them', async () => {
    serve(() => json(200, { workerProfileId: 3, profiles: {} }));

    expect(await call('workers/me/capability')).toMatchObject({
      data: { workerProfileId: 3, profiles: {} },
    });
  });

  it('shows ApiResponse validation messages', async () => {
    serve(() =>
      json(409, { data: null, validation: { code: 409, messages: ['Email already used.'] } }),
    );

    const result = await call('auth/register/worker');

    expect(result.error).toMatchObject({ status: 409, messages: ['Email already used.'] });
    expect(store.getState().toast.current?.messages).toEqual(['Email already used.']);
  });

  it('reads the bare string arrays the certification controller returns on 400', async () => {
    serve(() => json(400, ['File type is not allowed.']));

    const result = await call('workers/me/certifications/upload-url');

    expect(result.error?.messages).toEqual(['File type is not allowed.']);
  });

  it('does not toast when the endpoint is silent', async () => {
    serve(() => json(400, { validation: { code: 400, messages: ['Bad'] }, data: null }));

    const result = await call('workers/profile', { silent: true });

    expect(result.error).toMatchObject({ status: 400, validation: { code: 400 } });
    expect(store.getState().toast.current).toBeNull();
  });

  it('refreshes with both tokens on 401, retries, and persists the rotated pair', async () => {
    const bodies: unknown[] = [];
    serve(
      backend({
        refresh: (_, init) => {
          bodies.push(init.body);
          return tokenPair(NEW, 'refresh-2');
        },
      }),
    );

    const result = await call('workers/profile');

    expect(result).toMatchObject({ data: { path: 'workers/profile' } });
    expect(bodies).toEqual([{ accessToken: OLD, refreshToken: 'refresh-1' }]);
    expect(tokenStorage.getRefreshToken()).toBe('refresh-2');
    expect(secureItems.get('vettly.refreshToken')).toBe('refresh-2');
    expect(store.getState().auth.user?.roles).toEqual(['Worker', 'Verified']);
  });

  it('shares a single refresh between concurrent 401s', async () => {
    let releaseRefresh!: () => void;
    const refreshGate = new Promise<void>((resolve) => (releaseRefresh = resolve));
    serve(
      backend({
        refresh: async () => {
          await refreshGate;
          return tokenPair(NEW, 'refresh-2');
        },
      }),
    );

    const pending = Promise.all([call('a'), call('b'), call('c')]);
    // Let all three hit their 401 and queue on the refresh before it resolves.
    await new Promise((resolve) => setTimeout(resolve, 10));
    releaseRefresh();
    const results = await pending;

    expect(refreshCalls()).toHaveLength(1);
    expect(results.map((r) => r.data)).toEqual([{ path: 'a' }, { path: 'b' }, { path: 'c' }]);
  });

  it('starts a fresh refresh once the previous one has settled', async () => {
    serve(backend());
    await refreshAccessToken(store.dispatch);
    await refreshAccessToken(store.dispatch);

    expect(refreshCalls()).toHaveLength(2);
  });

  it('ends the session and routes to /login when the refresh token is rejected', async () => {
    serve(backend({ refresh: () => json(401, { validation: { code: 401, messages: [] } }) }));

    const results = await Promise.all([call('a'), call('b')]);

    expect(results[0].error).toMatchObject({ status: 401 });
    expect(results[0].error?.messages[0]).toMatch(/session has expired/);
    expect(refreshCalls()).toHaveLength(1);
    expect(router.replace).toHaveBeenCalledTimes(1);
    expect(router.replace).toHaveBeenCalledWith('/login');
    expect(tokenStorage.getAccessToken()).toBeNull();
    expect(secureItems.size).toBe(0);
    expect(store.getState().auth).toEqual({ status: 'anonymous', user: null });
  });

  it('keeps the session when the refresh fails on the network', async () => {
    serve(backend({ refresh: () => Promise.reject(new TypeError('Network request failed')) }));

    const result = await call('workers/profile');

    expect(result.error).toMatchObject({ status: 401 });
    expect(router.replace).not.toHaveBeenCalled();
    expect(tokenStorage.getRefreshToken()).toBe('refresh-1');
    expect(store.getState().auth.status).toBe('authenticated');
  });

  it('never refreshes or redirects for skipAuth requests', async () => {
    serve((path, init) => {
      expect(init.auth).toBeNull();
      return json(401, { data: null, validation: { code: 401, messages: ['Invalid login.'] } });
    });

    const result = await call('auth/login', { skipAuth: true });

    expect(result.error?.messages).toEqual(['Invalid login.']);
    expect(refreshCalls()).toHaveLength(0);
    expect(router.replace).not.toHaveBeenCalled();
    expect(tokenStorage.getRefreshToken()).toBe('refresh-1');
  });
});
