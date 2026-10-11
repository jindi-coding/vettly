import type { Role } from "@/types/roles";

export const roleRedirects: Record<Role, string> = {
  worker: "/worker/onboarding",
  employer: "/employer/access",
  admin: "/admin/verification"
};

export function getRedirectForRole(role?: Role | null) {
  return role ? (roleRedirects[role] ?? "/") : "/";
}

export function getRedirectForRoles(roles?: Role[] | null) {
  return getRedirectForRole(roles?.[0] ?? null);
}
