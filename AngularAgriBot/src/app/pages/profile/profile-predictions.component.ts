import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { UserHistoryService } from '../../core/services/user-history.service';
import { UserHistoryItemDto } from '../../core/dto/user-history.dto';

@Component({
  selector: 'app-profile-predictions',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './profile-predictions.component.html',
  styleUrls: ['../admin/admin-shared.css', './profile-shared.css']
})
export class ProfilePredictionsComponent implements OnInit {
  items: UserHistoryItemDto[] = [];
  isLoading = false;
  requestError = '';
  pageNumber = 1;
  readonly pageSize = 20;
  totalCount = 0;

  constructor(
    private readonly userHistoryService: UserHistoryService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadPage();
  }

  previousPage(): void {
    if (this.pageNumber <= 1 || this.isLoading) {
      return;
    }

    this.pageNumber -= 1;
    this.loadPage();
  }

  nextPage(): void {
    if (!this.canGoNext() || this.isLoading) {
      return;
    }

    this.pageNumber += 1;
    this.loadPage();
  }

  canGoNext(): boolean {
    return this.pageNumber * this.pageSize < this.totalCount;
  }

  private loadPage(): void {
    this.isLoading = true;
    this.requestError = '';
    this.userHistoryService.getMyHistory(this.pageNumber, this.pageSize).subscribe({
      next: (response) => {
        this.totalCount = response.totalCount;
        this.items = response.items.filter((item) => (item.actionType ?? '').toLowerCase() === 'yieldprediction');
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading = false;
        this.requestError = this.getErrorMessage(error, 'Failed to load predictions.');
        this.cdr.detectChanges();
      }
    });
  }

  getConfidence(item: UserHistoryItemDto): number | null {
    if (!item.additionalData) {
      return null;
    }

    try {
      const parsed = JSON.parse(item.additionalData) as Record<string, unknown>;
      const confidence = Number(parsed['confidence']);
      return Number.isNaN(confidence) ? null : confidence;
    } catch {
      return null;
    }
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
