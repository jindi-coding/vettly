import type { PropsWithChildren } from "react";
import { useEffect } from "react";

import { authActions } from "@/features/auth/store/authSlice";
import {
  clearStoredAuthSession,
  loadStoredAuthSession,
  storeAuthSession
} from "@/features/auth/utils/authSessionStorage";
import { useAppDispatch, useAppSelector } from "@/store/hooks";

export function AuthSessionManager({ children }: PropsWithChildren) {
  const dispatch = useAppDispatch();
  const auth = useAppSelector((state) => state.auth);

  useEffect(() => {
    dispatch(authActions.hydrateSession(loadStoredAuthSession()));
  }, [dispatch]);

  useEffect(() => {
    if (!auth.hasHydrated) {
      return;
    }

    if (auth.isAuthenticated && auth.user && auth.accessToken) {
      storeAuthSession({
        user: auth.user,
        accessToken: auth.accessToken,
        refreshToken: auth.refreshToken ?? undefined
      });
      return;
    }

    clearStoredAuthSession();
  }, [auth.accessToken, auth.hasHydrated, auth.isAuthenticated, auth.refreshToken, auth.user]);

  return <>{children}</>;
}
