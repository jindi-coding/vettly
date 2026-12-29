import type { FetchBaseQueryError } from '@reduxjs/toolkit/query';

import type { ApiError, ApiValidation } from './types';

const text = (value: unknown): string[] => {
  if (typeof value === 'string' && value.trim()) return [value.trim()];
  if (Array.isArray(value)) return value.flatMap(text);
  return [];
};

/**
 * Extracts messages from Vettly's error bodies: ApiResponse validation, the bare string arrays
 * the capability and certification controllers return (`BadRequest(Validation.Messages)`), and
 * ASP.NET ProblemDetails from model binding.
 */
export const apiErrorMessages = (payload: unknown, status?: ApiError['status']): string[] => {
  if (typeof payload === 'string' || Array.isArray(payload)) {
    const messages = text(payload);
    if (messages.length) return messages;
  } else if (payload && typeof payload === 'object') {
    const error = payload as Record<string, any>;
    const messages = [
      ...text(error.validation?.message),
      ...text(error.validation?.messages),
      ...text(error.validation?.errors),
      ...text(error.messages),
      ...(Array.isArray(error.errors) ? text(error.errors) : []),
      ...(error.errors && !Array.isArray(error.errors)
        ? Object.values(error.errors).flatMap(text)
        : []),
    ];

    if (!messages.length)
      messages.push(...text(error.detail), ...text(error.message), ...text(error.title));
    if (messages.length) return Array.from(new Set(messages));
  }

  if (status === 'FETCH_ERROR' || status === 'TIMEOUT_ERROR') {
    return ['We could not reach the server. Check your connection and try again.'];
  }
  return [
    typeof status === 'number' && status >= 500
      ? 'The server could not complete your request. Please try again.'
      : 'The request could not be completed. Please try again.',
  ];
};

export const toApiError = (error: FetchBaseQueryError): ApiError => {
  // PARSING_ERROR keeps the real HTTP status in originalStatus.
  const status = error.status === 'PARSING_ERROR' ? error.originalStatus : error.status;
  const data = 'data' in error ? error.data : undefined;
  const validation =
    data && typeof data === 'object' && 'validation' in data
      ? (data as { validation: ApiValidation }).validation
      : undefined;

  return {
    status,
    messages: apiErrorMessages(data, status),
    ...(validation ? { validation } : {}),
    ...(data !== undefined ? { data } : {}),
  };
};

/** The messages of an error a mutation's `unwrap()` rejected with, or `fallback`. */
export const errorMessages = (error: unknown, fallback: string): string[] => {
  const messages = (error as Partial<ApiError> | undefined)?.messages;
  return Array.isArray(messages) && messages.length ? messages : [fallback];
};

export const isNotFound = (error: unknown) => (error as Partial<ApiError>)?.status === 404;
