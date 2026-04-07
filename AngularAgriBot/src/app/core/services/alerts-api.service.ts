import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AlertDto, MarkAlertAsReadResponseDto } from '../dto/alerts.dto';

@Injectable({ providedIn: 'root' })
export class AlertsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Alerts`;

  constructor(private readonly http: HttpClient) {}

  getUserAlerts(): Observable<AlertDto[]> {
    return this.http.get<AlertDto[]>(this.baseUrl);
  }

  markAsRead(id: number): Observable<MarkAlertAsReadResponseDto> {
    return this.http.put<MarkAlertAsReadResponseDto>(`${this.baseUrl}/${id}/read`, {});
  }
}