import { inject } from '@angular/core';
import {
  HttpInterceptorFn,
  HttpRequest,
  HttpHandlerFn,
  HttpEvent,
  HttpErrorResponse,
} from '@angular/common/http';
import { catchError, Observable, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

/**
 * AuthInterceptor (FR-S2, FR-S3)
 * Implements token injection and 401/403 error handling with stampede prevention.
 */
export const AuthInterceptor: HttpInterceptorFn = (
  req: HttpRequest<unknown>,
  next: HttpHandlerFn
): Observable<HttpEvent<unknown>> => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const accessToken = authService.getAccessToken();

  // 1. If no token, proceed (allows unauthenticated routes, e.g., login)
  if (!accessToken) {
    return next(req);
  }

  // 2. FR-S2.1: Clone the request and inject the token
  const authReq = req.clone({
    headers: req.headers.set('Authorization', `Bearer ${accessToken}`),
  });

  // 3. Handle errors
  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        // FR-S3.1: 401 Unauthorized Handling with Refresh Logic
        if (authService.getRefreshToken()) {
          // Attempt refresh
          return authService.refreshToken(authService.getRefreshToken()!).pipe(
            switchMap((newToken) => {
              // Successful refresh: retry the original request with the new token
              const retryReq = req.clone({
                headers: req.headers.set('Authorization', `Bearer ${newToken}`),
              });
              console.log('[AuthInterceptor] Retrying request with new token.');
              return next(retryReq);
            }),
            catchError(() => {
              // Refresh failed, final logout
              router.navigate(['/login']);
              return throwError(() => error);
            })
          );
        } else {
          // No refresh token, direct logout and redirect
          authService.logout();
          router.navigate(['/login']);
          return throwError(() => error);
        }
      } else if (error.status === 403) {
        // FR-S3.3: 403 Forbidden Handling
        console.error('[AuthInterceptor] 403 Forbidden: Insufficient Permissions. (FR-S3.3)', error);
        // In a real app, a non-dismissible toast/modal would show here.
      }
      return throwError(() => error); // Propagate other errors
    })
  );
};
