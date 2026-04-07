import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { AlertDto } from '../../core/dto/alerts.dto';
import { AlertsApiService } from '../../core/services/alerts-api.service';

@Component({
  selector: 'app-alerts-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './alerts-page.component.html',
  styleUrls: ['../admin/admin-shared.css', './alerts-page.component.css']
})
export class AlertsPageComponent implements OnInit {
  alerts: AlertDto[] = [];
  isLoading = false;
  requestError = '';
  processingAlertIds = new Set<number>();

  constructor(
    private readonly alertsApiService: AlertsApiService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadAlerts();
  }

  markAsRead(alertId: number): void {
    if (this.processingAlertIds.has(alertId)) {
      return;
    }

    this.processingAlertIds.add(alertId);
    this.alertsApiService.markAsRead(alertId).subscribe({
      next: () => {
        this.alerts = this.alerts.map((item) =>
          item.id === alertId ? { ...item, isRead: true } : item
        );
        this.processingAlertIds.delete(alertId);
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.processingAlertIds.delete(alertId);
        this.requestError = this.getErrorMessage(error, 'Failed to mark alert as read.');
        this.cdr.detectChanges();
      }
    });
  }

  isProcessing(alertId: number): boolean {
    return this.processingAlertIds.has(alertId);
  }

  private loadAlerts(): void {
    this.isLoading = true;
    this.requestError = '';

    this.alertsApiService.getUserAlerts().subscribe({
      next: (response: AlertDto[]) => {
        this.alerts = this.sortAlertsByDate(response ?? []);
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading = false;
        this.requestError = this.getErrorMessage(error, 'Failed to load notifications.');
        this.cdr.detectChanges();
      }
    });
  }

  private sortAlertsByDate(items: AlertDto[]): AlertDto[] {
    return [...items].sort(
      (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
    );
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}