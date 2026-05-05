import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { UpdateLocalityDto } from '../../../core/dto/locality.dto';

@Component({
  selector: 'app-admin-locality-edit-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-locality-edit-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminLocalityEditPageComponent implements OnInit {
  requestError = '';
  isLoading = true;
  isSaving = false;
  itemId: number | null = null;

  form: UpdateLocalityDto = {
    name: '',
    region: '',
    latitude: 0,
    longitude: 0,
    averageSoilFertility: 0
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
      this.router.navigate(['/admin/locality']);
      return;
    }

    this.itemId = id;
    this.loadItem(id);
  }

  loadItem(id: number): void {
    this.isLoading = true;
    this.requestError = '';

    this.adminApiService.getLocalities().subscribe({
      next: (items) => {
        const item = items.find((locality) => locality.id === id);

        if (!item) {
          this.requestError = 'Locality not found.';
          this.isLoading = false;
          this.cdr.detectChanges();
          return;
        }

        this.form = {
          name: item.name,
          region: item.region,
          latitude: item.latitude,
          longitude: item.longitude,
          averageSoilFertility: item.averageSoilFertility
        };
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load locality.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  save(): void {
    if (!this.itemId) {
      return;
    }

    if (!this.form.name.trim() || !this.form.region.trim()) {
      this.requestError = 'Name and region are required.';
      return;
    }

    if (!this.isValidLocalityPayload()) {
      return;
    }

    this.isSaving = true;
    this.requestError = '';

    this.adminApiService.updateLocality(this.itemId, {
      ...this.form,
      name: this.form.name.trim(),
      region: this.form.region.trim()
    }).subscribe({
      next: () => {
        this.isSaving = false;
        this.router.navigate(['/admin/locality']);
      },
      error: (error: HttpErrorResponse) => {
        this.isSaving = false;
        this.requestError = this.getErrorMessage(error, 'Failed to update locality.');
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/locality']);
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }

  private isValidLocalityPayload(): boolean {
    const { latitude, longitude, averageSoilFertility } = this.form;

    if (!Number.isFinite(latitude) || latitude < -90 || latitude > 90) {
      this.requestError = 'Latitude must be between -90 and 90.';
      return false;
    }

    if (!Number.isFinite(longitude) || longitude < -180 || longitude > 180) {
      this.requestError = 'Longitude must be between -180 and 180.';
      return false;
    }

    if (!Number.isFinite(averageSoilFertility) || averageSoilFertility < 0 || averageSoilFertility > 100) {
      this.requestError = 'Average soil fertility must be between 0 and 100.';
      return false;
    }

    return true;
  }
}
