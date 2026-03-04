import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CreateCultureDto } from '../../../core/dto/culture.dto';
import { CropDto } from '../../../core/dto/crop.dto';

@Component({
  selector: 'app-admin-cultureproduct-create-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-cultureproduct-create-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminCultureProductCreateViewComponent implements OnInit {
  requestError = '';
  isSaving = false;
  crops: CropDto[] = [];

  form: CreateCultureDto = {
    name: '',
    description: '',
    cropIds: []
  };

  constructor(
    private readonly adminApiService: AdminApiService,
    private readonly router: Router,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.adminApiService.getCrops().subscribe({
      next: (crops) => {
        this.crops = crops;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load crops.');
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
    if (!this.form.name.trim()) {
      this.requestError = 'Name is required.';
      return;
    }

    this.isSaving = true;
    this.requestError = '';

    this.adminApiService.createCulture({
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
        this.requestError = this.getErrorMessage(error, 'Failed to create culture product.');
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
