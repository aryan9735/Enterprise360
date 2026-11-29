import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpInterceptor,
  HttpErrorResponse
} from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, filter, take, switchMap } from 'rxjs/operators';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';
import { Router } from '@angular/router';

@Injectable()
export class JwtInterceptor implements HttpInterceptor {
  private isRefreshing = false;
  private refreshTokenSubject = new BehaviorSubject<boolean | null>(null);

  constructor(
    private authService: AuthService,
    private toastService: ToastService,
    private router: Router
  ) {}

  intercept(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    const token = this.authService.token;
    if (token) {
      request = this.addToken(request, token);
    }

    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) {
          if (!request.url.includes('/api/auth/login') && !request.url.includes('/api/auth/refresh-token')) {
            return this.handle401Error(request, next);
          }
        } else if (error.status === 403) {
          this.toastService.error('You are not authorized to perform this action or view this resource.', 'Access Forbidden');
          this.router.navigate(['/forbidden']);
        } else if (error.status === 404) {
          const message = error.error?.message || 'Requested resource was not found.';
          this.toastService.warning(message, 'Not Found');
        } else if (error.status === 500) {
          this.toastService.error('A server error occurred. Please contact system support.', 'Internal Error');
        } else if (error.status === 0) {
          this.toastService.error('Unable to connect to the server. Please check your network.', 'Network Error');
        }

        return throwError(() => error);
      })
    );
  }

  private addToken(request: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
    return request.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  private handle401Error(request: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    if (!this.isRefreshing) {
      this.isRefreshing = true;
      this.refreshTokenSubject.next(null);

      return this.authService.refreshSession().pipe(
        switchMap((success: boolean) => {
          this.isRefreshing = false;
          if (success && this.authService.token) {
            this.refreshTokenSubject.next(true);
            return next.handle(this.addToken(request, this.authService.token));
          }
          this.authService.logout();
          return throwError(() => new Error('Session expired'));
        }),
        catchError(err => {
          this.isRefreshing = false;
          this.authService.logout();
          return throwError(() => err);
        })
      );
    }

    return this.refreshTokenSubject.pipe(
      filter(result => result !== null),
      take(1),
      switchMap(() => {
        const token = this.authService.token;
        return token ? next.handle(this.addToken(request, token)) : throwError(() => new Error('No token'));
      })
    );
  }
}
