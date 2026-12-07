// src/app/core/guards/my-auth-guard.ts
import { inject } from '@angular/core';
import { CanActivateFn, ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { CurrentUserService } from '../services/auth/current-user.service';

/**
 * Guard for routes that require sign-in and/or a role.
 *
 * Rules are set on the route via the myAuthData() helper:
 *   {
 *     path: 'admin',
 *     canActivate: [myAuthGuard],
 *     data: myAuthData({ requireAuth: true, requireAdmin: true }),
 *     ...
 *   }
 *
 * The guard can also sit on a single child route (see /checkout in public-routing-module.ts).
 *
 * An unsigned-in user goes to /auth/login?returnUrl=<requested address>, and login later
 * sends them back there (only to a path inside the app – see core/services/auth/return-url.ts).
 *
 * Note: the guard only protects the UI (navigation). Real data protection is done by the backend
 * ([Authorize] / policy) – the frontend can always be bypassed.
 */
export const myAuthGuard: CanActivateFn = (
  route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot
) => {
  const auth = inject(AuthFacadeService);
  const currentUser = inject(CurrentUserService);
  const router = inject(Router);

  // myAuthData() packs the rules under the "auth" key
  const authData = (route.data['auth'] ?? {}) as MyAuthRouteData;

  const requireAdmin = authData.requireAdmin === true;
  const requireManager = authData.requireManager === true;
  const requireEmployee = authData.requireEmployee === true;
  // requiring any role also implies sign-in
  const requireAuth =
    authData.requireAuth === true || requireAdmin || requireManager || requireEmployee;

  // If auth is not required → allow (public routes)
  if (!requireAuth) {
    return true;
  }

  // 1) the user is not logged in or their session has expired → login, with the address to return to
  const user = currentUser.snapshot;
  if (!user || !auth.hasValidSession()) {
    return router.createUrlTree(['/auth/login'], { queryParams: { returnUrl: state.url } });
  }

  // 2) role check – if the user does not have the required role → their home route
  if (
    (requireAdmin && !user.isAdmin) ||
    (requireManager && !user.isManager) ||
    (requireEmployee && !user.isEmployee)
  ) {
    return router.createUrlTree([currentUser.getDefaultRoute()]);
  }

  return true;
};

export interface MyAuthRouteData {
  requireAuth?: boolean;
  requireAdmin?: boolean;
  requireManager?: boolean;
  requireEmployee?: boolean;
}

export function myAuthData(data: MyAuthRouteData): { auth: MyAuthRouteData } {
  return { auth: data };
}
