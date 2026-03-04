import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { UserHistoryService } from '../../core/services/user-history.service';
import { UserHistoryItemDto } from '../../core/dto/user-history.dto';

@Component({
  selector: 'app-profile-map-recommendations',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './profile-map-recommendations.component.html',
  styleUrls: ['../admin/admin-shared.css', './profile-shared.css']
})
export class ProfileMapRecommendationsComponent implements OnInit {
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
        this.items = response.items.filter((item) => (item.actionType ?? '').toLowerCase() === 'mapreport');
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading = false;
        this.requestError = this.getErrorMessage(error, 'Failed to load map recommendations.');
        this.cdr.detectChanges();
      }
    });
  }

  getStats(item: UserHistoryItemDto): { best: number; normal: number; worst: number } | null {
    const data = this.parseAdditionalData(item.additionalData);

    if (!data) {
      return null;
    }

    const best = Number(data['bestOptionsCount']);
    const normal = Number(data['normalOptionsCount']);
    const worst = Number(data['worstOptionsCount']);

    if (Number.isNaN(best) || Number.isNaN(normal) || Number.isNaN(worst)) {
      return null;
    }

    return { best, normal, worst };
  }

  getTopCrop(item: UserHistoryItemDto): string | null {
    const data = this.parseAdditionalData(item.additionalData);
    if (!data || typeof data['topCrop'] !== 'string') {
      return null;
    }

    return data['topCrop'];
  }

  private parseAdditionalData(raw: string | null): Record<string, unknown> | null {
    if (!raw) {
      return null;
    }

    try {
      const parsed = JSON.parse(raw) as Record<string, unknown>;
      return parsed && typeof parsed === 'object' ? parsed : null;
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
