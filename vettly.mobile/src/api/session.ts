import type { Dispatch } from '@reduxjs/toolkit';
import { router } from 'expo-router';

import { signedIn, signedOut } from '@/features/auth/authSlice';
import { decodeUser, type AuthUser } from '@/features/auth/decodeUser';
import { signOutOfGoogle } from '@/features/auth/google';

import { API_BASE_URL } from './config';
import { tokenStorage } from './tokenStorage';
import type { ApiResponse, AuthResponse, RefreshTokenRequest } from './types';

/** The server rejected the refresh token: the user has to sign in again. */
export class SessionExpiredError extends Error {
  name = 'SessionExpiredError';
}

type TokenPair = Pick<AuthResponse, 'token' | 'refreshToken'>;

/** Saves a token pair from login (or refresh) and publishes the decoded user. */
export async function startSession(dispatch: Dispatch, tokens: TokenPair) {
  const user = decodeUser(tokens.token);
  if (!user) throw new Error('The access token could not be decoded.');
  await tokenStorage.save(tokens);
  dispatch(signedIn(user));
}

// Treat a token this close to its expiry as expired, so the first request after launch
// doesn't race it (and covers a little clock drift between the phone and the API).
const EXPIRY_SKEW_MS = 30_000;

/** True when the access token has expired, or is about to. A token without `exp` never expires. */
export const isAccessTokenExpired = (user: Pick<AuthUser, 'expiresAt'>, now = Date.now()) =>
  user.expiresAt !== null && user.expiresAt - EXPIRY_SKEW_MS <= now;

/**
 * Loads persisted tokens at startup. An expired access token is refreshed before the user is
 * published, so the first screen's requests go out with a live token. A rejected refresh token
 * ends the session; when the API can't be reached the stored session is kept, so the app still
 * opens offline, and the first request that gets a 401 tries the refresh again.
 */
export async function restoreSession(dispatch: Dispatch) {
  const tokens = await tokenStorage.load();
  const user = tokens && decodeUser(tokens.token);
  if (!user) {
    if (tokens) await tokenStorage.clear();
    dispatch(signedOut());
    return;
  }

  if (isAccessTokenExpired(user)) {
    try {
      // Publishes the refreshed user itself (startSession).
      await refreshAccessToken(dispatch);
      return;
    } catch (error) {
      if (error instanceof SessionExpiredError) {
        // No redirect: the index route and RequireAuth route a signed-out user themselves.
        await endSession(dispatch, { redirect: false });
        return;
      }
    }
  }

  dispatch(signedIn(user));
}

let endingSession: Promise<void> | null = null;

/** Clears tokens and the signed-in user, then routes to /login. Concurrent calls share one run. */
export function endSession(dispatch: Dispatch, { redirect = true } = {}) {
  endingSession ??= (async () => {
    await tokenStorage.clear();
    dispatch(signedOut());
    if (redirect) router.replace('/login');
  })().finally(() => {
    endingSession = null;
  });
  return endingSession;
}

const postJson = (path: string, body: unknown, accessToken?: string | null) =>
  fetch(`${API_BASE_URL}${path}`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      ...(accessToken ? { Authorization: `Bearer ${accessToken}` } : {}),
    },
    body: JSON.stringify(body),
  });

/**
 * User-initiated sign out: revokes the refresh token server-side (best effort; the endpoint
 * needs a live access token, so an expired one just leaves the token to expire) and forgets the
 * Google account so the next Google sign-in shows the picker, then ends the session and routes
 * to /login.
 */
export async function signOut(dispatch: Dispatch) {
  const refreshToken = tokenStorage.getRefreshToken();
  await Promise.all([
    refreshToken
      ? postJson(
          'auth/revoke-refresh-token',
          { refreshToken },
          tokenStorage.getAccessToken(),
        ).catch(() => undefined)
      : undefined,
    signOutOfGoogle(),
  ]);
  await endSession(dispatch);
}

async function requestNewTokens(dispatch: Dispatch): Promise<string> {
  const accessToken = tokenStorage.getAccessToken();
  const refreshToken = tokenStorage.getRefreshToken();
  if (!accessToken || !refreshToken) {
    throw new SessionExpiredError('No refresh token is available.');
  }

  // A network failure rejects here and propagates as-is: the session is kept so a
  // flaky connection doesn't sign the user out.
  const body: RefreshTokenRequest = { accessToken, refreshToken };
  const response = await postJson('auth/refresh-token', body);

  if (response.status >= 500) {
    throw new Error(`Token refresh failed with HTTP ${response.status}.`);
  }
  if (!response.ok) {
    throw new SessionExpiredError(`The refresh token was rejected (HTTP ${response.status}).`);
  }

  const json = (await response.json().catch(() => null)) as ApiResponse<AuthResponse> | null;
  const tokens = json?.data;
  if (!tokens?.token || !tokens.refreshToken || !decodeUser(tokens.token)) {
    throw new SessionExpiredError('The refresh response did not contain a usable token pair.');
  }

  await startSession(dispatch, tokens);
  return tokens.token;
}

let refreshPromise: Promise<string> | null = null;

/**
 * Exchanges the refresh token for a new pair. Refresh tokens are single use, so concurrent
 * 401s must share one request: a second refresh with the same (now revoked) token would
 * fail and sign the user out.
 */
export function refreshAccessToken(dispatch: Dispatch): Promise<string> {
  refreshPromise ??= requestNewTokens(dispatch).finally(() => {
    refreshPromise = null;
  });
  return refreshPromise;
}
