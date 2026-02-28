import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

/**
 * Role-based route guard factory.
 * Usage: canActivate: [roleGuard(['Admin', 'SysAdmin'])]
 * Redirects to /dashboard when the user's role is not in the allowed list.
 */
export const roleGuard = (allowedRoles: string[]): CanActivateFn => () => {
  const authService = inject(AuthService);
  const router      = inject(Router);
  const userRole    = authService.userRole();
  if (userRole && allowedRoles.includes(userRole)) return true;
  return router.createUrlTree(['/dashboard']);
};
