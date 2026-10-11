import type { ApiResponse, AuthResponseDto, AuthSession } from "@/features/auth/types/auth.types";
import type { Role } from "@/types/roles";

const userTypeByValue: Record<string, Role> = {
  "0": "worker",
  Worker: "worker",
  "1": "employer",
  Employer: "employer",
  "3": "admin",
  Admin: "admin"
};

type JwtPayload = {
  sub?: string;
  email?: string;
  name?: string;
  unique_name?: string;
  nameid?: string;
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"?: string;
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"?: string;
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"?: string;
};

function decodeJwtPayload(token: string): JwtPayload {
  try {
    const payload = token.split(".")[1];

    if (!payload || typeof globalThis.atob !== "function") {
      return {};
    }

    const normalizedPayload = payload.replace(/-/g, "+").replace(/_/g, "/");
    const paddedPayload = normalizedPayload.padEnd(
      normalizedPayload.length + ((4 - (normalizedPayload.length % 4)) % 4),
      "="
    );
    return JSON.parse(globalThis.atob(paddedPayload)) as JwtPayload;
  } catch {
    return {};
  }
}

export function mapAuthResponse(response: ApiResponse<AuthResponseDto>): AuthSession {
  const token = response.data.token;
  const userType = String(response.data.userType);
  const role = userTypeByValue[userType] ?? "worker";
  const claims = decodeJwtPayload(token);
  const id =
    response.data.userId ??
    claims.sub ??
    claims.nameid ??
    claims["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] ??
    "";
  const email =
    claims.email ??
    claims["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] ??
    "";
  const name =
    claims.name ??
    claims.unique_name ??
    claims["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"];

  return {
    user: {
      id,
      email,
      name: response.data.displayName || name || email || "Signed-in user",
      roles: [role]
    },
    accessToken: token,
    refreshToken: response.data.refreshToken
  };
}
