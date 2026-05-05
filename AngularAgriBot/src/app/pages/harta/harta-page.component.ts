import {
  AfterViewInit,
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
  inject
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { forkJoin, map } from 'rxjs';
import type { Map as MapboxMap, Marker as MapboxMarker } from 'mapbox-gl';
import { LocalityDto } from '../../core/dto/locality.dto';
import { SeasonDto } from '../../core/dto/season.dto';
import { CropRecommendationItemDto, RecommendationPurpose } from '../../core/dto/crop-recommendation.dto';
import { SoilType } from '../../core/dto/crop.dto';
import { YieldPredictionApiService } from '../../core/services/yield-prediction-api.service';
import { CropRecommendationApiService } from '../../core/services/crop-recommendation-api.service';
import { AuthService } from '../../core/services/auth.service';

type SelectionMode = 'point' | 'region';

interface GeoJsonGeometry {
  type: 'Polygon' | 'MultiPolygon';
  coordinates: number[][][] | number[][][][];
}

interface GeoJsonFeature {
  type: 'Feature';
  properties: Record<string, unknown>;
  geometry: GeoJsonGeometry;
}

interface GeoJsonFeatureCollection {
  type: 'FeatureCollection';
  features: GeoJsonFeature[];
}

interface RegionOption {
  key: string;
  label: string;
}

@Component({
  selector: 'app-harta-page',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './harta-page.component.html',
  styleUrls: ['./harta-page.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class HartaPageComponent implements OnInit, AfterViewInit, OnDestroy {
  private readonly fb = inject(FormBuilder);
  private readonly http = inject(HttpClient);
  private readonly optionsApi = inject(YieldPredictionApiService);
  private readonly cropRecommendationApi = inject(CropRecommendationApiService);
  private readonly authService = inject(AuthService);
  private readonly cdr = inject(ChangeDetectorRef);

  @ViewChild('mapContainer') private mapContainer?: ElementRef<HTMLDivElement>;

  localities: LocalityDto[] = [];
  seasons: SeasonDto[] = [];
  regionOptions: RegionOption[] = [];

  isLoadingOptions = false;
  isMapLoading = false;
  isSubmitting = false;
  requestError = '';
  mapHint = 'Select interaction mode and choose a point or region.';
  selectedPointLabel = '';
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
    selectionMode: this.fb.nonNullable.control<SelectionMode>('region', { validators: [Validators.required] }),
    purpose: this.fb.nonNullable.control<RecommendationPurpose>('personal', { validators: [Validators.required] }),
    regionKey: this.fb.control<string | null>(null),
    seasonId: this.fb.control<number | null>(null, { validators: [Validators.required] }),
    soilTypeId: this.fb.nonNullable.control<SoilType>(SoilType.Chernozem, { validators: [Validators.required] }),
    seededAreaHectares: this.fb.nonNullable.control<number>(1, { validators: [Validators.required, Validators.min(0.01)] }),
    budgetMdl: this.fb.control<number | null>(null)
  });

  private mapbox: typeof import('mapbox-gl')['default'] | null = null;
  private map: MapboxMap | null = null;
  private pointMarker: MapboxMarker | null = null;
  private geoJsonData: GeoJsonFeatureCollection | null = null;
  private hoveredRegionKey: string | null = null;
  private selectedRegionKey: string | null = null;
  private selectedPoint: { latitude: number; longitude: number } | null = null;

  private readonly regionSourceId = 'regions-source';
  private readonly regionFillLayerId = 'regions-fill';
  private readonly regionLineLayerId = 'regions-line';
  private readonly regionHoverLayerId = 'regions-hover';
  private readonly regionSelectedLayerId = 'regions-selected';

  ngOnInit(): void {
    this.loadSelectOptions();
    this.configureBudgetValidation(this.form.controls.purpose.value);
    this.configureSelectionModeValidation(this.form.controls.selectionMode.value);

    this.form.controls.purpose.valueChanges.subscribe((purpose) => {
      this.configureBudgetValidation(purpose);
      this.cdr.markForCheck();
    });

    this.form.controls.selectionMode.valueChanges.subscribe((mode) => {
      this.configureSelectionModeValidation(mode);

      if (mode === 'point') {
        this.hoveredRegionKey = null;
      }

      this.applyRegionLayerFilters();
      this.updateMapHint();
      this.cdr.markForCheck();
    });

    this.form.controls.regionKey.valueChanges.subscribe((regionKey) => {
      if (!regionKey) {
        return;
      }

      this.selectedRegionKey = regionKey;
      this.applyRegionLayerFilters();
      this.zoomToRegion(regionKey);
      this.updateMapHint();
      this.cdr.markForCheck();
    });
  }

  ngAfterViewInit(): void {
    this.loadMapResourcesAndInit();
  }

  ngOnDestroy(): void {
    this.pointMarker?.remove();
    this.map?.remove();
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formValue = this.form.getRawValue();
    if (formValue.seasonId === null) {
      this.requestError = 'Please select season.';
      return;
    }

    const payloadBase = {
      userId: this.authService.getUserId() ?? undefined,
      purpose: formValue.purpose,
      seasonId: formValue.seasonId,
      soilTypeId: formValue.soilTypeId,
      seededAreaHectares: formValue.seededAreaHectares,
      budgetMdl: formValue.purpose === 'profit' ? formValue.budgetMdl : null
    };

    const payload = this.buildRequestPayload(formValue.selectionMode, payloadBase);
    if (!payload) {
      return;
    }

    this.isSubmitting = true;
    this.requestError = '';
    this.result = null;

    this.cropRecommendationApi.recommendCategorized(payload).subscribe({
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

  formatOptions(items: CropRecommendationItemDto[]): string {
    if (!items.length) {
      return '-';
    }

    return items.map((item) => item.cropName).join(', ');
  }

  get isBudgetRequired(): boolean {
    return this.form.controls.purpose.value === 'profit';
  }

  get mode(): SelectionMode {
    return this.form.controls.selectionMode.value;
  }

  trackById(_: number, item: SeasonDto | LocalityDto | { id: SoilType | RecommendationPurpose }): number | string {
    return item.id;
  }

  trackByRegionKey(_: number, item: RegionOption): string {
    return item.key;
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
          seasonId: seasons.length ? seasons[0].id : null
        });

        this.isLoadingOptions = false;
        this.updateMapHint();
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

  private configureSelectionModeValidation(mode: SelectionMode): void {
    const regionControl = this.form.controls.regionKey;

    if (mode === 'region') {
      regionControl.setValidators([Validators.required]);
    } else {
      regionControl.clearValidators();
    }

    regionControl.updateValueAndValidity({ emitEvent: false });
  }

  private loadMapResourcesAndInit(): void {
    this.isMapLoading = true;

    forkJoin({
      token: this.loadMapboxToken(),
      geojson: this.loadGeoJson()
    }).subscribe({
      next: ({ token, geojson }) => {
        this.geoJsonData = this.prepareGeoJson(geojson);
        this.buildRegionOptions();
        void this.initializeMap(token);
      },
      error: (error: unknown) => {
        this.isMapLoading = false;
        this.requestError = this.getErrorMessage(error, 'Failed to initialize map resources.');
        this.cdr.detectChanges();
      }
    });
  }

  private loadMapboxToken() {
    return this.http.get('/secrets/mapbox.txt', { responseType: 'text' }).pipe(
      map((token) => {
        const cleaned = token.trim();

        if (!cleaned) {
          throw new Error('Mapbox token file is empty.');
        }

        return cleaned;
      })
    );
  }

  private loadGeoJson() {
    return this.http.get<GeoJsonFeatureCollection>('/export.geojson');
  }

  private prepareGeoJson(data: GeoJsonFeatureCollection): GeoJsonFeatureCollection {
    const features = data.features
      .filter((feature) => feature.geometry?.type === 'Polygon' || feature.geometry?.type === 'MultiPolygon')
      .map((feature, index) => {
        const key = this.getFeatureKey(feature, index);
        return {
          ...feature,
          properties: {
            ...feature.properties,
            _regionKey: key,
            _regionLabel: this.getFeatureLabel(feature, key)
          }
        };
      });

    return {
      type: 'FeatureCollection',
      features
    };
  }

  private getFeatureKey(feature: GeoJsonFeature, index: number): string {
    const id = feature.properties['@id'];
    if (typeof id === 'string' && id.trim()) {
      return id.trim();
    }

    const name = feature.properties['name'];
    if (typeof name === 'string' && name.trim()) {
      return `${this.normalize(name)}-${index}`;
    }

    return `region-${index}`;
  }

  private getFeatureLabel(feature: GeoJsonFeature, fallback: string): string {
    const rawName = this.getPreferredFeatureName(feature);

    if (!rawName) {
      return `Region ${fallback}`;
    }

    const prefix = this.resolveRegionPrefix(feature);
    const name = this.stripAdministrativeWords(rawName);

    return `${prefix}${name}`.trim();
  }

  private containsCyrillic(value: string): boolean {
    return /[\u0400-\u04FF]/.test(value);
  }

  private getPreferredFeatureName(feature: GeoJsonFeature): string | null {
    const candidates = [
      feature.properties['name:en'],
      feature.properties['short_name'],
      feature.properties['name'],
      feature.properties['official_name']
    ];

    for (const candidate of candidates) {
      if (typeof candidate !== 'string') {
        continue;
      }

      const cleaned = candidate.trim();
      if (!cleaned || this.containsCyrillic(cleaned)) {
        continue;
      }

      return cleaned;
    }

    return null;
  }

  private resolveRegionPrefix(feature: GeoJsonFeature): string {
    const place = this.normalize(String(feature.properties['place'] ?? ''));
    const namePrefix = this.normalize(String(feature.properties['name:prefix'] ?? ''));
    const adminLevel = String(feature.properties['admin_level'] ?? '').trim();

    if (namePrefix.includes('raion') || namePrefix.includes('district')) {
      return 'r. ';
    }

    if (place === 'borough' || namePrefix.includes('sector')) {
      return 'sect. ';
    }

    if (place === 'village' || place === 'hamlet' || namePrefix.includes('sat')) {
      return 'sat ';
    }

    if (place === 'town' || place === 'city' || namePrefix.includes('oras') || namePrefix.includes('orash')) {
      return 'or. ';
    }

    if (place === 'municipality' || namePrefix.includes('municip')) {
      return 'mun. ';
    }

    if (namePrefix.includes('comuna') || namePrefix.includes('commune')) {
      return 'com. ';
    }

    if (adminLevel === '8') {
      return 'r. ';
    }

    if (adminLevel === '9') {
      return 'sat ';
    }

    return 'reg. ';
  }

  private stripAdministrativeWords(value: string): string {
    const stripped = value
      .replace(/^(satul|sat|orașul|orasul|oraș|oras|municipiul|municipiu|comuna|raionul|sectorul|districtul)\s+/iu, '')
      .replace(/^(village|town|city|municipality|district|sector)\s+/iu, '')
      .replace(/\s+(village|town|city|municipality|district|sector)$/iu, '')
      .trim();

    return stripped || value.trim();
  }

  private buildRegionOptions(): void {
    if (!this.geoJsonData) {
      this.regionOptions = [];
      return;
    }

    this.regionOptions = this.geoJsonData.features
      .map((feature) => {
        const key = feature.properties['_regionKey'];
        const label = feature.properties['_regionLabel'];

        return {
          key: typeof key === 'string' ? key : '',
          label: typeof label === 'string' ? label : 'Unknown region'
        };
      })
      .filter((item) => item.key)
      .sort((a, b) => a.label.localeCompare(b.label));

    if (!this.form.controls.regionKey.value && this.regionOptions.length) {
      this.form.controls.regionKey.setValue(this.regionOptions[0].key, { emitEvent: false });
      this.selectedRegionKey = this.regionOptions[0].key;
    }
  }

  private async initializeMap(token: string): Promise<void> {
    try {
      const mapboxModule = await import('mapbox-gl');
      this.mapbox = mapboxModule.default;
      this.mapbox.accessToken = token;
    } catch (error) {
      this.isMapLoading = false;
      this.requestError = this.getErrorMessage(error, 'Failed to load Mapbox library.');
      this.cdr.detectChanges();
      return;
    }

    const host = this.mapContainer?.nativeElement;
    if (!host || !this.geoJsonData || !this.mapbox) {
      this.isMapLoading = false;
      this.requestError = 'Map container is not available.';
      this.cdr.detectChanges();
      return;
    }

    this.map = new this.mapbox.Map({
      container: host,
      style: 'mapbox://styles/mapbox/light-v11',
      center: [28.55, 47.2],
      zoom: 6.6
    });

    this.map.on('load', () => {
      if (!this.map || !this.geoJsonData) {
        return;
      }

      this.map.addSource(this.regionSourceId, {
        type: 'geojson',
        data: this.geoJsonData as unknown as GeoJSON.FeatureCollection
      });

      this.map.addLayer({
        id: this.regionFillLayerId,
        type: 'fill',
        source: this.regionSourceId,
        paint: {
          'fill-color': '#93c5fd',
          'fill-opacity': 0.22
        }
      });

      this.map.addLayer({
        id: this.regionHoverLayerId,
        type: 'fill',
        source: this.regionSourceId,
        paint: {
          'fill-color': '#16a34a',
          'fill-opacity': 0.45
        },
        filter: ['==', ['get', '_regionKey'], '']
      });

      this.map.addLayer({
        id: this.regionSelectedLayerId,
        type: 'fill',
        source: this.regionSourceId,
        paint: {
          'fill-color': '#15803d',
          'fill-opacity': 0.5
        },
        filter: ['==', ['get', '_regionKey'], this.selectedRegionKey ?? '']
      });

      this.map.addLayer({
        id: this.regionLineLayerId,
        type: 'line',
        source: this.regionSourceId,
        paint: {
          'line-color': '#0f172a',
          'line-width': 1
        }
      });

      this.map.on('mousemove', this.regionFillLayerId, (event) => {
        if (this.mode === 'point') {
          this.map?.getCanvas().style.setProperty('cursor', '');
          return;
        }

        const feature = event.features?.[0] as GeoJSON.Feature | undefined;
        const regionKey = feature?.properties?.['_regionKey'];

        if (typeof regionKey === 'string') {
          this.hoveredRegionKey = regionKey;
          this.applyRegionLayerFilters();
        }

        this.map?.getCanvas().style.setProperty('cursor', 'pointer');
      });

      this.map.on('mouseleave', this.regionFillLayerId, () => {
        this.hoveredRegionKey = null;
        this.applyRegionLayerFilters();
        this.map?.getCanvas().style.setProperty('cursor', '');
      });

      this.map.on('click', this.regionFillLayerId, (event) => {
        if (this.mode !== 'region') {
          return;
        }

        const feature = event.features?.[0] as GeoJSON.Feature | undefined;
        const regionKey = feature?.properties?.['_regionKey'];
        if (typeof regionKey !== 'string') {
          return;
        }

        this.form.controls.regionKey.setValue(regionKey);
      });

      this.map.on('click', (event) => {
        if (this.mode !== 'point') {
          return;
        }

        this.selectPoint(event.lngLat.lng, event.lngLat.lat);
      });

      const bounds = this.computeFeatureBounds(this.geoJsonData.features);
      if (bounds) {
        this.map.fitBounds(bounds, { padding: 24, duration: 0 });
      }

      this.applyRegionLayerFilters();
      if (this.selectedRegionKey) {
        this.zoomToRegion(this.selectedRegionKey);
      }

      this.isMapLoading = false;
      this.updateMapHint();
      this.cdr.detectChanges();
    });
  }

  private applyRegionLayerFilters(): void {
    if (!this.map || !this.map.getLayer(this.regionHoverLayerId) || !this.map.getLayer(this.regionSelectedLayerId)) {
      return;
    }

    if (this.mode === 'point') {
      this.map.setFilter(this.regionHoverLayerId, ['==', ['get', '_regionKey'], '']);
      this.map.setFilter(this.regionSelectedLayerId, ['==', ['get', '_regionKey'], '']);
      return;
    }

    this.map.setFilter(this.regionHoverLayerId, ['==', ['get', '_regionKey'], this.hoveredRegionKey ?? '']);
    this.map.setFilter(this.regionSelectedLayerId, ['==', ['get', '_regionKey'], this.selectedRegionKey ?? '']);
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (error.error && typeof error.error === 'object' && 'message' in error.error && error.error.message) {
        return String(error.error.message);
      }

      if (typeof error.error === 'string' && error.error.trim()) {
        return error.error;
      }
    }

    if (error instanceof Error && error.message.trim()) {
      return error.message;
    }

    return fallback;
  }

  private normalize(value: string): string {
    return value
      .normalize('NFD')
      .replace(/\p{Diacritic}/gu, '')
      .toLowerCase()
      .replace(/[^\p{L}\p{N}]+/gu, ' ')
      .replace(/\s+/g, ' ')
      .trim();
  }

  private getFeatureByKey(regionKey: string): GeoJsonFeature | null {
    if (!this.geoJsonData) {
      return null;
    }

    return this.geoJsonData.features.find((item) => item.properties['_regionKey'] === regionKey) ?? null;
  }

  private zoomToRegion(regionKey: string): void {
    const feature = this.getFeatureByKey(regionKey);
    if (!feature || !this.map) {
      return;
    }

    const bounds = this.computeFeatureBounds([feature]);
    if (!bounds) {
      return;
    }

    this.map.fitBounds(bounds, { padding: 32, duration: 280 });
  }

  private computeFeatureBounds(features: GeoJsonFeature[]): [[number, number], [number, number]] | null {
    let minLng = Number.POSITIVE_INFINITY;
    let maxLng = Number.NEGATIVE_INFINITY;
    let minLat = Number.POSITIVE_INFINITY;
    let maxLat = Number.NEGATIVE_INFINITY;

    for (const feature of features) {
      const coordinates = this.flattenCoordinates(feature.geometry);

      for (const [lng, lat] of coordinates) {
        minLng = Math.min(minLng, lng);
        maxLng = Math.max(maxLng, lng);
        minLat = Math.min(minLat, lat);
        maxLat = Math.max(maxLat, lat);
      }
    }

    if (!Number.isFinite(minLng) || !Number.isFinite(minLat) || !Number.isFinite(maxLng) || !Number.isFinite(maxLat)) {
      return null;
    }

    return [
      [minLng, minLat],
      [maxLng, maxLat]
    ];
  }

  private flattenCoordinates(geometry: GeoJsonGeometry): Array<[number, number]> {
    if (geometry.type === 'Polygon') {
      return (geometry.coordinates as number[][][])
        .flat()
        .map(([lng, lat]) => [lng, lat] as [number, number]);
    }

    return (geometry.coordinates as number[][][][])
      .flat(2)
      .map(([lng, lat]) => [lng, lat] as [number, number]);
  }

  private selectPoint(longitude: number, latitude: number): void {
    this.selectedPoint = { latitude, longitude };
    this.selectedPointLabel = `Selected point: ${latitude.toFixed(6)}, ${longitude.toFixed(6)}`;

    if (!this.map) {
      return;
    }

    if (!this.pointMarker) {
      this.pointMarker = new this.mapbox!.Marker({ color: '#ef4444' });
    }

    this.pointMarker.setLngLat([longitude, latitude]).addTo(this.map);
    this.updateMapHint();
    this.cdr.markForCheck();
  }

  private buildRequestPayload(
    mode: SelectionMode,
    basePayload: {
      userId?: string;
      purpose: RecommendationPurpose;
      seasonId: number;
      soilTypeId: SoilType;
      seededAreaHectares: number;
      budgetMdl: number | null;
    }
  ) {
    if (mode === 'point') {
      if (!this.selectedPoint) {
        this.requestError = 'Set a point on map first.';
        return null;
      }

      const nearest = this.findNearestLocality(this.selectedPoint.longitude, this.selectedPoint.latitude);
      if (!nearest) {
        this.requestError = 'No locality found in database for selected point.';
        return null;
      }

      return {
        ...basePayload,
        localityId: nearest.id,
        latitude: this.selectedPoint.latitude,
        longitude: this.selectedPoint.longitude
      };
    }

    const regionKey = this.form.controls.regionKey.value;
    if (!regionKey) {
      this.requestError = 'Select a region from dropdown or click region on map.';
      return null;
    }

    const feature = this.getFeatureByKey(regionKey);
    if (!feature) {
      this.requestError = 'Selected region is missing in GeoJSON.';
      return null;
    }

    const regionCenter = this.computeFeatureCenter(feature);
    const localityMatch = this.findLocalityForFeature(feature);

    if (localityMatch) {
      return {
        ...basePayload,
        localityId: localityMatch.id,
        latitude: null,
        longitude: null
      };
    }

    const nearest = this.findNearestLocality(regionCenter.longitude, regionCenter.latitude);
    if (!nearest) {
      this.requestError = 'No locality found in database for selected region.';
      return null;
    }

    return {
      ...basePayload,
      localityId: nearest.id,
      latitude: regionCenter.latitude,
      longitude: regionCenter.longitude
    };
  }

  private computeFeatureCenter(feature: GeoJsonFeature): { latitude: number; longitude: number } {
    const coordinates = this.flattenCoordinates(feature.geometry);

    if (!coordinates.length) {
      return { latitude: 47.2, longitude: 28.55 };
    }

    let lngSum = 0;
    let latSum = 0;

    for (const [lng, lat] of coordinates) {
      lngSum += lng;
      latSum += lat;
    }

    return {
      longitude: lngSum / coordinates.length,
      latitude: latSum / coordinates.length
    };
  }

  private extractFeatureNames(feature: GeoJsonFeature): string[] {
    const candidates = [
      feature.properties['_regionLabel'],
      feature.properties['name'],
      feature.properties['name:en'],
      feature.properties['short_name'],
      feature.properties['official_name']
    ];

    return candidates
      .filter((item): item is string => typeof item === 'string' && item.trim().length > 0)
      .map((item) => this.normalize(item));
  }

  private findLocalityForFeature(feature: GeoJsonFeature): LocalityDto | null {
    const featureNames = this.extractFeatureNames(feature);
    if (!featureNames.length) {
      return null;
    }

    const exactMatch = this.localities.find((locality) => {
      const localityName = this.normalize(locality.name);
      const regionName = this.normalize(locality.region);

      return featureNames.includes(localityName) || featureNames.includes(regionName);
    });

    if (exactMatch) {
      return exactMatch;
    }

    return this.localities.find((locality) => {
      const localityName = this.normalize(locality.name);
      const regionName = this.normalize(locality.region);

      return featureNames.some((name) => name.includes(localityName) || name.includes(regionName));
    }) ?? null;
  }

  private findNearestLocality(longitude: number, latitude: number): LocalityDto | null {
    if (!this.localities.length) {
      return null;
    }

    let closest: LocalityDto | null = null;
    let minDistance = Number.POSITIVE_INFINITY;

    for (const locality of this.localities) {
      const distance = this.calculateDistanceKm(latitude, longitude, locality.latitude, locality.longitude);
      if (distance < minDistance) {
        minDistance = distance;
        closest = locality;
      }
    }

    return closest;
  }

  private calculateDistanceKm(lat1: number, lon1: number, lat2: number, lon2: number): number {
    const toRad = (value: number) => (value * Math.PI) / 180;

    const dLat = toRad(lat2 - lat1);
    const dLon = toRad(lon2 - lon1);
    const a =
      Math.sin(dLat / 2) * Math.sin(dLat / 2) +
      Math.cos(toRad(lat1)) * Math.cos(toRad(lat2)) * Math.sin(dLon / 2) * Math.sin(dLon / 2);

    const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
    return 6371 * c;
  }

  private updateMapHint(): void {
    if (this.mode === 'point') {
      this.mapHint = this.selectedPoint
        ? `Point mode active. ${this.selectedPointLabel}`
        : 'Point mode active. Click map to set exact coordinates.';
      return;
    }

    const region = this.regionOptions.find((option) => option.key === this.form.controls.regionKey.value);
    this.mapHint = region
      ? `Region mode active. Selected region: ${region.label}.`
      : 'Region mode active. Select region from dropdown or by clicking map polygon.';
  }

  onRegionSelectionChange(): void {
    const regionKey = this.form.controls.regionKey.value;
    if (!regionKey) {
      return;
    }

    this.selectedRegionKey = regionKey;
    this.applyRegionLayerFilters();
    this.zoomToRegion(regionKey);
    this.updateMapHint();
    this.cdr.markForCheck();
  }

  onModeSelectionChange(): void {
    this.updateMapHint();
    this.cdr.markForCheck();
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
