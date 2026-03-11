import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError } from 'rxjs';
import { CropDto, CreateCropDto, UpdateCropDto } from '../dto/crop.dto';
import { CultureDto, CreateCultureDto, UpdateCultureDto } from '../dto/culture.dto';
import { SeasonDto, CreateSeasonDto, UpdateSeasonDto } from '../dto/season.dto';
import { LocalityDto, CreateLocalityDto, UpdateLocalityDto } from '../dto/locality.dto';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly baseUrl = environment.apiUrl;
  private readonly legacyBaseUrl = `${environment.apiUrl}/admin`;

  constructor(private readonly http: HttpClient) {}

  getCrops(): Observable<CropDto[]> {
    return this.requestWithFallback<CropDto[]>('GET', `${this.baseUrl}/crops`, `${this.legacyBaseUrl}/crops`);
  }

  getCropById(id: number): Observable<CropDto> {
    return this.requestWithFallback<CropDto>('GET', `${this.baseUrl}/crops/${id}`, `${this.legacyBaseUrl}/crops/${id}`);
  }

  createCrop(payload: CreateCropDto): Observable<CropDto> {
    return this.requestWithFallback<CropDto>('POST', `${this.baseUrl}/crops`, `${this.legacyBaseUrl}/crops`, payload);
  }

  updateCrop(id: number, payload: UpdateCropDto): Observable<CropDto> {
    return this.requestWithFallback<CropDto>('PUT', `${this.baseUrl}/crops/${id}`, `${this.legacyBaseUrl}/crops/${id}`, payload);
  }

  deleteCrop(id: number): Observable<void> {
    return this.requestWithFallback<void>('DELETE', `${this.baseUrl}/crops/${id}`, `${this.legacyBaseUrl}/crops/${id}`);
  }

  assignCultureToCrop(cropId: number, cultureId: number): Observable<void> {
    return this.requestWithFallback<void>(
      'POST',
      `${this.baseUrl}/crops/${cropId}/cultures/${cultureId}`,
      `${this.legacyBaseUrl}/crops/${cropId}/cultures/${cultureId}`,
      {}
    );
  }

  removeCultureFromCrop(cropId: number, cultureId: number): Observable<void> {
    return this.requestWithFallback<void>(
      'DELETE',
      `${this.baseUrl}/crops/${cropId}/cultures/${cultureId}`,
      `${this.legacyBaseUrl}/crops/${cropId}/cultures/${cultureId}`
    );
  }

  getCultures(): Observable<CultureDto[]> {
    return this.requestWithFallback<CultureDto[]>('GET', `${this.baseUrl}/cultures`, `${this.legacyBaseUrl}/cultures`);
  }

  getCultureById(id: number): Observable<CultureDto> {
    return this.requestWithFallback<CultureDto>('GET', `${this.baseUrl}/cultures/${id}`, `${this.legacyBaseUrl}/cultures/${id}`);
  }

  createCulture(payload: CreateCultureDto): Observable<CultureDto> {
    return this.requestWithFallback<CultureDto>('POST', `${this.baseUrl}/cultures`, `${this.legacyBaseUrl}/cultures`, payload);
  }

  updateCulture(id: number, payload: UpdateCultureDto): Observable<CultureDto> {
    return this.requestWithFallback<CultureDto>('PUT', `${this.baseUrl}/cultures/${id}`, `${this.legacyBaseUrl}/cultures/${id}`, payload);
  }

  deleteCulture(id: number): Observable<void> {
    return this.requestWithFallback<void>('DELETE', `${this.baseUrl}/cultures/${id}`, `${this.legacyBaseUrl}/cultures/${id}`);
  }

  getSeasons(): Observable<SeasonDto[]> {
    return this.requestWithFallback<SeasonDto[]>('GET', `${this.baseUrl}/seasons`, `${this.legacyBaseUrl}/seasons`);
  }

  createSeason(payload: CreateSeasonDto): Observable<SeasonDto> {
    return this.requestWithFallback<SeasonDto>('POST', `${this.baseUrl}/seasons`, `${this.legacyBaseUrl}/seasons`, payload);
  }

  updateSeason(id: number, payload: UpdateSeasonDto): Observable<SeasonDto> {
    return this.requestWithFallback<SeasonDto>('PUT', `${this.baseUrl}/seasons/${id}`, `${this.legacyBaseUrl}/seasons/${id}`, payload);
  }

  deleteSeason(id: number): Observable<void> {
    return this.requestWithFallback<void>('DELETE', `${this.baseUrl}/seasons/${id}`, `${this.legacyBaseUrl}/seasons/${id}`);
  }

  getLocalities(): Observable<LocalityDto[]> {
    return this.requestWithFallback<LocalityDto[]>('GET', `${this.baseUrl}/localities`, `${this.legacyBaseUrl}/localities`);
  }

  createLocality(payload: CreateLocalityDto): Observable<LocalityDto> {
    return this.requestWithFallback<LocalityDto>('POST', `${this.baseUrl}/localities`, `${this.legacyBaseUrl}/localities`, payload);
  }

  updateLocality(id: number, payload: UpdateLocalityDto): Observable<LocalityDto> {
    return this.requestWithFallback<LocalityDto>('PUT', `${this.baseUrl}/localities/${id}`, `${this.legacyBaseUrl}/localities/${id}`, payload);
  }

  deleteLocality(id: number): Observable<void> {
    return this.requestWithFallback<void>('DELETE', `${this.baseUrl}/localities/${id}`, `${this.legacyBaseUrl}/localities/${id}`);
  }

  private requestWithFallback<T>(method: string, primaryUrl: string, fallbackUrl: string, body?: unknown): Observable<T> {
    return this.http.request<T>(method, primaryUrl, { body }).pipe(
      catchError(() => this.http.request<T>(method, fallbackUrl, { body }))
    );
  }
}
