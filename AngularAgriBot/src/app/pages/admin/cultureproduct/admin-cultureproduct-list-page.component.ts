import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CultureDto } from '../../../core/dto/culture.dto';
import { CropDto } from '../../../core/dto/crop.dto';
import { AdminEditButtonComponent } from '../components/edit-button/admin-edit-button.component';
import { AdminDeleteButtonComponent } from '../components/delete-button/admin-delete-button.component';

@Component({
  selector: 'app-admin-cultureproduct-list-page',
  standalone: true,
  imports: [CommonModule, AdminEditButtonComponent, AdminDeleteButtonComponent],
  templateUrl: './admin-cultureproduct-list-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminCultureProductListPageComponent implements OnInit {
  items: CultureDto[] = [];
  crops: CropDto[] = [];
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

    this.adminApiService.getCultures().subscribe({
      next: (cultures) => {
        this.items = cultures;
        this.adminApiService.getCrops().subscribe({
          next: (crops) => {
            this.crops = crops;
            this.isLoading = false;
            this.cdr.detectChanges();
          },
          error: (error: HttpErrorResponse) => {
            this.requestError = this.getErrorMessage(error, 'Failed to load crops.');
            this.isLoading = false;
            this.cdr.detectChanges();
          }
        });
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load culture products.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  openCreate(): void {
    this.router.navigate(['/admin/cultureproduct/create']);
  }

  openEdit(id: number): void {
    this.router.navigate(['/admin/cultureproduct/edit', id]);
  }

  deleteItem(id: number): void {
    this.adminApiService.deleteCulture(id).subscribe({
      next: () => this.loadData(),
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to delete culture product.');
      }
    });
  }

  getCropNamesByIds(cropIds: number[]): string {
    if (!cropIds.length) {
      return 'Not selected';
    }

    const names = cropIds
      .map((cropId) => this.crops.find((crop) => crop.id === cropId)?.name ?? `#${cropId}`)
      .join(', ');

    return names || 'Not selected';
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
