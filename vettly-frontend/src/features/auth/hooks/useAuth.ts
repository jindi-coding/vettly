import { useCallback, useMemo } from "react";

import { useAppSelector } from "@/store/hooks";
import type { Permission, Role } from "@/types/roles";
import { rolePermissions } from "@/types/roles";

export function useAuth() {
  const auth = useAppSelector((state) => state.auth);
  const userRoles = auth.user?.roles;

  const permissions = useMemo(
    () => new Set<Permission>(userRoles?.flatMap((role) => rolePermissions[role]) ?? []),
    [userRoles]
  );

  const hasRole = useCallback((role: Role) => Boolean(userRoles?.includes(role)), [userRoles]);
  const hasAnyRole = useCallback(
    (roles: Role[]) => roles.some((role) => userRoles?.includes(role)),
    [userRoles]
  );
  const can = useCallback((permission: Permission) => permissions.has(permission), [permissions]);

  return {
    ...auth,
    hasRole,
    hasAnyRole,
    can
  };
}
