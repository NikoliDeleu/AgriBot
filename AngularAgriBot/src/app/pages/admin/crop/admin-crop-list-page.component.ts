import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CropDto } from '../../../core/dto/crop.dto';
import { CultureDto } from '../../../core/dto/culture.dto';
import { AdminEditButtonComponent } from '../components/edit-button/admin-edit-button.component';
import { AdminDeleteButtonComponent } from '../components/delete-button/admin-delete-button.component';
import { forkJoin } from 'rxjs';

@Component({
  selector: 'app-admin-crop-list-page',
  standalone: true,
  imports: [CommonModule, AdminEditButtonComponent, AdminDeleteButtonComponent],
  templateUrl: './admin-crop-list-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminCropListPageComponent implements OnInit {
  crops: CropDto[] = [];
  cultures: CultureDto[] = [];
  isLoading = false;
  requestError = '';

  constructor(
    private readonly adminApiService: AdminApiService,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCrops();
  }

  loadCrops(): void {
    this.isLoading = true;
    this.requestError = '';

    forkJoin({
      crops: this.adminApiService.getCrops(),
      cultures: this.adminApiService.getCultures()
    }).subscribe({
      next: ({ crops, cultures }) => {
        this.crops = crops;
        this.cultures = cultures;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load crops.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  openCreate(): void {
    this.router.navigate(['/admin/crop/create']);
  }

  openEdit(id: number): void {
    this.router.navigate(['/admin/crop/edit', id]);
  }

  deleteCrop(id: number): void {
    this.adminApiService.deleteCrop(id).subscribe({
      next: () => this.loadCrops(),
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to delete crop.');
      }
    });
  }

  getSoilTypeLabel(soilType: number): string {
    switch (soilType) {
      case 1:
        return 'Chernozem';
      case 2:
        return 'Sandy';
      case 3:
        return 'Clay';
      case 4:
        return 'Loamy';
      default:
        return 'Unknown';
    }
  }

  getCultureNamesForCrop(cropId: number): string {
    const names = this.cultures
      .filter((culture) => culture.cropIds.includes(cropId))
      .map((culture) => culture.name);

    return names.length ? names.join(', ') : 'Not linked';
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
