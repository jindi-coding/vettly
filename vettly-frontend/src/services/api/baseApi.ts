import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import type { BaseQueryFn, FetchArgs, FetchBaseQueryError } from "@reduxjs/toolkit/query";

import { env } from "@/config/env";
import type { ApiResponse, AuthResponseDto, AuthSession } from "@/features/auth/types/auth.types";
import type { RootState } from "@/store/store";
import { authActions } from "@/features/auth/store/authSlice";
import { mapAuthResponse } from "@/features/auth/utils/authSessionMapper";

const rawBaseQuery = fetchBaseQuery({
  baseUrl: env.NEXT_PUBLIC_API_BASE_URL,
  prepareHeaders: (headers, { getState }) => {
    const token = (getState() as RootState).auth.accessToken;

    if (token) {
      headers.set("authorization", `Bearer ${token}`);
    }

    headers.set("accept", "application/json");
    return headers;
  }
});

let refreshPromise: Promise<AuthSession | null> | null = null;

export const apiTagTypes = [
  "AuthUser",
  "Worker",
  "Employer",
  "Vehicle",
  "VehicleDoc",
  "Verification",
  "VerificationHistory",
  "VerificationCheckConfiguration",
  "Document",
  "EmployerDocument",
  "Payment",
  "Review",
  "Rating",
  "Reputation",
  "EmployerTrustScore",
  "ReviewDispute",
  "ReviewCycle",
  "Capability",
  "Certification",
  "Requirement",
  "Billing",
  "WorkerApproval",
  "Lookup",
  "EmailLog"
] as const;

async function refreshSession(
  api: Parameters<BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError>>[1]
) {
  const { accessToken, refreshToken } = (api.getState() as RootState).auth;

  if (!accessToken || !refreshToken) {
    return null;
  }

  refreshPromise ??= Promise.resolve(
    rawBaseQuery(
      {
        url: "/auth/refresh-token",
        method: "POST",
        body: {
          accessToken,
          refreshToken
        }
      },
      api,
      {}
    )
  )
    .then((refreshResult) => {
      if (refreshResult.error || !refreshResult.data) {
        return null;
      }

      return mapAuthResponse(refreshResult.data as ApiResponse<AuthResponseDto>);
    })
    .finally(() => {
      refreshPromise = null;
    });

  return refreshPromise;
}

export const baseApi = createApi({
  reducerPath: "api",
  keepUnusedDataFor: 300,
  refetchOnFocus: false,
  refetchOnMountOrArgChange: false,
  refetchOnReconnect: true,
  baseQuery: async (args, api, extraOptions) => {
    let result = await rawBaseQuery(args, api, extraOptions);

    if (result.error?.status === 401) {
      const refreshedSession = await refreshSession(api);

      if (refreshedSession) {
        api.dispatch(authActions.setSession(refreshedSession));
        result = await rawBaseQuery(args, api, extraOptions);
      }

      if (result.error?.status === 401) {
        api.dispatch(authActions.clearSession());
      }
    }

    return result;
  },
  tagTypes: apiTagTypes,
  endpoints: () => ({})
});
