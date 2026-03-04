import { inject } from '@angular/core';
import { CanActivateChildFn, CanActivateFn, Router, UrlTree } from '@angular/router';
import { AuthService } from '../services/auth.service';

const resolveProtectedAccess = (requestedUrl: string): boolean | UrlTree => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/auth'], {
    queryParams: { returnUrl: requestedUrl }
  });
};

export const authGuard: CanActivateFn = (_route, state) => resolveProtectedAccess(state.url);

export const authChildGuard: CanActivateChildFn = (_route, state) => resolveProtectedAccess(state.url);

export const guestGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/home']);
};

const resolveAdminAccess = (): boolean | UrlTree => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    return router.createUrlTree(['/auth'], {
      queryParams: { returnUrl: '/admin' }
    });
  }

  if (!authService.isAdmin()) {
    return router.createUrlTree(['/home']);
  }

  return true;
};

export const adminGuard: CanActivateFn = () => resolveAdminAccess();

export const adminChildGuard: CanActivateChildFn = () => resolveAdminAccess();
