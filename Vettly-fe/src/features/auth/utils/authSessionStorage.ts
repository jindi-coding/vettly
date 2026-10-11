import type { AuthSession } from "@/features/auth/types/auth.types";

const authSessionStorageKey = "vettly.auth.session";

export function loadStoredAuthSession() {
  if (typeof window === "undefined") {
    return null;
  }

  try {
    const rawSession = window.sessionStorage.getItem(authSessionStorageKey);
    return rawSession ? (JSON.parse(rawSession) as AuthSession) : null;
  } catch {
    return null;
  }
}

export function storeAuthSession(session: AuthSession) {
  if (typeof window === "undefined") {
    return;
  }

  window.sessionStorage.setItem(authSessionStorageKey, JSON.stringify(session));
}

export function clearStoredAuthSession() {
  if (typeof window === "undefined") {
    return;
  }

  window.sessionStorage.removeItem(authSessionStorageKey);
}
