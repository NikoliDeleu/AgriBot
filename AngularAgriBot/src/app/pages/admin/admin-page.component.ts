import { ChangeDetectorRef, Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { UserRole } from '../../core/dto/auth.dto';

@Component({
  selector: 'app-admin-page',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './admin-page.component.html',
  styleUrls: ['./admin-page.component.css', './admin-shared.css']
})
export class AdminPageComponent {
  loginEmail = 'admin@agrisense.com';
  loginPassword = 'Admin123!';
  loginError = '';
  isAuthenticated = false;

  isLoading = false;

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef
  ) {
    this.isAuthenticated = this.authService.isAdminAuthenticated();
  }

  login(): void {
    if (!this.loginEmail.trim() || !this.loginPassword.trim()) {
      this.loginError = 'Enter email and password.';
      return;
    }

    this.isLoading = true;
    this.loginError = '';
    this.authService.login({ email: this.loginEmail.trim(), password: this.loginPassword.trim() }).subscribe({
      next: (response) => {
        this.isLoading = false;

        const hasValidAuthPayload = !!response && !!response.token && response.role !== undefined && response.role !== null;
        const isAdminRole = this.normalizeRole(response.role) === UserRole.Admin;

        if (!hasValidAuthPayload || !isAdminRole) {
          this.authService.logout();
          this.isAuthenticated = false;
          this.loginError = 'Something went wrong. Check your credentials.';
          this.cdr.detectChanges();
          return;
        }

        this.isAuthenticated = true;
        this.loginError = '';
        this.cdr.detectChanges();
        this.router.navigate(['/admin/cultureproduct'], { replaceUrl: true });
      },
      error: () => {
        this.isLoading = false;
        this.isAuthenticated = false;
        this.loginError = 'Something went wrong. Check your credentials.';
        this.cdr.detectChanges();
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.isAuthenticated = false;
    this.cdr.detectChanges();
    this.router.navigate(['/admin']);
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
}
