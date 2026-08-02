import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { AuthSession, LoginRequest, LoginResponse } from '../models/auth.model';
import { environment } from '../../environments/environment';

const STORAGE_KEY = 'emp_admin_auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly authUrl = `${environment.apiUrl}/auth`;
  private readonly sessionSubject = new BehaviorSubject<AuthSession | null>(this.readSession());

  readonly session$ = this.sessionSubject.asObservable();

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.authUrl}/login`, credentials).pipe(
      tap((response) => {
        const session: AuthSession = {
          token: response.token,
          username: response.username,
          role: response.role,
          expiresAt: response.expiresAt
        };
        localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
        this.sessionSubject.next(session);
      })
    );
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.sessionSubject.next(null);
  }

  getToken(): string | null {
    const session = this.sessionSubject.value;
    if (!session) return null;
    if (this.isExpired(session)) {
      this.logout();
      return null;
    }
    return session.token;
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  isAdmin(): boolean {
    const session = this.sessionSubject.value;
    return !!session && !this.isExpired(session) && session.role === 'Admin';
  }

  getUsername(): string | null {
    return this.sessionSubject.value?.username ?? null;
  }

  private readSession(): AuthSession | null {
    try {
      const raw = localStorage.getItem(STORAGE_KEY);
      if (!raw) return null;
      const session = JSON.parse(raw) as AuthSession;
      if (this.isExpired(session)) {
        localStorage.removeItem(STORAGE_KEY);
        return null;
      }
      return session;
    } catch {
      localStorage.removeItem(STORAGE_KEY);
      return null;
    }
  }

  private isExpired(session: AuthSession): boolean {
    const expires = Date.parse(session.expiresAt);
    return Number.isNaN(expires) || expires <= Date.now();
  }
}
