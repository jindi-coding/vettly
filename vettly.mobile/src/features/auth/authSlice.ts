import { createSlice, type PayloadAction } from '@reduxjs/toolkit';

import type { AuthUser } from './decodeUser';

export type AuthStatus = 'restoring' | 'authenticated' | 'anonymous';

export interface AuthState {
  status: AuthStatus;
  user: AuthUser | null;
}

const initialState: AuthState = { status: 'restoring', user: null };

// Tokens live in tokenStorage (secure store), not here, so they never show up in
// Redux devtools or persisted state. This slice only holds who is signed in.
export const authSlice = createSlice({
  name: 'auth',
  initialState,
  reducers: {
    /** A session was restored, started at login, or its access token was refreshed. */
    signedIn: (state, action: PayloadAction<AuthUser>) => {
      state.status = 'authenticated';
      state.user = action.payload;
    },
    signedOut: (state) => {
      state.status = 'anonymous';
      state.user = null;
    },
  },
  selectors: {
    selectAuthStatus: (state) => state.status,
    selectCurrentUser: (state) => state.user,
  },
});

export const { signedIn, signedOut } = authSlice.actions;
export const { selectAuthStatus, selectCurrentUser } = authSlice.selectors;
