import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CropDto } from '../../../core/dto/crop.dto';
import { UpdateCultureDto } from '../../../core/dto/culture.dto';

@Component({
  selector: 'app-admin-cultureproduct-edit-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-cultureproduct-edit-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminCultureProductEditPageComponent implements OnInit {
  requestError = '';
  isLoading = true;
  isSaving = false;
  itemId: number | null = null;
  crops: CropDto[] = [];

  form: UpdateCultureDto = {
    name: '',
    description: '',
    cropIds: []
  };

  constructor(
    private readonly adminApiService: AdminApiService,
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.router.navigate(['/admin/cultureproduct']);
      return;
    }

    this.itemId = id;
    this.loadEditData(id);
  }

  loadEditData(id: number): void {
    this.isLoading = true;
    this.requestError = '';

    this.adminApiService.getCrops().subscribe({
      next: (crops) => {
        this.crops = crops;
        this.adminApiService.getCultureById(id).subscribe({
          next: (item) => {
            this.form = {
              name: item.name,
              description: item.description ?? '',
              cropIds: [...item.cropIds]
            };
            this.isLoading = false;
            this.cdr.detectChanges();
          },
          error: (error: HttpErrorResponse) => {
            this.requestError = this.getErrorMessage(error, 'Failed to load culture product.');
            this.isLoading = false;
            this.cdr.detectChanges();
          }
        });
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load crops.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  toggleCrop(cropId: number, checked: boolean): void {
    if (checked && !this.form.cropIds.includes(cropId)) {
      this.form.cropIds.push(cropId);
      return;
    }

    if (!checked) {
      this.form.cropIds = this.form.cropIds.filter((id) => id !== cropId);
    }
  }

  save(): void {
    if (!this.itemId) {
      return;
    }

    if (!this.form.name.trim()) {
      this.requestError = 'Name is required.';
      return;
    }

    this.isSaving = true;
    this.requestError = '';

    this.adminApiService.updateCulture(this.itemId, {
      ...this.form,
      name: this.form.name.trim(),
      description: this.form.description?.trim() ? this.form.description.trim() : undefined,
      cropIds: [...this.form.cropIds]
    }).subscribe({
      next: () => {
        this.isSaving = false;
        this.router.navigate(['/admin/cultureproduct']);
      },
      error: (error: HttpErrorResponse) => {
        this.isSaving = false;
        this.requestError = this.getErrorMessage(error, 'Failed to update culture product.');
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/cultureproduct']);
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }
}
