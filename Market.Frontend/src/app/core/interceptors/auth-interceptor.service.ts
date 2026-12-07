import {
  HttpErrorResponse,
  HttpEvent,
  HttpHandlerFn,
  HttpInterceptorFn,
  HttpRequest
} from '@angular/common/http';
import { inject, Injector } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Observable, throwError } from 'rxjs';
import { catchError, finalize, map, shareReplay, switchMap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { ToasterService } from '../services/toaster.service';

/**
 * Auth endpoints the interceptor does not touch (no token, no refresh logic):
 * - login/refresh: a 401 here means "wrong credentials / invalid refresh token",
 *   not "expired access token" – it must not start a refresh.
 * - logout: the backend allows it anonymously (it recognizes the session by the refresh token
 *   in the request body), and AuthFacadeService.logout() clears the tokens first anyway.
 * - register, forgot-password, reset-password: anonymous, like login (they do not need a token).
 * /api/auth/me and /api/auth/change-password are NOT here – they require sign-in, so they go with a token.
 */
const SKIPPED_AUTH_PATHS = [
  '/api/auth/login',
  '/api/auth/refresh',
  '/api/auth/logout',
  '/api/auth/register',
  '/api/auth/forgot-password',
  '/api/auth/reset-password'
];

/**
 * Refresh currently in progress – shared by all requests that get a 401 at the same time
 * (single-flight). null = no refresh is in progress.
 */
let refreshInFlight$: Observable<string> | null = null;

/**
 * HTTP interceptor that:
 * 1. Adds Authorization header with access token – ONLY for requests to our API (environment.apiUrl)
 * 2. Handles 401 errors by refreshing the token (one shared refresh call for concurrent requests)
 * 3. Retries the failed request once with the new token
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const path = getApiPath(req.url);

  // 1) The token is never sent to other domains (e.g. a CDN, someone else's API, /i18n/*.json),
  //    and auth endpoints go without a token.
  if (path === null || SKIPPED_AUTH_PATHS.includes(path)) {
    return next(req);
  }

  const auth = inject(AuthFacadeService);
  const injector = inject(Injector);

  // 2) Add Authorization header if token exists
  const usedToken = auth.getAccessToken();

  // 3) Handle 401 → refresh → retry (only once)
  return next(withToken(req, usedToken)).pipe(
    catchError((err: unknown) => {
      if (!(err instanceof HttpErrorResponse) || err.status !== 401) {
        return throwError(() => err);
      }

      // Storage already has a NEWER access token than the one the request was sent with:
      // another request, or ANOTHER TAB, refreshed the token in the meantime (all tabs share
      // localStorage) → just retry the request once with that token, without a new refresh.
      // Important: the backend treats reuse of an already rotated refresh token as theft
      // and ends ALL of the user's sessions – so we call refresh only if storage still has
      // the same token that received the 401.
      const currentToken = auth.getAccessToken();
      if (currentToken && currentToken !== usedToken) {
        return next(withToken(req, currentToken));
      }

      return refreshAccessToken(auth, injector).pipe(
        // refresh failed → the caller gets the original 401 error of their request
        catchError(() => throwError(() => err)),
        // The retried request goes straight on (next), not through this interceptor,
        // so it cannot loop. Its error (400, 404, 409...) is only
        // forwarded to the component – the user is NOT signed out because of it.
        switchMap((newToken) => next(withToken(req, newToken)))
      );
    })
  );
};

/**
 * Returns a new access token. If a refresh is already in progress, returns that same (shared) call.
 * If the refresh fails → sign out and redirect to /auth/login, and everyone waiting gets an error.
 */
function refreshAccessToken(auth: AuthFacadeService, injector: Injector): Observable<string> {
  if (refreshInFlight$) {
    return refreshInFlight$;
  }

  const refreshToken = auth.getRefreshToken();
  if (!refreshToken) {
    sessionExpired(auth, injector);
    return throwError(() => new Error('No refresh token'));
  }

  refreshInFlight$ = auth.refresh({ refreshToken, fingerprint: null }).pipe(
    map((res) => res.accessToken),
    // catchError is ONLY on the refresh call: a bad refresh token → sign out
    catchError((error: unknown) => {
      sessionExpired(auth, injector);
      return throwError(() => error);
    }),
    // the refresh has finished (success or not) → the next 401 may start a new one
    finalize(() => {
      refreshInFlight$ = null;
    }),
    // one HTTP call for everyone waiting; it is not cancelled if one of them unsubscribes
    // (important: the server may already have rotated the refresh token)
    shareReplay({ bufferSize: 1, refCount: false })
  );

  return refreshInFlight$;
}

/**
 * The session cannot be renewed → clear the tokens, go to /auth/login, and tell the user.
 */
function sessionExpired(auth: AuthFacadeService, injector: Injector): void {
  auth.redirectToLogin();
  const translate = injector.get(TranslateService);
  injector.get(ToasterService).warning(translate.instant('ERRORS.LOGIN_REQUIRED'));
}

function withToken(req: HttpRequest<unknown>, token: string | null): HttpRequest<unknown> {
  return token ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req;
}

/**
 * Request path relative to environment.apiUrl (e.g. "/api/auth/login"),
 * or null if the request is not going to our API.
 */
function getApiPath(url: string): string | null {
  const apiUrl = environment.apiUrl.replace(/\/+$/, '');
  if (url !== apiUrl && !url.startsWith(apiUrl + '/') && !url.startsWith(apiUrl + '?')) {
    return null;
  }
  return url.substring(apiUrl.length).split('?')[0].toLowerCase();
}
