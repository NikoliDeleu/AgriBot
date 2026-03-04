import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CropRecommendationItemDto,
  CropRecommendationRequestDto
} from '../dto/crop-recommendation.dto';

@Injectable({ providedIn: 'root' })
export class CropRecommendationApiService {
  private readonly baseUrl = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  recommendCategorized(
    payload: CropRecommendationRequestDto
  ): Observable<CropRecommendationItemDto[]> {
    return this.http.post<CropRecommendationItemDto[]>(
      `${this.baseUrl}/croprecommendation/recommend`,
      payload
    );
  }
}