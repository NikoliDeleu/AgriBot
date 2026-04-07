import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import {
  LoginRequestDto,
  LoginResponseDto,
  RegisterRequestDto,
  RegisterResponseDto,
  UserRole
} from '../dto/auth.dto';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly baseUrl = `${environment.apiUrl}/auth`;
  private readonly registrationUrl = `${environment.apiUrl}/registration`;
  private readonly tokenKey = 'agrisense_token';
  private readonly emailKey = 'agrisense_email';
  private readonly roleKey = 'agrisense_role';

  constructor(private readonly http: HttpClient) {}

  login(payload: LoginRequestDto): Observable<LoginResponseDto> {
    return this.http.post<LoginResponseDto>(`${this.baseUrl}/login`, payload).pipe(
      tap((response) => {
        this.persistSession(response.token, response.email, response.role);
      })
    );
  }

  register(payload: RegisterRequestDto): Observable<RegisterResponseDto> {
    return this.http.post<RegisterResponseDto>(`${this.registrationUrl}/register`, payload).pipe(
      tap((response) => {
        if (response.success && response.token) {
          this.persistSession(response.token, payload.email, UserRole.User);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.emailKey);
    localStorage.removeItem(this.roleKey);
  }

  isAuthenticated(): boolean {
    return !!this.getToken();
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  getUserEmail(): string | null {
    return localStorage.getItem(this.emailKey);
  }

  getUserId(): string | null {
    const payload = this.getTokenPayload();

    if (!payload) {
      return null;
    }

    const userIdClaim = payload['nameid'] ?? payload['NameIdentifier'] ?? payload['sub'];

    if (typeof userIdClaim === 'string' && userIdClaim.trim()) {
      return userIdClaim;
    }

    return null;
  }

  getRole(): UserRole | null {
    const roleValue = localStorage.getItem(this.roleKey);

    if (roleValue === null) {
      return null;
    }

    return this.normalizeRole(roleValue);
  }

  private normalizeRole(role: unknown): UserRole | null {
    if (role === UserRole.User || role === UserRole.Admin) {
      return role;
    }

    if (typeof role === 'string') {
      const normalized = role.trim().toLowerCase();

      if (normalized === 'admin') {
        return UserRole.Admin;
      }

      if (normalized === 'user') {
        return UserRole.User;
      }
    }

    const parsedRole = Number(role);

    if (parsedRole === UserRole.User || parsedRole === UserRole.Admin) {
      return parsedRole as UserRole;
    }

    return null;
  }

  isAdmin(): boolean {
    return this.getRole() === UserRole.Admin;
  }

  isAdminAuthenticated(): boolean {
    return this.isAuthenticated() && this.isAdmin();
  }

  private persistSession(token: string, email: string, role: unknown): void {
    const normalizedRole = this.resolveRole(token, role);

    localStorage.setItem(this.tokenKey, token);
    localStorage.setItem(this.emailKey, email);
    localStorage.setItem(this.roleKey, String(normalizedRole ?? role));
  }

  private resolveRole(token: string, roleFromResponse: unknown): UserRole | null {
    const tokenRole = this.extractRoleFromToken(token);

    if (tokenRole !== null) {
      return tokenRole;
    }

    return this.normalizeRole(roleFromResponse);
  }

  private extractRoleFromToken(token: string): UserRole | null {
    const payload = this.parseTokenPayload(token);

    if (!payload) {
      return null;
    }

    const roleClaims = [
      payload['role'],
      payload['roles'],
      payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']
    ];

    for (const claim of roleClaims) {
      const normalized = this.normalizeRole(claim);
      if (normalized !== null) {
        return normalized;
      }

      if (Array.isArray(claim)) {
        for (const item of claim) {
          const normalizedArrayRole = this.normalizeRole(item);
          if (normalizedArrayRole !== null) {
            return normalizedArrayRole;
          }
        }
      }
    }

    return null;
  }

  private getTokenPayload(): Record<string, unknown> | null {
    const token = this.getToken();

    if (!token) {
      return null;
    }

    return this.parseTokenPayload(token);
  }

  private parseTokenPayload(token: string): Record<string, unknown> | null {
    if (!token) {
      return null;
    }

    const parts = token.split('.');
    if (parts.length < 2) {
      return null;
    }

    try {
      const payload = parts[1].replace(/-/g, '+').replace(/_/g, '/');
      const paddedPayload = payload.padEnd(Math.ceil(payload.length / 4) * 4, '=');
      const decoded = atob(paddedPayload);
      const parsed = JSON.parse(decoded) as Record<string, unknown>;
      return parsed && typeof parsed === 'object' ? parsed : null;
    } catch {
      return null;
    }
  }
}
