import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, firstValueFrom, map, of, tap } from 'rxjs';
import { AuthSession, LoginRequest, LoginResponse, MeResponse } from '../models/auth.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly authUrl = `${environment.apiUrl}/auth`;
  private readonly sessionSubject = new BehaviorSubject<AuthSession | null>(null);

  readonly session$ = this.sessionSubject.asObservable();

  /** Restore session from the HttpOnly cookie on app startup. */
  loadSession(): Promise<void> {
    return firstValueFrom(
      this.http.get<MeResponse>(`${this.authUrl}/me`).pipe(
        map((response) => {
          this.sessionSubject.next({
            username: response.username,
            role: response.role
          });
        }),
        catchError(() => {
          this.sessionSubject.next(null);
          return of(undefined);
        })
      )
    ).then(() => undefined);
  }

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.authUrl}/login`, credentials).pipe(
      tap((response) => {
        this.sessionSubject.next({
          username: response.username,
          role: response.role
        });
      })
    );
  }

  logout(): void {
    this.http.post(`${this.authUrl}/logout`, {}).subscribe({
      next: () => this.sessionSubject.next(null),
      error: () => this.sessionSubject.next(null)
    });
  }

  isLoggedIn(): boolean {
    return this.sessionSubject.value !== null;
  }

  isAdmin(): boolean {
    const session = this.sessionSubject.value;
    return !!session && session.role === 'Admin';
  }

  getUsername(): string | null {
    return this.sessionSubject.value?.username ?? null;
  }
}
