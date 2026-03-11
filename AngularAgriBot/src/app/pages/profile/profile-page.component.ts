import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { UserHistoryService } from '../../core/services/user-history.service';
import { CurrentUserInfoDto } from '../../core/dto/user-history.dto';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-profile-page',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './profile-page.component.html',
  styleUrls: ['../admin/admin-page.component.css', '../admin/admin-shared.css', './profile-shared.css']
})
export class ProfilePageComponent implements OnInit {
  userInfo: CurrentUserInfoDto | null = null;
  isLoadingUserInfo = false;
  userInfoError = '';

  constructor(
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly userHistoryService: UserHistoryService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.isLoadingUserInfo = true;
    this.userHistoryService.getCurrentUserInfo().subscribe({
      next: (info) => {
        this.userInfo = info;
        this.isLoadingUserInfo = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoadingUserInfo = false;
        this.userInfoError = this.getErrorMessage(error, 'Failed to load user info.');
        this.cdr.detectChanges();
      }
    });
  }

  signOut(): void {
    this.authService.logout();
    this.router.navigate(['/auth']);
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
