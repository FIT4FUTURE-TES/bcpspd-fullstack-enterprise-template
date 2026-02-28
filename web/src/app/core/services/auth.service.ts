import { computed, inject, Injectable, signal, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Router } from '@angular/router';
import { BehaviorSubject, catchError, map, Observable, throwError } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

// --- Interfaces -----------------------------------------------------------------------

interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresInSeconds: number;
  user: UserProfile;
}

interface MfaChallenge {
  mfaRequired: true;
  mfaToken: string;
}

type LoginResponse = AuthResponse | MfaChallenge;

export interface UserProfile {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
}

// --- Service --------------------------------------------------------------------------

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http       = inject(HttpClient);
  private router     = inject(Router);
  private platformId = inject(PLATFORM_ID);
  private isBrowser  = isPlatformBrowser(this.platformId);

  private readonly apiUrl = `${environment.apiUrl}/auth`;

  // Private signals for state
  private readonly _accessToken   = signal<string | null>(null);
  private readonly _refreshToken  = signal<string | null>(null);
  private readonly _userProfile   = signal<UserProfile | null>(null);
  private readonly _authIsLoading = signal(false);
  private readonly _authError     = signal<string | null>(null);
  private readonly _mfaRequired   = signal(false);
  private readonly _mfaToken      = signal<string | null>(null);

  // Public read-only signals
  public readonly isAuthenticated = computed(() => !!this._accessToken());
  public readonly user            = this._userProfile.asReadonly();
  public readonly authIsLoading   = this._authIsLoading.asReadonly();
  public readonly authError       = this._authError.asReadonly();
  public readonly userRole        = computed(() => this._userProfile()?.role);
  public readonly mfaRequired     = this._mfaRequired.asReadonly();

  // Token refresh stampede prevention
  private isRefreshing = false;
  private refreshTokenSubject = new BehaviorSubject<string | null>(null);

  constructor() {
    this.restoreSession();
  }

  // -------------------------------------------------------------------------
  // Public methods
  // -------------------------------------------------------------------------

  public login(credentials: { email: string; password: string }): Observable<LoginResponse> {
    this._authIsLoading.set(true);
    this._authError.set(null);
    this._mfaRequired.set(false);
    this._mfaToken.set(null);

    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, credentials).pipe(
      map(response => {
        if ('mfaRequired' in response && response.mfaRequired) {
          // Password accepted — MFA code required next
          this._mfaToken.set(response.mfaToken);
          this._mfaRequired.set(true);
          this._authIsLoading.set(false);
        } else {
          this.setSession(
            (response as AuthResponse).accessToken,
            (response as AuthResponse).refreshToken,
            (response as AuthResponse).user
          );
        }
        return response;
      }),
      catchError(err => {
        const message = err.error?.message ?? 'Login failed. Please check your credentials.';
        this._authError.set(message);
        this._authIsLoading.set(false);
        return throwError(() => err);
      })
    );
  }

  public verifyMfa(code: string): Observable<AuthResponse> {
    this._authIsLoading.set(true);
    this._authError.set(null);

    return this.http.post<AuthResponse>(`${this.apiUrl}/mfa/verify`, {
      mfaToken: this._mfaToken(),
      code
    }).pipe(
      map(response => {
        this._mfaRequired.set(false);
        this._mfaToken.set(null);
        this.setSession(response.accessToken, response.refreshToken, response.user);
        return response;
      }),
      catchError(err => {
        const message = err.error?.message ?? 'Invalid code. Please try again.';
        this._authError.set(message);
        this._authIsLoading.set(false);
        return throwError(() => err);
      })
    );
  }

  public refreshToken(token: string): Observable<string> {
    if (this.isRefreshing) {
      return this.refreshTokenSubject.pipe(map(t => t!));
    }

    this.isRefreshing = true;
    this.refreshTokenSubject.next(null);

    return this.http.post<AuthResponse>(`${this.apiUrl}/refresh`, { refreshToken: token }).pipe(
      map(response => {
        this.isRefreshing = false;
        this.setSession(response.accessToken, response.refreshToken, response.user);
        this.refreshTokenSubject.next(response.accessToken);
        return response.accessToken;
      }),
      catchError(err => {
        this.isRefreshing = false;
        this.logout();
        return throwError(() => err);
      })
    );
  }

  public logout(): void {
    const refreshToken = this._refreshToken();
    if (refreshToken) {
      this.http.post(`${this.apiUrl}/logout`, { refreshToken }).subscribe();
    }
    this.clearSession();
    this.router.navigate(['/login']);
  }

  public getAccessToken(): string | null  { return this._accessToken(); }
  public getRefreshToken(): string | null { return this._refreshToken(); }

  // -------------------------------------------------------------------------
  // Private helpers
  // -------------------------------------------------------------------------

  private setSession(accessToken: string, refreshToken: string, user: UserProfile): void {
    if (this.isBrowser) {
      sessionStorage.setItem('access_token',  accessToken);
      sessionStorage.setItem('refresh_token', refreshToken);
      sessionStorage.setItem('user_profile',  JSON.stringify(user));
    }
    this._accessToken.set(accessToken);
    this._refreshToken.set(refreshToken);
    this._userProfile.set(user);
    this._authIsLoading.set(false);
  }

  private clearSession(): void {
    if (this.isBrowser) {
      sessionStorage.removeItem('access_token');
      sessionStorage.removeItem('refresh_token');
      sessionStorage.removeItem('user_profile');
    }
    this._accessToken.set(null);
    this._refreshToken.set(null);
    this._userProfile.set(null);
  }

  private restoreSession(): void {
    if (!this.isBrowser) return;
    const token   = sessionStorage.getItem('access_token');
    const refresh = sessionStorage.getItem('refresh_token');
    const user    = sessionStorage.getItem('user_profile');
    if (token && user) {
      this._accessToken.set(token);
      this._userProfile.set(JSON.parse(user));
      if (refresh) this._refreshToken.set(refresh);
    }
  }
}

