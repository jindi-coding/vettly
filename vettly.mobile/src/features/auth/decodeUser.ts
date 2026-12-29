import { jwtDecode } from 'jwt-decode';

export interface AuthUser {
  /** ASP.NET Identity user id (ClaimTypes.NameIdentifier). */
  id: string;
  email: string;
  userName: string;
  /** Vettly.Enums.UserType name, e.g. "Worker". */
  userType: string;
  /** Vettly.Enums.AccountLifecycleStatus name. */
  accountStatus: string;
  roles: string[];
  /** Access token expiry, in ms since epoch. */
  expiresAt: number | null;
}

// TokenService writes ClaimTypes.* claims; JwtSecurityTokenHandler shortens them to
// these names on the way out. The long URIs are accepted in case that mapping is disabled.
const CLAIMS = {
  id: ['nameid', 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'],
  email: ['email', 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'],
  userName: ['unique_name', 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'],
  userType: ['userType'],
  accountStatus: ['accountStatus'],
  roles: ['role', 'roles', 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
} as const;

type Payload = Record<string, unknown>;

const values = (payload: Payload, names: readonly string[]): string[] =>
  names.flatMap((name) => {
    const value = payload[name];
    // A claim that occurs once is a string; one that repeats is an array.
    if (Array.isArray(value)) return value.filter((v): v is string => typeof v === 'string');
    return typeof value === 'string' && value ? [value] : [];
  });

const first = (payload: Payload, names: readonly string[]) => values(payload, names)[0] ?? '';

/** Decodes the access token. Returns null if it is not a readable JWT. */
export function decodeUser(token: string): AuthUser | null {
  let payload: Payload;
  try {
    payload = jwtDecode<Payload>(token);
  } catch {
    return null;
  }

  return {
    id: first(payload, CLAIMS.id),
    email: first(payload, CLAIMS.email),
    userName: first(payload, CLAIMS.userName),
    userType: first(payload, CLAIMS.userType),
    accountStatus: first(payload, CLAIMS.accountStatus),
    roles: Array.from(new Set(values(payload, CLAIMS.roles))),
    expiresAt: typeof payload.exp === 'number' ? payload.exp * 1000 : null,
  };
}

/**
 * This app is for workers only; employer and admin accounts use the web app. The API writes the
 * enum name, but the numeric value (UserType.Worker = 0) is accepted too, as the web's
 * authSessionMapper does.
 */
export const isWorker = (user: Pick<AuthUser, 'userType'>) =>
  user.userType === 'Worker' || user.userType === '0';
