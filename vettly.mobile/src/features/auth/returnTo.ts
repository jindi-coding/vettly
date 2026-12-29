import { useGlobalSearchParams, usePathname, useSegments, type Href } from 'expo-router';

// Ported from koya.mobile.

/**
 * Link to the login screen. Pass `returnTo` when login *replaces* the screen that
 * needs auth (RequireAuth's redirect), so it can be opened again afterwards. When
 * login is pushed on top of that screen, leave it out: login just goes back.
 */
export const loginHref = (returnTo?: string): Href =>
  returnTo ? { pathname: '/login', params: { returnTo } } : '/login';

/**
 * Validates a `returnTo` param. Only in-app paths are accepted, so a crafted deep
 * link can't send a freshly signed-in user somewhere else (or back to the sign-in screens).
 */
export function safeReturnTo(value: string | string[] | undefined): Href | null {
  const path = Array.isArray(value) ? value[0] : value;
  if (!path || !path.startsWith('/') || path.startsWith('//') || path.includes('\\')) return null;
  if (/^\/(?:login|register|welcome)(?:[/?#]|$)/.test(path)) return null;
  return path as Href;
}

const DYNAMIC_SEGMENT = /^\[(?:\.\.\.)?([^\]]+)\]$/;

/**
 * Builds an href for the current screen from its path and query, e.g.
 * `/payments/callback?reference=abc`. Dynamic segment params (`[id]`) are already in the path,
 * so they are not repeated in the query.
 */
export function buildHref(
  pathname: string,
  segments: readonly string[],
  params: Record<string, string | string[] | undefined>,
): string {
  const inPath = new Set(segments.map((segment) => DYNAMIC_SEGMENT.exec(segment)?.[1]));
  const query = Object.entries(params)
    .filter(([key]) => !inPath.has(key))
    .flatMap(([key, value]) =>
      ([] as string[])
        .concat(value ?? [])
        .map((item) => `${encodeURIComponent(key)}=${encodeURIComponent(item)}`),
    )
    .join('&');
  return query ? `${pathname}?${query}` : pathname;
}

export function useCurrentHref(): string {
  const pathname = usePathname();
  const segments = useSegments();
  const params = useGlobalSearchParams();
  return buildHref(pathname, segments, params);
}
