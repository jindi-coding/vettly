import type { ApiError } from '@/api';

/** Maps AuthController failures to a sentence for the auth screen. */
export function authErrorMessage(error: unknown): string {
  const { status, messages = [], validation } = (error ?? {}) as Partial<ApiError>;
  const hasServerMessage = Boolean(validation) && messages.length > 0;

  if (status === 401) return 'Incorrect email or password.';
  if (status === 409) {
    return hasServerMessage ? messages.join(' ') : 'An account already exists for that email.';
  }
  if (status === 400) {
    return messages.length
      ? messages.join(' ')
      : 'Please correct the highlighted fields and try again.';
  }
  if (typeof status === 'number' && status >= 500) {
    return 'The server is temporarily unavailable. Please try again.';
  }
  if (status === 'FETCH_ERROR' || status === 'TIMEOUT_ERROR') {
    return 'We could not reach the server. Check your connection and try again.';
  }
  return 'Unable to complete your request right now. Please try again.';
}

/** AuthController's Google login: 401 means Google's ID token didn't verify or didn't match. */
export function googleAuthErrorMessage(error: unknown): string {
  const { status } = (error ?? {}) as Partial<ApiError>;
  if (status === 401) return GOOGLE_SIGN_IN_ERROR;
  if (status === undefined) return GOOGLE_SIGN_IN_ERROR; // The Google SDK itself failed.
  return authErrorMessage(error);
}

export const GOOGLE_SIGN_IN_ERROR = 'Unable to sign in with Google. Please try again.';
