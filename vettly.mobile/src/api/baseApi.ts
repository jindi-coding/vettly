import { createApi } from '@reduxjs/toolkit/query/react';

import { baseQuery } from './baseQuery';

/**
 * The one RTK Query API for the Vettly backend. Features add their endpoints with
 * `baseApi.injectEndpoints(...)`; paths are relative to `${API_URL}/api/v1/`, e.g.
 * `query: () => 'workers/profile'`. Pass `extraOptions` (ApiExtraOptions) to opt out of auth,
 * the login redirect, or the error toast.
 */
export const baseApi = createApi({
  reducerPath: 'api',
  baseQuery,
  // Screens that failed while offline load again once the connection is back (see
  // src/api/connectivity.ts).
  refetchOnReconnect: true,
  tagTypes: [
    'Capability',
    'Certification',
    'Document',
    'Lookup',
    'Payment',
    'Requirement',
    'Verification',
    'Worker',
  ],
  endpoints: () => ({}),
});
