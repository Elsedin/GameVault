// src/app/core/guards/my-auth-guard.ts
import { inject } from '@angular/core';
import { CanActivateFn, ActivatedRouteSnapshot, Router, RouterStateSnapshot } from '@angular/router';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { CurrentUserService } from '../services/auth/current-user.service';

/**
 * Guard for routes that require sign-in and/or admin role.
 *
 * Rules are set on the route via the myAuthData() helper:
 *   {
 *     path: 'admin',
 *     canActivate: [myAuthGuard],
 *     data: myAuthData({ requireAuth: true, requireAdmin: true }),
 *     ...
 *   }
 */
export const myAuthGuard: CanActivateFn = (
  route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot
) => {
  const auth = inject(AuthFacadeService);
  const currentUser = inject(CurrentUserService);
  const router = inject(Router);

  const authData = (route.data['auth'] ?? {}) as MyAuthRouteData;

  const requireAdmin = authData.requireAdmin === true;
  const requireAuth = authData.requireAuth === true || requireAdmin;

  if (!requireAuth) {
    return true;
  }

  const user = currentUser.snapshot;
  if (!user || !auth.hasValidSession()) {
    return router.createUrlTree(['/auth/login'], { queryParams: { returnUrl: state.url } });
  }

  if (requireAdmin && !user.isAdmin) {
    return router.createUrlTree([currentUser.getDefaultRoute()]);
  }

  return true;
};

export interface MyAuthRouteData {
  requireAuth?: boolean;
  requireAdmin?: boolean;
}

export function myAuthData(data: MyAuthRouteData): { auth: MyAuthRouteData } {
  return { auth: data };
}
