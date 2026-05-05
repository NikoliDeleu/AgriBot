import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { UpdateCropDto } from '../../../core/dto/crop.dto';
import { CultureDto } from '../../../core/dto/culture.dto';
import { catchError, forkJoin, map, of, switchMap } from 'rxjs';

@Component({
  selector: 'app-admin-crop-edit-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-crop-edit-page.component.html',
  styleUrls: ['../admin-shared.css']
})
export class AdminCropEditPageComponent implements OnInit {
  requestError = '';
  isLoading = true;
  isSaving = false;
  cropId: number | null = null;
  cultures: CultureDto[] = [];
  selectedCultureIds: number[] = [];
  assignedCultureIds: number[] = [];
  selectedCultureId: number | null = null;
  removeCultureId: number | null = null;

  form: UpdateCropDto = {
    name: '',
    optimalSoilType: 1,
    minTemperature: 0,
    maxTemperature: 0,
    avgYieldPerHa: 0,
    seedPricePerHectareMdl: 0,
    productPricePerTonMdl: 0,
    likeabilityModifier: 0,
    suitableSeasonId: 0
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
      this.router.navigate(['/admin/crop']);
      return;
    }

    this.cropId = id;
    this.loadCrop(id);
  }

  loadCrop(id: number): void {
    this.isLoading = true;
    this.requestError = '';

    forkJoin({
      crop: this.adminApiService.getCropById(id),
      cultures: this.adminApiService.getCultures()
    }).subscribe({
      next: ({ crop, cultures }) => {
        this.form = {
          name: crop.name,
          optimalSoilType: crop.optimalSoilType,
          minTemperature: crop.minTemperature,
          maxTemperature: crop.maxTemperature,
          avgYieldPerHa: crop.avgYieldPerHa,
          seedPricePerHectareMdl: crop.seedPricePerHectareMdl,
          productPricePerTonMdl: crop.productPricePerTonMdl,
          likeabilityModifier: crop.likeabilityModifier,
          suitableSeasonId: crop.suitableSeasonId
        };
        this.cultures = cultures;
        this.assignedCultureIds = cultures.filter((culture) => culture.cropIds.includes(id)).map((culture) => culture.id);
        this.selectedCultureIds = [...this.assignedCultureIds];
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.requestError = this.getErrorMessage(error, 'Failed to load crop.');
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  addSelectedCulture(): void {
    if (this.selectedCultureId === null || this.selectedCultureIds.includes(this.selectedCultureId)) {
      return;
    }

    this.selectedCultureIds.push(this.selectedCultureId);
    this.selectedCultureId = null;
  }

  removeSelectedCulture(cultureId: number): void {
    this.selectedCultureIds = this.selectedCultureIds.filter((id) => id !== cultureId);
  }

  removeSelectedCultureByDropdown(): void {
    if (this.removeCultureId === null) {
      return;
    }

    this.selectedCultureIds = this.selectedCultureIds.filter((id) => id !== this.removeCultureId);
    this.removeCultureId = null;
  }

  getAvailableCulturesToAdd(): CultureDto[] {
    return this.cultures.filter((culture) => !this.selectedCultureIds.includes(culture.id));
  }

  getSelectedCultures(): CultureDto[] {
    return this.cultures.filter((culture) => this.selectedCultureIds.includes(culture.id));
  }

  getCultureName(cultureId: number): string {
    return this.cultures.find((culture) => culture.id === cultureId)?.name ?? `#${cultureId}`;
  }

  save(): void {
    if (!this.cropId) {
      return;
    }

    if (!this.form.name.trim()) {
      this.requestError = 'Name is required.';
      return;
    }

    if (!this.isValidCropPayload()) {
      return;
    }

    this.isSaving = true;
    this.requestError = '';

    const cropId = this.cropId;
    const cultureIdsToAssign = this.selectedCultureIds.filter((cultureId) => !this.assignedCultureIds.includes(cultureId));
    const cultureIdsToRemove = this.assignedCultureIds.filter((cultureId) => !this.selectedCultureIds.includes(cultureId));

    this.adminApiService.updateCrop(cropId, { ...this.form, name: this.form.name.trim() })
      .pipe(
        switchMap(() => {
          if (!cultureIdsToAssign.length && !cultureIdsToRemove.length) {
            return of(void 0);
          }

          const assignRequests = cultureIdsToAssign.map((cultureId) =>
            this.adminApiService.assignCultureToCrop(cropId, cultureId).pipe(catchError(() => of(void 0)))
          );
          const removeRequests = cultureIdsToRemove.map((cultureId) =>
            this.adminApiService.removeCultureFromCrop(cropId, cultureId).pipe(catchError(() => of(void 0)))
          );

          return forkJoin([...assignRequests, ...removeRequests]).pipe(map(() => void 0));
        })
      )
      .subscribe({
        next: () => {
          this.isSaving = false;
          this.router.navigate(['/admin/crop']);
        },
        error: (error: HttpErrorResponse) => {
          this.isSaving = false;
          this.requestError = this.getErrorMessage(error, 'Failed to update crop.');
        }
      });
  }

  cancel(): void {
    this.router.navigate(['/admin/crop']);
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }

  private isValidCropPayload(): boolean {
    const {
      minTemperature,
      maxTemperature,
      avgYieldPerHa,
      seedPricePerHectareMdl,
      productPricePerTonMdl,
      likeabilityModifier,
      suitableSeasonId
    } = this.form;

    if (!Number.isFinite(minTemperature) || !Number.isFinite(maxTemperature) || minTemperature > maxTemperature) {
      this.requestError = 'Temperature range is invalid.';
      return false;
    }

    if (!Number.isFinite(avgYieldPerHa) || avgYieldPerHa < 0) {
      this.requestError = 'Average yield must be greater than or equal to 0.';
      return false;
    }

    if (!Number.isFinite(seedPricePerHectareMdl) || seedPricePerHectareMdl < 0) {
      this.requestError = 'Seed price must be greater than or equal to 0.';
      return false;
    }

    if (!Number.isFinite(productPricePerTonMdl) || productPricePerTonMdl < 0) {
      this.requestError = 'Product price must be greater than or equal to 0.';
      return false;
    }

    if (!Number.isFinite(likeabilityModifier) || likeabilityModifier < 0 || likeabilityModifier > 100) {
      this.requestError = 'Likeability modifier must be between 0 and 100.';
      return false;
    }

    if (!Number.isInteger(suitableSeasonId) || suitableSeasonId < 0) {
      this.requestError = 'Suitable season ID is invalid.';
      return false;
    }

    return true;
  }
}
