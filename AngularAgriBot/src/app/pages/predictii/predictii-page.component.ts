import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { forkJoin } from 'rxjs';
import { CropDto, SoilType } from '../../core/dto/crop.dto';
import { LocalityDto } from '../../core/dto/locality.dto';
import { SeasonDto } from '../../core/dto/season.dto';
import { YieldPredictionResponseDto } from '../../core/dto/yield-prediction.dto';
import { YieldPredictionApiService } from '../../core/services/yield-prediction-api.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-predictii-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './predictii-page.component.html',
  styleUrls: ['./predictii-page.component.css']
})
export class PredictiiPageComponent implements OnInit {
  crops: CropDto[] = [];
  localities: LocalityDto[] = [];
  seasons: SeasonDto[] = [];

  cropId: number | null = null;
  localityId: number | null = null;
  seasonId: number | null = null;
  soilTypeId: SoilType = SoilType.Chernozem;
  seededAreaHectares = 1;

  isLoadingOptions = false;
  isPredicting = false;
  requestError = '';
  result: YieldPredictionResponseDto | null = null;

  readonly soilOptions: Array<{ id: SoilType; label: string }> = [
    { id: SoilType.Chernozem, label: 'Chernozem' },
    { id: SoilType.Sandy, label: 'Sandy' },
    { id: SoilType.Clay, label: 'Clay' },
    { id: SoilType.Loamy, label: 'Loamy' }
  ];

  constructor(
    private readonly yieldPredictionApiService: YieldPredictionApiService,
    private readonly authService: AuthService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadSelectOptions();
  }

  predict(): void {
    if (!this.cropId || !this.localityId || this.seasonId === null || this.seasonId === undefined || this.seededAreaHectares <= 0) {
      this.requestError = 'Please select all options and set area greater than 0.';
      return;
    }

    this.isPredicting = true;
    this.requestError = '';
    this.result = null;

    this.yieldPredictionApiService.predict({
      userId: this.authService.getUserId() ?? undefined,
      cropId: this.cropId,
      localityId: this.localityId,
      seasonId: this.seasonId,
      soilTypeId: this.soilTypeId,
      seededAreaHectares: this.seededAreaHectares
    }).subscribe({
      next: (result) => {
        this.result = result;
        this.isPredicting = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isPredicting = false;
        this.requestError = this.getErrorMessage(error, 'Failed to predict yield.');
        this.cdr.detectChanges();
      }
    });
  }

  getApproximateYieldPerHa(): number | null {
    if (!this.result || this.result.seededAreaHectares <= 0) {
      return null;
    }

    return this.result.estimatedYieldTons / this.result.seededAreaHectares;
  }

  private loadSelectOptions(): void {
    this.isLoadingOptions = true;
    this.requestError = '';

    forkJoin({
      crops: this.yieldPredictionApiService.getCrops(),
      localities: this.yieldPredictionApiService.getLocalities(),
      seasons: this.yieldPredictionApiService.getSeasons()
    }).subscribe({
      next: ({ crops, localities, seasons }) => {
        this.crops = crops;
        this.localities = localities;
        this.seasons = seasons;
        this.cropId = crops.length ? crops[0].id : null;
        this.localityId = localities.length ? localities[0].id : null;
        this.seasonId = seasons.length ? seasons[0].id : null;
        this.isLoadingOptions = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoadingOptions = false;
        this.requestError = this.getErrorMessage(error, 'Failed to load options from database.');
        this.cdr.detectChanges();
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
