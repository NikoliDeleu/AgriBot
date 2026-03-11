import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CurrentUserInfoDto,
  NotificationSubscriptionStatusDto,
  UserHistoryItemDto,
  UserHistoryPagedResponseDto
} from '../dto/user-history.dto';

@Injectable({ providedIn: 'root' })
export class UserHistoryService {
  private readonly apiBase = environment.apiUrl;
  private readonly historyBase = `${this.apiBase}/userhistory`;

  constructor(private readonly http: HttpClient) {}

  getMapRecommendations(pageNumber = 1, pageSize = 100): Observable<UserHistoryItemDto[]> {
    return this.getMyHistory(pageNumber, pageSize).pipe(
      map((response) => this.filterByActionType(response.items, ['MapReport']))
    );
  }

  getPredictions(pageNumber = 1, pageSize = 100): Observable<UserHistoryItemDto[]> {
    return this.getMyHistory(pageNumber, pageSize).pipe(
      map((response) => this.filterByActionType(response.items, ['YieldPrediction']))
    );
  }

  getMessages(pageNumber = 1, pageSize = 100): Observable<UserHistoryItemDto[]> {
    return this.getMyHistory(pageNumber, pageSize).pipe(
      map((response) => this.filterByActionType(response.items, ['ChatMessage']))
    );
  }

  getMyHistory(pageNumber = 1, pageSize = 20): Observable<UserHistoryPagedResponseDto> {
    const normalizedPageNumber = Math.max(1, Math.floor(pageNumber));
    const normalizedPageSize = Math.min(100, Math.max(1, Math.floor(pageSize)));
    const url = `${this.historyBase}/me?pageNumber=${normalizedPageNumber}&pageSize=${normalizedPageSize}`;

    return this.http.get<UserHistoryPagedResponseDto>(url).pipe(
      map((response) => ({
        ...response,
        items: this.sortByDate(response.items ?? [])
      }))
    );
  }

  getCurrentUserInfo(): Observable<CurrentUserInfoDto> {
    return this.http.get<CurrentUserInfoDto>(`${this.historyBase}/me/info`);
  }

  getSubscriptionStatus(): Observable<NotificationSubscriptionStatusDto> {
    return this.http.get<NotificationSubscriptionStatusDto>(`${this.apiBase}/emailsubscription/status`);
  }

  subscribeToNotifications(): Observable<NotificationSubscriptionStatusDto> {
    return this.http.post<NotificationSubscriptionStatusDto>(`${this.apiBase}/emailsubscription/subscribe`, {});
  }

  unsubscribeFromNotifications(): Observable<NotificationSubscriptionStatusDto> {
    return this.http.post<NotificationSubscriptionStatusDto>(`${this.apiBase}/emailsubscription/unsubscribe`, {});
  }

  private filterByActionType(items: UserHistoryItemDto[], actionTypes: string[]): UserHistoryItemDto[] {
    const normalizedTypes = new Set(actionTypes.map((type) => type.toLowerCase()));

    return this.sortByDate(
      items.filter((item) => normalizedTypes.has((item.actionType ?? '').toLowerCase()))
    );
  }

  private sortByDate(items: UserHistoryItemDto[]): UserHistoryItemDto[] {
    return [...items].sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
  }
}
