import { baseApi } from "@/services/api/baseApi";
import type {
  ApiResponse,
  AddAccountRequest,
  LoginRequest,
  RegisterWithPasswordRequest,
  RefreshTokenRequest,
  RevokeRefreshTokenRequest,
  AuthUser,
  GoogleAuthRequest
} from "@/features/auth/types/auth.types";
import type { AuthSession } from "@/features/auth/types/auth.types";
import { mapAuthResponse } from "@/features/auth/utils/authSessionMapper";

export const authApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    login: builder.mutation<AuthSession, LoginRequest>({
      query: (body) => ({
        url: "/auth/login",
        method: "POST",
        body
      }),
      transformResponse: mapAuthResponse,
      invalidatesTags: ["AuthUser"]
    }),
    registerWorker: builder.mutation<AuthSession, RegisterWithPasswordRequest>({
      query: (body) => ({
        url: "/auth/register/worker",
        method: "POST",
        body
      }),
      transformResponse: mapAuthResponse,
      invalidatesTags: ["AuthUser"]
    }),
    registerIndividualEmployer: builder.mutation<AuthSession, RegisterWithPasswordRequest>({
      query: (body) => ({
        url: "/auth/register/individual-employer",
        method: "POST",
        body
      }),
      transformResponse: mapAuthResponse,
      invalidatesTags: ["AuthUser"]
    }),
    googleLogin: builder.mutation<AuthSession, GoogleAuthRequest>({
      query: (body) => ({
        url: "/auth/google",
        method: "POST",
        body
      }),
      transformResponse: mapAuthResponse,
      invalidatesTags: ["AuthUser"]
    }),
    addAccount: builder.mutation<AuthSession, AddAccountRequest>({
      query: (body) => ({
        url: "/account/add-account",
        method: "POST",
        body
      }),
      transformResponse: mapAuthResponse,
      invalidatesTags: ["AuthUser"]
    }),
    refreshToken: builder.mutation<AuthSession, RefreshTokenRequest>({
      query: (body) => ({
        url: "/auth/refresh-token",
        method: "POST",
        body
      }),
      transformResponse: mapAuthResponse,
      invalidatesTags: ["AuthUser"]
    }),
    revokeRefreshToken: builder.mutation<boolean, RevokeRefreshTokenRequest>({
      query: (body) => ({
        url: "/auth/revoke-refresh-token",
        method: "POST",
        body
      }),
      transformResponse: (response: ApiResponse<boolean>) => response.data,
      invalidatesTags: ["AuthUser"]
    }),
    getCurrentUser: builder.query<AuthUser, void>({
      query: () => "/auth/me",
      transformResponse: (response: ApiResponse<AuthUser>) => response.data,
      providesTags: ["AuthUser"]
    }),
    logout: builder.mutation<void, void>({
      query: () => ({
        url: "/auth/logout",
        method: "POST"
      }),
      invalidatesTags: ["AuthUser"]
    })
  })
});

export const {
  useLoginMutation,
  useRegisterWorkerMutation,
  useRegisterIndividualEmployerMutation,
  useGoogleLoginMutation,
  useAddAccountMutation,
  useRefreshTokenMutation,
  useRevokeRefreshTokenMutation,
  useGetCurrentUserQuery,
  useLogoutMutation
} = authApi;
