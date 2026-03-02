import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CropDto, CreateCropDto, UpdateCropDto } from '../dto/crop.dto';
import { CultureDto, CreateCultureDto, UpdateCultureDto } from '../dto/culture.dto';
import { SeasonDto, CreateSeasonDto, UpdateSeasonDto } from '../dto/season.dto';
import { LocalityDto, CreateLocalityDto, UpdateLocalityDto } from '../dto/locality.dto';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly baseUrl = `${environment.apiUrl}/admin`;

  constructor(private readonly http: HttpClient) {}

  getCrops(): Observable<CropDto[]> {
    return this.http.get<CropDto[]>(`${this.baseUrl}/crops`);
  }

  getCropById(id: number): Observable<CropDto> {
    return this.http.get<CropDto>(`${this.baseUrl}/crops/${id}`);
  }

  createCrop(payload: CreateCropDto): Observable<CropDto> {
    return this.http.post<CropDto>(`${this.baseUrl}/crops`, payload);
  }

  updateCrop(id: number, payload: UpdateCropDto): Observable<CropDto> {
    return this.http.put<CropDto>(`${this.baseUrl}/crops/${id}`, payload);
  }

  deleteCrop(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/crops/${id}`);
  }

  assignCultureToCrop(cropId: number, cultureId: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/crops/${cropId}/cultures/${cultureId}`, {});
  }

  removeCultureFromCrop(cropId: number, cultureId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/crops/${cropId}/cultures/${cultureId}`);
  }

  getCultures(): Observable<CultureDto[]> {
    return this.http.get<CultureDto[]>(`${this.baseUrl}/cultures`);
  }

  getCultureById(id: number): Observable<CultureDto> {
    return this.http.get<CultureDto>(`${this.baseUrl}/cultures/${id}`);
  }

  createCulture(payload: CreateCultureDto): Observable<CultureDto> {
    return this.http.post<CultureDto>(`${this.baseUrl}/cultures`, payload);
  }

  updateCulture(id: number, payload: UpdateCultureDto): Observable<CultureDto> {
    return this.http.put<CultureDto>(`${this.baseUrl}/cultures/${id}`, payload);
  }

  deleteCulture(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/cultures/${id}`);
  }

  getSeasons(): Observable<SeasonDto[]> {
    return this.http.get<SeasonDto[]>(`${this.baseUrl}/seasons`);
  }

  createSeason(payload: CreateSeasonDto): Observable<SeasonDto> {
    return this.http.post<SeasonDto>(`${this.baseUrl}/seasons`, payload);
  }

  updateSeason(id: number, payload: UpdateSeasonDto): Observable<SeasonDto> {
    return this.http.put<SeasonDto>(`${this.baseUrl}/seasons/${id}`, payload);
  }

  deleteSeason(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/seasons/${id}`);
  }

  getLocalities(): Observable<LocalityDto[]> {
    return this.http.get<LocalityDto[]>(`${this.baseUrl}/localities`);
  }

  createLocality(payload: CreateLocalityDto): Observable<LocalityDto> {
    return this.http.post<LocalityDto>(`${this.baseUrl}/localities`, payload);
  }

  updateLocality(id: number, payload: UpdateLocalityDto): Observable<LocalityDto> {
    return this.http.put<LocalityDto>(`${this.baseUrl}/localities/${id}`, payload);
  }

  deleteLocality(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/localities/${id}`);
  }
}
