import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { LocalityDto } from '../../../core/dto/locality.dto';
import { AdminEditButtonComponent } from '../components/edit-button/admin-edit-button.component';
import { AdminDeleteButtonComponent } from '../components/delete-button/admin-delete-button.component';

@Component({
  selector: 'app-admin-locality-list-page',
  standalone: true,
  imports: [CommonModule, AdminEditButtonComponent, AdminDeleteButtonComponent],
  templateUrl: './admin-locality-list-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminLocalityListPageComponent implements OnInit {
  items: LocalityDto[] = [];
  isLoading = false;
  requestError = '';

  constructor(
    private readonly adminApiService: AdminApiService,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading = true;
    this.requestError = '';

    this.adminApiService.getLocalities().subscribe({
      next: (items) => {
        this.items = items;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load localities.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  openCreate(): void {
    this.router.navigate(['/admin/locality/create']);
  }

  openEdit(id: number): void {
    this.router.navigate(['/admin/locality/edit', id]);
  }

  deleteItem(id: number): void {
    this.adminApiService.deleteLocality(id).subscribe({
      next: () => this.loadData(),
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to delete locality.');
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
