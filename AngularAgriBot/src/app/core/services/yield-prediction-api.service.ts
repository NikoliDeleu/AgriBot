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

  constructor(private readonly http: HttpClient) {}

  getCrops(): Observable<CropDto[]> {
    return this.requestFirstSuccessful<CropDto[]>([
      `${this.baseUrl}/crops`,
      `${this.baseUrl}/admin/crops`
    ]);
  }

  getLocalities(): Observable<LocalityDto[]> {
    return this.requestFirstSuccessful<LocalityDto[]>([
      `${this.baseUrl}/localities`,
      `${this.baseUrl}/admin/localities`
    ]);
  }

  getSeasons(): Observable<SeasonDto[]> {
    return this.requestFirstSuccessful<SeasonDto[]>([
      `${this.baseUrl}/seasons`,
      `${this.baseUrl}/admin/seasons`
    ]);
  }

  predict(payload: YieldPredictionRequestDto): Observable<YieldPredictionResponseDto> {
    return this.http.post<YieldPredictionResponseDto>(`${this.baseUrl}/yieldprediction/predict`, payload);
  }

  private requestFirstSuccessful<T>(urls: string[]): Observable<T> {
    const [url, ...rest] = urls;

    if (!url) {
      throw new Error('No endpoints available for request.');
    }

    return this.http.get<T>(url).pipe(
      catchError(() => this.requestFirstSuccessful<T>(rest))
    );
  }
}
