/**
 * Vettly.Dto.ResponseDto<T>, which every ResponseDto-returning controller sends. The backend's
 * Vettly.Utilities.ValidationMessage is `{ code, messages }`; `message` and `errors` are kept
 * because the web client reads them too.
 */
export interface ApiResponse<T> {
  data: T;
  validation: ApiValidation;
}

export interface ApiValidation {
  code: number;
  message?: string;
  messages?: string[];
  errors?: string[];
}

/** Vettly.Dto.Response.ResponseAuthDto — returned by login, register and `auth/refresh-token`. */
export interface AuthResponse {
  userId: string;
  userType: string;
  accountStatus: string;
  token: string;
  refreshToken: string;
  tokenExpiresAt: string;
  refreshTokenExpiresAt: string;
  displayName: string;
}

/** Vettly.Dto.Requests.RequestRefreshTokenDto — the expired access token plus the refresh token. */
export interface RefreshTokenRequest {
  accessToken: string;
  refreshToken: string;
}

/**
 * The error every endpoint rejects with. `status` is the HTTP status, or one of
 * RTK Query's string codes when no response was received (e.g. 'FETCH_ERROR').
 */
export interface ApiError {
  status: number | 'FETCH_ERROR' | 'PARSING_ERROR' | 'TIMEOUT_ERROR' | 'CUSTOM_ERROR';
  messages: string[];
  validation?: ApiValidation;
  /** The raw error body (an ApiResponse, a string array, or ASP.NET ProblemDetails). */
  data?: unknown;
}

/** Per-endpoint options, passed as `extraOptions` on an endpoint definition. */
export interface ApiExtraOptions {
  /** Send no bearer token and never refresh — for login/register, which must surface their own 401s. */
  skipAuth?: boolean;
  /** Don't end the session and route to /login on an unrecoverable 401. */
  redirectOnUnauthorized?: boolean;
  /** Don't show the global error toast; the screen handles the error itself. */
  silent?: boolean;
}
