import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CropDto } from '../dto/crop.dto';
import { LocalityDto } from '../dto/locality.dto';
import { SeasonDto } from '../dto/season.dto';
import { YieldPredictionRequestDto, YieldPredictionResponseDto } from '../dto/yield-prediction.dto';

@Injectable({ providedIn: 'root' })
export class YieldPredictionApiService {
  private readonly baseUrl = environment.apiUrl;
  private readonly legacyBaseUrl = `${environment.apiUrl}/admin`;

  constructor(private readonly http: HttpClient) {}

  getCrops(): Observable<CropDto[]> {
    return this.http.get<CropDto[]>(`${this.baseUrl}/crops`).pipe(
      catchError(() => this.http.get<CropDto[]>(`${this.legacyBaseUrl}/crops`))
    );
  }

  getLocalities(): Observable<LocalityDto[]> {
    return this.http.get<LocalityDto[]>(`${this.baseUrl}/localities`).pipe(
      catchError(() => this.http.get<LocalityDto[]>(`${this.legacyBaseUrl}/localities`))
    );
  }

  getSeasons(): Observable<SeasonDto[]> {
    return this.http.get<SeasonDto[]>(`${this.baseUrl}/seasons`).pipe(
      catchError(() => this.http.get<SeasonDto[]>(`${this.legacyBaseUrl}/seasons`))
    );
  }

  predict(payload: YieldPredictionRequestDto): Observable<YieldPredictionResponseDto> {
    return this.http.post<YieldPredictionResponseDto>(`${this.baseUrl}/yieldprediction`, payload).pipe(
      catchError(() => this.http.post<YieldPredictionResponseDto>(`${this.baseUrl}/yieldprediction/predict`, payload))
    );
  }
}
