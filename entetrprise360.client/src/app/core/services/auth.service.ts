import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, tap, catchError, of, map } from 'rxjs';
import { ApiResponse, AuthResponse, UserProfile } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject = new BehaviorSubject<UserProfile | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  private readonly TOKEN_KEY = 'e360_access_token';
  private readonly REFRESH_TOKEN_KEY = 'e360_refresh_token';
  private readonly USER_KEY = 'e360_user_profile';

  constructor(private http: HttpClient, private router: Router) {
    this.loadInitialUser();
  }

  private loadInitialUser() {
    try {
      const savedUser = localStorage.getItem(this.USER_KEY);
      const token = localStorage.getItem(this.TOKEN_KEY);
      if (savedUser && token) {
        this.currentUserSubject.next(JSON.parse(savedUser));
      }
    } catch {
      this.clearSession();
    }
  }

  public get currentUserValue(): UserProfile | null {
    return this.currentUserSubject.value;
  }

  public get token(): string | null {
    return localStorage.getItem(this.TOKEN_KEY);
  }

  public get refreshToken(): string | null {
    return localStorage.getItem(this.REFRESH_TOKEN_KEY);
  }

  public get isAuthenticated(): boolean {
    return !!this.token && !!this.currentUserValue;
  }

  public get role(): string | null {
    return this.currentUserValue?.role || null;
  }

  public get isAdmin(): boolean {
    return this.role === 'Admin';
  }

  public get isManager(): boolean {
    return this.role === 'Manager';
  }

  public get isEmployee(): boolean {
    return this.role === 'Employee';
  }

  public hasRole(roles: string[]): boolean {
    if (!this.role) return false;
    return roles.includes(this.role);
  }

  login(credentials: { email: string; password: string }): Observable<ApiResponse<AuthResponse>> {
    return this.http.post<ApiResponse<AuthResponse>>('/api/auth/login', credentials).pipe(
      tap(response => {
        if (response.success && response.data) {
          this.setSession(response.data);
        }
      })
    );
  }

  refreshSession(): Observable<boolean> {
    const token = this.refreshToken;
    if (!token) {
      this.logout();
      return of(false);
    }

    return this.http.post<ApiResponse<AuthResponse>>('/api/auth/refresh-token', { refreshToken: token }).pipe(
      map(res => {
        if (res.success && res.data) {
          this.setSession(res.data);
          return true;
        }
        this.logout();
        return false;
      }),
      catchError(() => {
        this.logout();
        return of(false);
      })
    );
  }

  logout() {
    const token = this.refreshToken;
    if (token && this.token) {
      this.http.post('/api/auth/logout', { refreshToken: token }).subscribe({
        next: () => {},
        error: () => {}
      });
    }

    this.clearSession();
    this.router.navigate(['/login']);
  }

  changePassword(data: { currentPassword: string; newPassword: string }): Observable<ApiResponse<boolean>> {
    return this.http.post<ApiResponse<boolean>>('/api/auth/change-password', data);
  }

  fetchCurrentUser(): Observable<ApiResponse<UserProfile>> {
    return this.http.get<ApiResponse<UserProfile>>('/api/auth/me').pipe(
      tap(res => {
        if (res.success && res.data) {
          this.currentUserSubject.next(res.data);
          localStorage.setItem(this.USER_KEY, JSON.stringify(res.data));
        }
      })
    );
  }

  getDashboardRoute(): string {
    switch (this.role) {
      case 'Admin':
        return '/admin/dashboard';
      case 'Manager':
        return '/manager/dashboard';
      case 'Employee':
        return '/employee/dashboard';
      default:
        return '/login';
    }
  }

  private setSession(auth: AuthResponse) {
    localStorage.setItem(this.TOKEN_KEY, auth.accessToken);
    localStorage.setItem(this.REFRESH_TOKEN_KEY, auth.refreshToken);
    localStorage.setItem(this.USER_KEY, JSON.stringify(auth.user));
    this.currentUserSubject.next(auth.user);
  }

  private clearSession() {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.REFRESH_TOKEN_KEY);
    localStorage.removeItem(this.USER_KEY);
    this.currentUserSubject.next(null);
  }
}
