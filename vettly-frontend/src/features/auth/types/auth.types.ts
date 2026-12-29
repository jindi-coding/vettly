import type { Role } from "@/types/roles";

export type AuthUser = {
  id: string;
  email: string;
  name: string;
  roles: Role[];
};

export type AuthSession = {
  user: AuthUser;
  accessToken: string;
  refreshToken?: string;
};

export type LoginRequest = {
  email: string;
  password: string;
};

export type RegisterWithPasswordRequest = {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;
  phoneNumber?: string;
};

export type SelectableAuthRole = "worker" | "employer" | "admin";

export type GoogleAuthRequest = {
  idToken: string;
  userType: number;
};

export type AddAccountRequest = GoogleAuthRequest;

export type RefreshTokenRequest = {
  accessToken: string;
  refreshToken: string;
};

export type RevokeRefreshTokenRequest = {
  refreshToken: string;
};

export type ApiResponse<T> = {
  data: T;
  validation: {
    code: number;
    message?: string;
    errors?: string[];
  };
};

export type AuthResponseDto = {
  userId?: string;
  userType: number | string;
  accountStatus?: number | string;
  token: string;
  refreshToken?: string;
  tokenExpiresAt?: string;
  refreshTokenExpiresAt?: string;
  displayName: string;
};
