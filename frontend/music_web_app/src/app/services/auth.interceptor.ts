import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const authService = inject(AuthService);
  const token = localStorage.getItem('access_token');

  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        const isRefreshEndpoint = req.url.includes('/api/auth/refresh');
        const isLoginEndpoint = req.url.includes('/api/auth/login');
        const isRegisterEndpoint = req.url.includes('/api/auth/register');

        if (isRefreshEndpoint) {
          console.log('Refresh token expired or invalid - logging out');
          authService.logout();
          router.navigate(['/login']);
          return throwError(() => error);
        }

        if (isLoginEndpoint || isRegisterEndpoint) {
          return throwError(() => error);
        }

        const refreshToken = localStorage.getItem('refresh_token');

        if (refreshToken) {
          console.log('Access token expired - refreshing...');
          return authService.refreshToken(refreshToken).pipe(
            switchMap((response) => {
              console.log('Token refreshed successfully');

              localStorage.setItem('access_token', response.token);
              localStorage.setItem('refresh_token', response.refreshToken);

              const retryReq = req.clone({
                setHeaders: {
                  Authorization: `Bearer ${response.token}`
                }
              });

              return next(retryReq);
            }),
            catchError((refreshError) => {
              console.log('Failed to refresh token - logging out');
              authService.logout();
              router.navigate(['/login']);
              return throwError(() => refreshError);
            })
          );
        } else {
          console.log('No refresh token - logging out');
          authService.logout();
          router.navigate(['/login']);
          return throwError(() => error);
        }
      }

      return throwError(() => error);
    })
  );
};
