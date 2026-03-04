import { AfterViewInit, ChangeDetectionStrategy, ChangeDetectorRef, Component, ElementRef, OnInit, ViewChild, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, forkJoin } from 'rxjs';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { LocalityDto } from '../../core/dto/locality.dto';
import { SeasonDto } from '../../core/dto/season.dto';
import { CropRecommendationItemDto, RecommendationPurpose } from '../../core/dto/crop-recommendation.dto';
import { SoilType } from '../../core/dto/crop.dto';
import { YieldPredictionApiService } from '../../core/services/yield-prediction-api.service';
import { CropRecommendationApiService } from '../../core/services/crop-recommendation-api.service';

@Component({
  selector: 'app-harta-page',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './harta-page.component.html',
  styleUrls: ['./harta-page.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class HartaPageComponent implements OnInit, AfterViewInit {
    private readonly fb = inject(FormBuilder);
    private readonly http = inject(HttpClient);
    private readonly sanitizer = inject(DomSanitizer);
    private readonly optionsApi = inject(YieldPredictionApiService);
    private readonly cropRecommendationApi = inject(CropRecommendationApiService);
    private readonly cdr = inject(ChangeDetectorRef);

  @ViewChild('moldovaMapHost') private mapHost?: ElementRef<HTMLDivElement>;

  localities: LocalityDto[] = [];
  seasons: SeasonDto[] = [];

  isLoadingOptions = false;
  isSubmitting = false;
  requestError = '';
  mapSvgMarkup: SafeHtml | null = null;
  result: { bestOptions: CropRecommendationItemDto[]; normalOptions: CropRecommendationItemDto[]; worstOptions: CropRecommendationItemDto[] } | null = null;

  readonly soilOptions: Array<{ id: SoilType; label: string }> = [
    { id: SoilType.Chernozem, label: 'Chernozem' },
    { id: SoilType.Sandy, label: 'Sandy' },
    { id: SoilType.Clay, label: 'Clay' },
    { id: SoilType.Loamy, label: 'Loamy' }
  ];

  readonly purposeOptions: Array<{ id: RecommendationPurpose; label: string }> = [
    { id: 'personal', label: 'Personal' },
    { id: 'profit', label: 'Profit' }
  ];

  readonly form = this.fb.group({
    purpose: this.fb.nonNullable.control<RecommendationPurpose>('personal', { validators: [Validators.required] }),
    localityId: this.fb.control<number | null>(null, { validators: [Validators.required] }),
    seasonId: this.fb.control<number | null>(null, { validators: [Validators.required] }),
    soilTypeId: this.fb.nonNullable.control<SoilType>(SoilType.Chernozem, { validators: [Validators.required] }),
    seededAreaHectares: this.fb.nonNullable.control<number>(1, { validators: [Validators.required, Validators.min(0.01)] }),
    budgetMdl: this.fb.control<number | null>(null)
  });

  private readonly baseRegionFill = '#dde5ef';
  private readonly activeRegionFill = '#3b82f6';
  private mapPathElements: SVGPathElement[] = [];
  private readonly maxMapCacheRetries = 10;
  private readonly localityIdToSvgId: Record<number, string> = {
    1: 'MD-CU',
    2: 'MD-BA',
    3: 'MD-BD',
    4: 'MD-CM',
    5: 'MD-SN',
    6: 'MD-CA',
    7: 'MD-UN',
    8: 'MD-SO',
    9: 'MD-OR',
    10: 'MD-ED',
    11: 'MD-HI',
    12: 'MD-ST',
    13: 'MD-CS'
  };

  private readonly regionAliasToSvgId: Record<string, string> = {
    'anenii noi': 'MD-AN',
    'balti': 'MD-BA',
    'balti municipality': 'MD-BA',
    'bender': 'MD-BD',
    'tighina': 'MD-BD',
    'briceni': 'MD-BR',
    'basarabeasca': 'MD-BS',
    'cahul': 'MD-CA',
    'calarasi': 'MD-CL',
    'calarasi district': 'MD-CL',
    'cimislia': 'MD-CM',
    'ci mislia': 'MD-CM',
    'criuleni': 'MD-CR',
    'causeni': 'MD-CS',
    'cantemir': 'MD-CT',
    'chisinau': 'MD-CU',
    'chi inau': 'MD-CU',
    'drochia': 'MD-DR',
    'donduseni': 'MD-DO',
    'dubasari': 'MD-DU',
    'edinet': 'MD-ED',
    'falesti': 'MD-FA',
    'floresti': 'MD-FL',
    'gagauzia': 'MD-GA',
    'utag': 'MD-GA',
    'uta gagauzia': 'MD-GA',
    'glodeni': 'MD-GL',
    'hincesti': 'MD-HI',
    'ialoveni': 'MD-IA',
    'leova': 'MD-LE',
    'nisporeni': 'MD-NI',
    'ocnita': 'MD-OC',
    'orhei': 'MD-OR',
    'rezina': 'MD-RE',
    'riscani': 'MD-RI',
    'soldanesti': 'MD-SD',
    'singerei': 'MD-SI',
    'stinga nistrului': 'MD-SN',
    'transnistria': 'MD-SN',
    'soroca': 'MD-SO',
    'straseni': 'MD-ST',
    'stefan voda': 'MD-SV',
    'stefan voda district': 'MD-SV',
    'taraclia': 'MD-TA',
    'telenesti': 'MD-TE',
    'ungheni': 'MD-UN'
  };

  ngOnInit(): void {
    this.loadMapSvg();
    this.loadSelectOptions();
    this.configureBudgetValidation(this.form.controls.purpose.value);
    this.form.controls.purpose.valueChanges.subscribe((purpose) => {
      this.configureBudgetValidation(purpose);
      this.cdr.markForCheck();
    });

    this.form.controls.localityId.valueChanges.subscribe(() => {
      this.highlightSelectedRegion();
    });
  }

  ngAfterViewInit(): void {
    this.onMapLoad();
  }

  onMapLoad(): void {
    this.cacheMapPaths();
    this.highlightSelectedRegion();
    this.cdr.markForCheck();
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formValue = this.form.getRawValue();
    if (!formValue.localityId || formValue.seasonId === null) {
      this.requestError = 'Please select region and season.';
      return;
    }

    this.isSubmitting = true;
    this.requestError = '';
    this.result = null;

    this.cropRecommendationApi.recommendCategorized({
      purpose: formValue.purpose,
      localityId: formValue.localityId,
      seasonId: formValue.seasonId,
      soilTypeId: formValue.soilTypeId,
      seededAreaHectares: formValue.seededAreaHectares,
      budgetMdl: formValue.purpose === 'profit' ? formValue.budgetMdl : null
    }).subscribe({
      next: (response) => {
        this.result = this.categorizeRecommendations(response);
        this.isSubmitting = false;
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isSubmitting = false;
        this.requestError = this.getErrorMessage(error, 'Failed to fetch map recommendations.');
        this.cdr.detectChanges();
      }
    });
  }

  onLocalitySelectionChange(): void {
    if (!this.mapPathElements.length) {
      this.cacheMapPaths();
    }

    this.highlightSelectedRegion();
  }

  formatOptions(items: CropRecommendationItemDto[]): string {
    if (!items.length) {
      return '-';
    }

    return items.map((item) => item.cropName).join(', ');
  }

  get isBudgetRequired(): boolean {
    return this.form.controls.purpose.value === 'profit';
  }

  trackById(_: number, item: SeasonDto | LocalityDto | { id: SoilType | RecommendationPurpose }): number | string {
    return item.id;
  }

  private loadSelectOptions(): void {
    this.isLoadingOptions = true;
    this.requestError = '';

    forkJoin({
      localities: this.optionsApi.getLocalities(),
      seasons: this.optionsApi.getSeasons()
    }).subscribe({
      next: ({ localities, seasons }) => {
        this.localities = localities;
        this.seasons = seasons;

        this.form.patchValue({
          localityId: localities.length ? localities[0].id : null,
          seasonId: seasons.length ? seasons[0].id : null
        });

        this.isLoadingOptions = false;
        this.highlightSelectedRegion();
        this.cdr.detectChanges();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoadingOptions = false;
        this.requestError = this.getErrorMessage(error, 'Failed to load form options.');
        this.cdr.detectChanges();
      }
    });
  }

  private configureBudgetValidation(purpose: RecommendationPurpose): void {
    const budgetControl = this.form.controls.budgetMdl;

    if (purpose === 'profit') {
      budgetControl.setValidators([Validators.required, Validators.min(1)]);
    } else {
      budgetControl.clearValidators();
      budgetControl.setValue(null);
    }

    budgetControl.updateValueAndValidity({ emitEvent: false });
  }

  private cacheMapPaths(): void {
    const host = this.mapHost?.nativeElement;

    if (!host) {
      this.mapPathElements = [];
      return;
    }

    this.mapPathElements = Array.from(host.querySelectorAll('path'));
  }

  private highlightSelectedRegion(): void {
    if (!this.mapPathElements.length) {
      this.cacheMapPaths();
    }

    const selectedLocalityId = this.form.controls.localityId.value;
    const selectedLocality = this.localities.find((item) => item.id === selectedLocalityId);
    const candidates = [
      this.normalizeRegionName(selectedLocality?.region ?? ''),
      this.normalizeRegionName(selectedLocality?.name ?? '')
    ].filter(Boolean);

    const byLocalityId = selectedLocalityId ? this.localityIdToSvgId[selectedLocalityId] : undefined;
    const dictionaryMatchId = byLocalityId ?? this.findSvgIdByAliases(candidates);

    const host = this.mapHost?.nativeElement;
    if (!this.mapPathElements.length || !host) {
      this.cdr.markForCheck();
      return;
    }

    let matchedPath: SVGPathElement | null = null;

    this.mapPathElements.forEach((pathElement) => {
      pathElement.style.transition = 'fill 120ms ease-in-out';
      pathElement.style.setProperty('fill', this.baseRegionFill, 'important');
      pathElement.style.setProperty('stroke', '#ffffff', 'important');
      pathElement.style.setProperty('stroke-width', '1', 'important');
      pathElement.setAttribute('fill', this.baseRegionFill);
      pathElement.setAttribute('stroke', '#ffffff');
      pathElement.setAttribute('stroke-width', '1');

      if (!candidates.length) {
        return;
      }

    });

    if (dictionaryMatchId) {
      matchedPath = host.querySelector(`path[id="${dictionaryMatchId}"]`);
    }

    if (!matchedPath && candidates.length) {
      matchedPath = this.mapPathElements.find((pathElement) => {
        const title = this.normalizeRegionName(pathElement.getAttribute('title') ?? '');

        return candidates.some((candidate) => title === candidate);
      }) ?? null;
    }

    if (matchedPath) {
      matchedPath.style.setProperty('fill', this.activeRegionFill, 'important');
      matchedPath.setAttribute('fill', this.activeRegionFill);
    }

    this.cdr.markForCheck();
  }

  private normalizeRegionName(value: string): string {
    return value
      .normalize('NFD')
      .replace(/\p{Diacritic}/gu, '')
      .replace(/[^\p{L}\p{N}]+/gu, ' ')
      .replace(/\s+/g, ' ')
      .trim()
      .toLowerCase();
  }

  private findSvgIdByAliases(candidates: string[]): string | null {
    for (const candidate of candidates) {
      const direct = this.regionAliasToSvgId[candidate];
      if (direct) {
        return direct;
      }

      for (const [alias, svgId] of Object.entries(this.regionAliasToSvgId)) {
        if (candidate === alias) {
          return svgId;
        }
      }
    }

    return null;
  }

  private getErrorMessage(error: HttpErrorResponse, fallback: string): string {
    if (error.error && typeof error.error === 'object' && 'message' in error.error) {
      return String(error.error.message);
    }

    return fallback;
  }

  private loadMapSvg(): void {
    this.http.get('/moldova.svg', { responseType: 'text' }).pipe(
      catchError(() => this.http.get('moldova.svg', { responseType: 'text' }))
    ).subscribe({
      next: (svgMarkup) => {
        this.mapSvgMarkup = this.sanitizer.bypassSecurityTrustHtml(svgMarkup);
        this.cdr.detectChanges();
        this.retryMapCacheAndHighlight();
      },
      error: () => {
        this.requestError = 'Failed to load Moldova map SVG.';
        this.cdr.detectChanges();
      }
    });
  }

  private retryMapCacheAndHighlight(attempt = 0): void {
    this.cacheMapPaths();
    this.highlightSelectedRegion();

    if (this.mapPathElements.length > 0 || attempt >= this.maxMapCacheRetries) {
      this.cdr.markForCheck();
      return;
    }

    setTimeout(() => {
      this.retryMapCacheAndHighlight(attempt + 1);
    }, 80);
  }

  private categorizeRecommendations(items: CropRecommendationItemDto[]): {
    bestOptions: CropRecommendationItemDto[];
    normalOptions: CropRecommendationItemDto[];
    worstOptions: CropRecommendationItemDto[];
  } {
    if (!items.length) {
      return { bestOptions: [], normalOptions: [], worstOptions: [] };
    }

    const total = items.length;
    const bestCount = Math.max(1, Math.ceil(total * 0.15));
    const top60Count = Math.max(bestCount + 1, Math.ceil(total * 0.6));

    return {
      bestOptions: items.slice(0, bestCount),
      normalOptions: items.slice(bestCount, top60Count),
      worstOptions: items.slice(top60Count)
    };
  }
}
