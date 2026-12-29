import { useRouter } from "next/router";
import type { PropsWithChildren } from "react";
import { useEffect } from "react";

import { LoadingState } from "@/components/states/LoadingState";
import { useAuth } from "@/features/auth/hooks/useAuth";
import { getRedirectForRoles } from "@/features/auth/utils/roleRedirects";
import type { Role } from "@/types/roles";

type RequireAuthProps = PropsWithChildren<{
  roles?: Role[];
}>;

export function RequireAuth({ children, roles }: RequireAuthProps) {
  const router = useRouter();
  const { hasHydrated, isAuthenticated, hasAnyRole, user } = useAuth();
  const isAllowed = isAuthenticated && (!roles?.length || hasAnyRole(roles));

  useEffect(() => {
    if (!hasHydrated) {
      return;
    }

    if (!isAuthenticated) {
      void router.replace(`/auth/login?redirect=${encodeURIComponent(router.asPath)}`);
      return;
    }

    if (roles?.length && !hasAnyRole(roles)) {
      void router.replace(getRedirectForRoles(user?.roles));
    }
  }, [hasAnyRole, hasHydrated, isAuthenticated, roles, router, user?.roles]);

  if (!hasHydrated || !isAllowed) {
    return <LoadingState label="Checking access" />;
  }

  return <>{children}</>;
}
