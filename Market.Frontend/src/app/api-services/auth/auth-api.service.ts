import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  LoginCommand,
  LoginCommandDto,
  RefreshTokenCommand,
  RefreshTokenCommandDto,
  LogoutCommand,
  RegisterCommand,
  RegisterCommandDto,
  ForgotPasswordCommand,
  ResetPasswordCommand,
  GetMeQueryDto,
  UpdateMeCommand,
  ChangePasswordCommand,
  ChangePasswordCommandDto
} from './auth-api.model';

/**
 * Calls that return tokens (login, refresh, register, change-password) from components go
 * through AuthFacadeService – it stores the tokens and refreshes the signed-in user.
 */
@Injectable({
  providedIn: 'root'
})
export class AuthApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/auth`;
  private http = inject(HttpClient);

  /**
   * POST /api/auth/login
   * Authenticate user and get access/refresh tokens.
   */
  login(payload: LoginCommand): Observable<LoginCommandDto> {
    return this.http.post<LoginCommandDto>(`${this.baseUrl}/login`, payload);
  }

  /**
   * POST /api/auth/refresh
   * Refresh access token using refresh token.
   */
  refresh(payload: RefreshTokenCommand): Observable<RefreshTokenCommandDto> {
    return this.http.post<RefreshTokenCommandDto>(`${this.baseUrl}/refresh`, payload);
  }

  /**
   * POST /api/auth/logout
   * Invalidate refresh token and logout user.
   */
  logout(payload: LogoutCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/logout`, payload);
  }

  /**
   * POST /api/auth/register → 201 + tokens (the new customer is signed in immediately).
   */
  register(payload: RegisterCommand): Observable<RegisterCommandDto> {
    return this.http.post<RegisterCommandDto>(`${this.baseUrl}/register`, payload);
  }

  /**
   * POST /api/auth/forgot-password → always 204 (sends a password-change link if the account exists).
   */
  forgotPassword(payload: ForgotPasswordCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/forgot-password`, payload);
  }

  /**
   * POST /api/auth/reset-password → 204 (new password; all of the user's sessions are signed out).
   */
  resetPassword(payload: ResetPasswordCommand): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/reset-password`, payload);
  }

  /**
   * GET /api/auth/me – profile of the signed-in user.
   */
  getMe(): Observable<GetMeQueryDto> {
    return this.http.get<GetMeQueryDto>(`${this.baseUrl}/me`);
  }

  /**
   * PUT /api/auth/me → 204 (first name, last name, address, city).
   */
  updateMe(payload: UpdateMeCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/me`, payload);
  }

  /**
   * POST /api/auth/change-password → 200 + new tokens (other sessions are signed out).
   */
  changePassword(payload: ChangePasswordCommand): Observable<ChangePasswordCommandDto> {
    return this.http.post<ChangePasswordCommandDto>(`${this.baseUrl}/change-password`, payload);
  }
}
