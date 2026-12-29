export const roles = ["worker", "employer", "admin"] as const;

export type Role = (typeof roles)[number];

export type Permission =
  | "workers:read"
  | "workers:write"
  | "employers:read"
  | "verifications:read"
  | "verifications:write"
  | "documents:upload"
  | "payments:read"
  | "profile:write"
  | "reviews:write"
  | "admin:access";

export const rolePermissions: Record<Role, Permission[]> = {
  worker: ["documents:upload", "profile:write", "reviews:write"],
  employer: ["workers:read", "verifications:read", "payments:read", "reviews:write"],
  admin: [
    "workers:read",
    "workers:write",
    "employers:read",
    "verifications:read",
    "verifications:write",
    "documents:upload",
    "payments:read",
    "profile:write",
    "reviews:write",
    "admin:access"
  ]
};
