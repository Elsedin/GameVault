// src/app/core/services/auth/auth-facade.service.ts
import { Injectable, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of, tap, catchError, map } from 'rxjs';
import { jwtDecode } from 'jwt-decode';

import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import {
  ChangePasswordCommand,
  ChangePasswordCommandDto,
  LoginCommand,
  LoginCommandDto,
  LogoutCommand,
  RefreshTokenCommand,
  RefreshTokenCommandDto,
  RegisterCommand,
  RegisterCommandDto,
} from '../../../api-services/auth/auth-api.model';

import { AuthStorageService } from './auth-storage.service';
import { isSafeReturnUrl } from './return-url';
import { CurrentUserDto } from './current-user.dto';
import { JwtPayloadDto } from './jwt-payload.dto';

/**
 * Main auth service (facade).
 * - talks to AuthApiService (HTTP)
 * - talks to AuthStorageService (localStorage)
 * - decodes the JWT and holds CurrentUser as a signal
 *
 * Used in:
 * - the interceptor (getAccessToken, refresh)
 * - guards (isAuthenticated, isAdmin)
 * - components (login, registration, password change, logout, navbar)
 *
 * Only calls that change tokens live here. Other auth calls (forgotten password,
 * profile /api/auth/me) go from the component directly through AuthApiService.
 */
@Injectable({ providedIn: 'root' })
export class AuthFacadeService {
  private api = inject(AuthApiService);
  private storage = inject(AuthStorageService);
  private router = inject(Router);

  // === REACTIVE STATE: current user ===

  private _currentUser = signal<CurrentUserDto | null>(null);

  /** readonly signal for the UI – read as auth.currentUser() */
  currentUser = this._currentUser.asReadonly();

  /** computed signals over the current user */
  isAuthenticated = computed(() => !!this._currentUser());
  isAdmin = computed(() => this._currentUser()?.isAdmin ?? false);
  isManager = computed(() => this._currentUser()?.isManager ?? false);
  isEmployee = computed(() => this._currentUser()?.isEmployee ?? false);

  /** Access token expiry (ms since the epoch), from the JWT "exp" claim. */
  private accessTokenExpiresAtMs: number | null = null;

  constructor() {
    // try to initialize from an existing access token
    this.initializeFromToken();
  }

  // =========================================================
  // PUBLIC API
  // =========================================================

  /**
   * Sign the user in (email + password).
   * Stores the tokens, decodes the JWT, and fills in the current user state.
   */
  login(payload: LoginCommand): Observable<void> {
    return this.api.login(payload).pipe(
      tap((response: LoginCommandDto) => {
        this.storage.saveLogin(response);           // access + refresh + expiries
        this.decodeAndSetUser(response.accessToken); // fill in _currentUser
      }),
      map(() => void 0)
    );
  }

  /**
   * Register a new customer. The backend returns tokens (as with login), so the user is signed in immediately.
   */
  register(payload: RegisterCommand): Observable<void> {
    return this.api.register(payload).pipe(
      tap((response: RegisterCommandDto) => {
        this.storage.saveLogin(response);
        this.decodeAndSetUser(response.accessToken);
      }),
      map(() => void 0)
    );
  }

  /**
   * Change the password of the signed-in user.
   * The server revokes ALL sessions (other devices are signed out) and returns new tokens for this one –
   * we store them the same way as on refresh, so the user stays signed in here.
   */
  changePassword(payload: ChangePasswordCommand): Observable<void> {
    return this.api.changePassword(payload).pipe(
      tap((response: ChangePasswordCommandDto) => {
        this.storage.saveRefresh(response);
        this.decodeAndSetUser(response.accessToken);
      }),
      map(() => void 0)
    );
  }

