// Ported unchanged from Vettly-fe/src/features/workers/utils/apiErrors.ts. The base query's
// ApiError keeps the response body in `data` and the HTTP status in `status`, so these read
// it the same way they read a raw FetchBaseQueryError.

import type { FetchBaseQueryError } from '@reduxjs/toolkit/query';

type ValidationPayload = {
  validation?: {
    message?: string;
    messages?: string[];
    errors?: string[];
  };
  message?: string;
  errors?: string[] | Record<string, string[]>;
};

export function getApiErrorMessages(error: unknown) {
  if (!error || typeof error !== 'object') {
    return ['Something went wrong. Please try again.'];
  }

  const fetchError = error as FetchBaseQueryError;

  if (!('data' in fetchError) || !fetchError.data || typeof fetchError.data !== 'object') {
    return ['Something went wrong. Please try again.'];
  }

  const data = fetchError.data as ValidationPayload;
  const messages = [
    data.validation?.message,
    ...(data.validation?.messages ?? []),
    ...(data.validation?.errors ?? []),
    data.message,
    ...(Array.isArray(data.errors) ? data.errors : []),
  ].filter((message): message is string => Boolean(message));

  if (!messages.length && data.errors && !Array.isArray(data.errors)) {
    return Object.values(data.errors).flat();
  }

  return messages.length ? messages : ['Unable to save. Please review the form and try again.'];
}

export function isNotFoundError(error: unknown) {
  return Boolean(
    error &&
    typeof error === 'object' &&
    'status' in error &&
    (error as FetchBaseQueryError).status === 404,
  );
}
