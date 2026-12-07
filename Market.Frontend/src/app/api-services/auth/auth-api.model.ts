// === COMMANDS (WRITE) ===

/**
 * Command for POST /api/auth/login
 * Corresponds to: LoginCommand.cs
 */
export interface LoginCommand {
  email: string;
  password: string;
  fingerprint?: string | null;
}

/**
 * Response for POST /api/auth/login
 * Corresponds to: LoginCommandDto.cs (same shape as the refresh response)
 */
export interface LoginCommandDto {
  accessToken: string;
  refreshToken: string;
  /**
   * ISO string (UTC) when access token expires
   * Example: "2025-12-02T23:59:59Z"
   */
  accessTokenExpiresAtUtc: string;
  /**
   * ISO string (UTC) when refresh token expires
   */
  refreshTokenExpiresAtUtc: string;
}

/**
 * Command for POST /api/auth/refresh
 * Corresponds to: RefreshTokenCommand.cs
 */
export interface RefreshTokenCommand {
  refreshToken: string;
  fingerprint?: string | null;
}

/**
 * Response for POST /api/auth/refresh
 * Corresponds to: RefreshTokenCommandDto.cs
 */
export interface RefreshTokenCommandDto {
  accessToken: string;
  refreshToken: string;
  /**
   * ISO string (UTC) when access token expires
   */
  accessTokenExpiresAtUtc: string;
  /**
   * ISO string (UTC) when refresh token expires
   */
  refreshTokenExpiresAtUtc: string;
}

/**
 * Command for POST /api/auth/logout
 * Corresponds to: LogoutCommand.cs
 */
export interface LogoutCommand {
  refreshToken: string;
}

/**
 * Command for POST /api/auth/register (anonymous)
 * Corresponds to: RegisterCommand.cs
 * The new user is a customer (no roles). Per-field errors: email ("Email je već registrovan."), password, ...
 */
export interface RegisterCommand {
  firstname: string;
  lastname: string;
  email: string;
  /** at least 8 characters, at least one letter and one digit (AppValidators.password) */
  password: string;
  address?: string | null;
  city?: string | null;
}

/**
 * Response for POST /api/auth/register → 201 + tokens (the user is signed in immediately).
 * Same shape as the login response.
 */
export type RegisterCommandDto = LoginCommandDto;

/**
 * Command for POST /api/auth/forgot-password (anonymous) → always 204,
 * even when the account does not exist (the response does not reveal which emails are registered).
 * Corresponds to: ForgotPasswordCommand.cs
 */
export interface ForgotPasswordCommand {
  email: string;
}

/**
 * Command for POST /api/auth/reset-password (anonymous) → 204.
 * email and token come from the link in the email (/auth/reset-password?email=...&token=...).
 * An invalid, expired, or already used token → 400 with an error on the "token" field.
 * Corresponds to: ResetPasswordCommand.cs
 */
export interface ResetPasswordCommand {
  email: string;
  token: string;
  newPassword: string;
}

/**
 * Response for GET /api/auth/me – profile of the signed-in user.
 * Corresponds to: GetMeQueryDto.cs
 */
export interface GetMeQueryDto {
  id: number;
  email: string;
  firstname: string;
  lastname: string;
  /** null = the user has not entered an address yet */
  address: string | null;
  city: string | null;
  isAdmin: boolean;
  isManager: boolean;
  isEmployee: boolean;
}

/**
 * Command for PUT /api/auth/me → 204. Email is not changed here.
 * Corresponds to: UpdateMeCommand.cs
 */
export interface UpdateMeCommand {
  firstname: string;
  lastname: string;
  address?: string | null;
  city?: string | null;
}

/**
 * Command for POST /api/auth/change-password → 200 + NEW tokens.
 * A wrong current password → 400 on the "currentPassword" field.
 * Corresponds to: ChangePasswordCommand.cs
 */
export interface ChangePasswordCommand {
  currentPassword: string;
  newPassword: string;
}

/**
 * Response for POST /api/auth/change-password: a new token pair for the current session
 * (the server revoked all other sessions). Same shape as the refresh response.
 */
export type ChangePasswordCommandDto = RefreshTokenCommandDto;
