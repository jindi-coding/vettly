import { useRouter } from "next/router";
import type { PropsWithChildren } from "react";
import { useEffect } from "react";

import { LoadingState } from "@/components/states/LoadingState";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";

export function PublicAuthRoute({ children }: PropsWithChildren) {
  const router = useRouter();
  const { hasHydrated, isAuthenticated, user } = useAuth();

  useEffect(() => {
    if (!hasHydrated) {
      return;
    }

    if (isAuthenticated) {
      void router.replace(getRedirectForRoles(user?.roles));
    }
  }, [hasHydrated, isAuthenticated, router, user?.roles]);

  if (!hasHydrated || isAuthenticated) {
    return <LoadingState label="Taking you to your dashboard" />;
  }

  return <>{children}</>;
}
