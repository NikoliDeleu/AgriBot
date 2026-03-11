import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { UserHistoryService } from '../../core/services/user-history.service';
import { NotificationSubscriptionStatusDto } from '../../core/dto/user-history.dto';

@Component({
  selector: 'app-profile-options',
  imports: [CommonModule],
  templateUrl: './profile-options.component.html',
  styleUrls: ['../admin/admin-shared.css', './profile-shared.css']
})
export class ProfileOptionsComponent implements OnInit {
  isSubscribed = false;
  isLoadingSubscription = false;
  subscriptionError = '';
  subscriptionMessage = '';

  constructor(
    private readonly userHistoryService: UserHistoryService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadSubscriptionStatus();
  }

  onSubscriptionToggle(event: Event): void {
    const input = event.target as HTMLInputElement;
    const nextValue = input.checked;

    if (nextValue === this.isSubscribed) {
      return;
    }

    this.isLoadingSubscription = true;
    this.subscriptionError = '';

    const request$ = nextValue
      ? this.userHistoryService.subscribeToNotifications()
      : this.userHistoryService.unsubscribeFromNotifications();

    request$.subscribe({
      next: (response: NotificationSubscriptionStatusDto) => {
        this.isSubscribed = response.isSubscribed;
        this.subscriptionMessage = response.message;
        this.isLoadingSubscription = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoadingSubscription = false;
        this.subscriptionError = this.getErrorMessage(error, 'Failed to update subscription status.');
        this.subscriptionMessage = '';
        this.cdr.detectChanges();
      }
    });
  }

  private loadSubscriptionStatus(): void {
    this.isLoadingSubscription = true;
    this.subscriptionError = '';
    this.subscriptionMessage = '';

    this.userHistoryService.getSubscriptionStatus().subscribe({
      next: (response: NotificationSubscriptionStatusDto) => {
        this.isSubscribed = response.isSubscribed;
        this.subscriptionMessage = response.message;
        this.isLoadingSubscription = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoadingSubscription = false;
        this.subscriptionError = this.getErrorMessage(error, 'Failed to load subscription status.');
        this.cdr.detectChanges();
      }
    });
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