  /**
   * Sign the user out:
   * - locally clear state and tokens
   * - try to invalidate the refresh token on the server (ignore errors)
   */
  logout(): Observable<void> {
    const refreshToken = this.storage.getRefreshToken();

    // 1) clear locally (optimistic logout)
    this.clearUserState();

    // 2) no refresh token → no API call either
    if (!refreshToken) {
      return of(void 0);
    }

    const payload: LogoutCommand = { refreshToken };

    // 3) try a server-side logout, ignore errors
    return this.api.logout(payload).pipe(catchError(() => of(void 0)));
  }

  /**
   * Refresh the access token – uses the refresh token.
   * Called by the interceptor when it gets a 401.
   */
  refresh(payload: RefreshTokenCommand): Observable<RefreshTokenCommandDto> {
    return this.api.refresh(payload).pipe(
      tap((response: RefreshTokenCommandDto) => {
        this.storage.saveRefresh(response);           // store the new tokens
        this.decodeAndSetUser(response.accessToken);  // update the current user
      })
    );
  }

  /**
   * Utility for guards/interceptors – clear auth state and go to /auth/login.
   * The current page goes as returnUrl, so after signing in again the user returns to it.
   */
  redirectToLogin(): void {
    this.clearUserState();
    const returnUrl = this.router.url;
    this.router.navigate(['/auth/login'], {
      queryParams: isSafeReturnUrl(returnUrl) && returnUrl !== '/' ? { returnUrl } : {}
    });
  }

  /**
   * Whether the user has a session they can still use (used by the guard):
   * - not signed in → no
   * - has a refresh token that has not expired → yes (the interceptor will renew the access token on 401)
   * - has no (valid) refresh token → the access token must still be valid
   */
  hasValidSession(): boolean {
    if (!this._currentUser()) {
      return false;
    }

    const refreshToken = this.storage.getRefreshToken();
    if (refreshToken && !this.isInPast(this.storage.getRefreshTokenExpiresAtUtc())) {
      return true;
    }

    return !this.isInPast(this.accessTokenExpiresAtMs);
  }

  // =========================================================
  // GETTERS FOR THE INTERCEPTOR
  // =========================================================

  /**
   * Access token for the Authorization header.
   */
  getAccessToken(): string | null {
    return this.storage.getAccessToken();
  }

  /**
   * Refresh token for the refresh call.
   */
  getRefreshToken(): string | null {
    return this.storage.getRefreshToken();
  }

  // =========================================================
  // PRIVATE HELPERS
  // =========================================================

  /**
   * On application start (constructor) – try to restore state from an existing token.
   */
  private initializeFromToken(): void {
    const token = this.storage.getAccessToken();
    if (token) {
      this.decodeAndSetUser(token);
    }
  }

  /**
   * Decode the JWT and set the current user state.
   */
  private decodeAndSetUser(token: string): void {
    try {
      const payload = jwtDecode<JwtPayloadDto>(token);

      const user: CurrentUserDto = {
        userId: Number(payload.sub),
        email: payload.email,
        isAdmin: payload.is_admin === 'true',
        isManager: payload.is_manager === 'true',
        isEmployee: payload.is_employee === 'true',
        tokenVersion: Number(payload.ver),
      };

      this._currentUser.set(user);
      this.accessTokenExpiresAtMs = payload.exp ? payload.exp * 1000 : null;
    } catch (error) {
      console.error('Failed to decode JWT token:', error);
      this._currentUser.set(null);
      this.accessTokenExpiresAtMs = null;
    }
  }

  /**
   * Clear the user state + all tokens from storage.
   */
  private clearUserState(): void {
    this._currentUser.set(null);
    this.accessTokenExpiresAtMs = null;
    this.storage.clear();
  }

  /**
   * true if the moment (ISO string or ms) is in the past; an unknown expiry (null) is not treated as expired.
   */
  private isInPast(value: string | number | null): boolean {
    if (value === null) {
      return false;
    }
    const time = typeof value === 'number' ? value : Date.parse(value);
    return !Number.isNaN(time) && time <= Date.now();
  }
}
