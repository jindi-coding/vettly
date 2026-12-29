import {
  fetchBaseQuery,
  type BaseQueryFn,
  type FetchArgs,
  type FetchBaseQueryError,
  type FetchBaseQueryMeta,
} from '@reduxjs/toolkit/query';

import { toastShown } from '@/features/feedback/toastSlice';

import { API_BASE_URL } from './config';
import { toApiError } from './errors';
import { endSession, refreshAccessToken, SessionExpiredError } from './session';
import { tokenStorage } from './tokenStorage';
import type { ApiError, ApiExtraOptions, ApiResponse } from './types';

const rawBaseQuery = fetchBaseQuery({
  baseUrl: API_BASE_URL,
  prepareHeaders: (headers) => {
    headers.set('Accept', 'application/json');
    return headers;
  },
});

const withBearer = (args: string | FetchArgs, token: string | null): string | FetchArgs => {
  if (!token) return args;
  const request = typeof args === 'string' ? { url: args } : args;
  const headers = new Headers(request.headers as HeadersInit | undefined);
  headers.set('Authorization', `Bearer ${token}`);
  return { ...request, headers };
};

/**
 * ResponseDto-returning controllers wrap the payload in { data, validation }; endpoints only see
 * `data`. The capability and certification controllers return their DTO bare, which passes through.
 */
const unwrap = (body: unknown) =>
  body && typeof body === 'object' && 'validation' in body
    ? ((body as ApiResponse<unknown>).data ?? null)
    : (body ?? null);

const SESSION_EXPIRED: ApiError = {
  status: 401,
  messages: ['Your session has expired. Please sign in again.'],
};

/**
 * fetchBaseQuery plus Vettly's conventions: bearer auth, ApiResponse unwrapping,
 * one shared token refresh on 401, and the global error toast.
 */
export const baseQuery: BaseQueryFn<
  string | FetchArgs,
  unknown,
  ApiError,
  ApiExtraOptions,
  FetchBaseQueryMeta
> = async (args, api, extraOptions = {}) => {
  const { skipAuth = false, redirectOnUnauthorized = true, silent = false } = extraOptions;

  const send = (token: string | null) => rawBaseQuery(withBearer(args, token), api, {});

  const fail = (error: ApiError, meta?: FetchBaseQueryMeta) => {
    if (!silent) {
      api.dispatch(toastShown({ messages: error.messages, status: error.status }));
    }
    return { error, meta };
  };

  const sentToken = skipAuth ? null : tokenStorage.getAccessToken();

  const sessionExpired = async (error: ApiError, meta?: FetchBaseQueryMeta) => {
    await endSession(api.dispatch, { redirect: redirectOnUnauthorized });
    return fail(sentToken && redirectOnUnauthorized ? SESSION_EXPIRED : error, meta);
  };
  let result = await send(sentToken);

  if (!skipAuth && isUnauthorized(result.error) && tokenStorage.getRefreshToken()) {
    const currentToken = tokenStorage.getAccessToken();
    let retryToken: string;

    if (currentToken && currentToken !== sentToken) {
      // Another request refreshed while this one was in flight; just retry with the new token.
      retryToken = currentToken;
    } else {
      try {
        retryToken = await refreshAccessToken(api.dispatch);
      } catch (refreshError) {
        // The refresh token is dead either way, so clear it even when not redirecting.
        if (refreshError instanceof SessionExpiredError) {
          return sessionExpired(toApiError(result.error!), result.meta);
        }
        // Network/5xx during refresh: keep the session and report the original failure.
        return fail(toApiError(result.error!), result.meta);
      }
    }

    result = await send(retryToken);
  }

  if (result.error) {
    const error = toApiError(result.error);
    if (!skipAuth && redirectOnUnauthorized && isUnauthorized(result.error)) {
      return sessionExpired(error, result.meta);
    }
    return fail(error, result.meta);
  }

  return { data: unwrap(result.data), meta: result.meta };
};

const isUnauthorized = (error: FetchBaseQueryError | undefined) => error?.status === 401;
