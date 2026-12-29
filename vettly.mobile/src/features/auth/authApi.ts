import { baseApi, type ApiExtraOptions, type AuthResponse } from '@/api';

/** Vettly.Dto.Requests.LoginWithPasswordRequest */
export interface LoginRequest {
  email: string;
  password: string;
}

/** Vettly.Dto.Requests.RegisterWorkerWithPasswordRequest */
export interface RegisterWorkerRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber?: string;
}

/** Vettly.Dto.Requests.RequestGoogleAuthDto. `userType` is Vettly.Enums.UserType. */
export interface GoogleAuthRequest {
  idToken: string;
  userType: typeof WORKER_USER_TYPE;
}

/** Vettly.Dto.Response.CurrentUserResponseDto, from `GET auth/me`. */
export interface CurrentUser {
  id: string;
  email: string;
  /** Display name, falling back to the email. */
  name: string;
  /** Lowercase UserType names, e.g. ["worker"]. */
  roles: string[];
}

/** UserType.Worker. The same call signs a new Google user up and an existing one in. */
export const WORKER_USER_TYPE = 0;

// No bearer token, no refresh-and-retry on 401 (a 401 here means bad credentials),
// and no global toast: the auth screen shows these errors inline.
const anonymous: ApiExtraOptions = { skipAuth: true, silent: true };

/** AuthController; matches Vettly-fe/src/features/auth/api/authApi.ts. */
export const authApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    login: build.mutation<AuthResponse, LoginRequest>({
      query: (body) => ({ url: 'auth/login', method: 'POST', body }),
      extraOptions: anonymous,
    }),
    registerWorker: build.mutation<AuthResponse, RegisterWorkerRequest>({
      query: (body) => ({ url: 'auth/register/worker', method: 'POST', body }),
      extraOptions: anonymous,
    }),
    googleLogin: build.mutation<AuthResponse, GoogleAuthRequest>({
      query: (body) => ({ url: 'auth/google', method: 'POST', body }),
      extraOptions: anonymous,
    }),
    // Who the token belongs to, without rotating it. Cached until sign-out resets the API.
    // Silent: callers fall back to the token's claims, so a failure needs no toast.
    currentUser: build.query<CurrentUser, void>({
      query: () => 'auth/me',
      extraOptions: { silent: true } satisfies ApiExtraOptions,
    }),
  }),
});

export const {
  useCurrentUserQuery,
  useGoogleLoginMutation,
  useLoginMutation,
  useRegisterWorkerMutation,
} = authApi;
