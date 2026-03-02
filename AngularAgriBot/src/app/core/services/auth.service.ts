import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { LoginRequestDto, LoginResponseDto, UserRole } from '../dto/auth.dto';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly baseUrl = `${environment.apiUrl}/auth`;
  private readonly tokenKey = 'agrisense_token';
  private readonly emailKey = 'agrisense_email';
  private readonly roleKey = 'agrisense_role';

  constructor(private readonly http: HttpClient) {}

  login(payload: LoginRequestDto): Observable<LoginResponseDto> {
    return this.http.post<LoginResponseDto>(`${this.baseUrl}/login`, payload).pipe(
      tap((response) => {
        const normalizedRole = this.normalizeRole(response.role);

        localStorage.setItem(this.tokenKey, response.token);
        localStorage.setItem(this.emailKey, response.email);
        localStorage.setItem(this.roleKey, String(normalizedRole ?? response.role));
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
}
