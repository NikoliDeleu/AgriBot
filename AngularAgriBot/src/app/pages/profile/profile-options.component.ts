import { ChangeDetectionStrategy, ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { UserHistoryService } from '../../core/services/user-history.service';
import {
  CurrentUserInfoDto,
  UserProfileUpdateResponseDto,
  UserProfileUpdateDto
} from '../../core/dto/user-history.dto';

@Component({
  selector: 'app-profile-options',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './profile-options.component.html',
  styleUrls: ['../admin/admin-shared.css', './profile-shared.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProfileOptionsComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly userHistoryService = inject(UserHistoryService);
  private readonly cdr = inject(ChangeDetectorRef);

  isLoadingSubscription = false;
  subscriptionError = '';
  subscriptionMessage = '';
  showTelegramInstruction = false;

  readonly form = this.fb.nonNullable.group({
    isSubscribedToNotifications: false,
    telegramHandle: ''
  });

  ngOnInit(): void {
    this.loadSubscriptionStatus();
  }

  saveSettings(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formValue = this.form.getRawValue();
    const normalizedHandle = this.normalizeTelegramHandle(formValue.telegramHandle);
    const payload: UserProfileUpdateDto = {
      telegramHandle: normalizedHandle,
      isSubscribedToNotifications: formValue.isSubscribedToNotifications
    };

    this.isLoadingSubscription = true;
    this.subscriptionError = '';
    this.subscriptionMessage = '';
    this.showTelegramInstruction = false;

    this.userHistoryService.updateCurrentUserInfo(payload)
      .subscribe({
        next: (response: UserProfileUpdateResponseDto) => {
          const responseHandle = this.normalizeTelegramHandle(response.telegramHandle ?? normalizedHandle);

          this.form.patchValue({
            isSubscribedToNotifications: response.isSubscribedToNotifications,
            telegramHandle: responseHandle ?? ''
          }, { emitEvent: false });

          this.subscriptionMessage = response.message || 'Settings saved.';
          this.showTelegramInstruction = response.isSubscribedToNotifications && !!responseHandle;
          this.isLoadingSubscription = false;
          this.cdr.detectChanges();
        },
        error: (error: HttpErrorResponse) => {
          this.isLoadingSubscription = false;
          this.subscriptionError = this.getErrorMessage(error, 'Failed to save Telegram settings.');
          this.subscriptionMessage = '';
          this.showTelegramInstruction = false;
          this.cdr.detectChanges();
        }
      });
  }

  private loadSubscriptionStatus(): void {
    this.isLoadingSubscription = true;
    this.subscriptionError = '';
    this.subscriptionMessage = '';

    this.userHistoryService.getCurrentUserInfo().subscribe({
      next: (userInfo: CurrentUserInfoDto) => {
        const normalizedHandle = this.normalizeTelegramHandle(userInfo.telegramHandle ?? null);
        const isSubscribed = !!userInfo.isSubscribedToNotifications;

        this.form.patchValue({
          isSubscribedToNotifications: isSubscribed,
          telegramHandle: normalizedHandle ?? ''
        }, { emitEvent: false });

        this.subscriptionMessage = '';
        this.showTelegramInstruction = isSubscribed && !!normalizedHandle;
        this.isLoadingSubscription = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoadingSubscription = false;
        this.subscriptionError = this.getErrorMessage(error, 'Failed to load profile notification settings.');
        this.subscriptionMessage = '';
        this.showTelegramInstruction = false;
        this.cdr.detectChanges();
      }
    });
  }

  private normalizeTelegramHandle(rawValue: string | null | undefined): string | null {
    if (!rawValue) {
      return null;
    }

    const trimmed = rawValue.trim();
    if (!trimmed) {
      return null;
    }

    return trimmed.startsWith('@') ? trimmed : `@${trimmed}`;
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
