import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface ChatMessageDto {
  id: number;
  message: string;
  sender: 'User' | 'AI';
  timestamp: Date;
}

export interface ChatResponse {
  response: string;
  timestamp: Date;
}

export interface ChatHistoryResponse {
  messages: ChatMessageDto[];
  totalMessages: number;
  firstMessageDate?: Date;
  lastMessageDate?: Date;
}

export interface ChatStatisticsResponse {
  totalMessages: number;
  userMessages: number;
  aiMessages: number;
  firstChatDate?: Date;
  lastChatDate?: Date;
  conversationsToday: number;
  conversationsThisWeek: number;
}

@Injectable({ providedIn: 'root' })
export class ChatbotService {
  private readonly apiUrl = `${environment.apiUrl}/chat`;

  constructor(private readonly http: HttpClient) {}

  sendMessage(message: string): Observable<ChatResponse> {
    return this.http.post<ChatResponse>(this.apiUrl, { message });
  }

  checkStatus(): Observable<{ available: boolean; message: string }> {
    return this.http.get<{ available: boolean; message: string }>(`${this.apiUrl}/status`);
  }

  getHistory(page = 1, size = 50): Observable<ChatHistoryResponse> {
    return this.http.get<ChatHistoryResponse>(
      `${this.apiUrl}/history?pageNumber=${page}&pageSize=${size}`
    );
  }

  getRecentMessages(count = 20): Observable<ChatMessageDto[]> {
    return this.http.get<ChatMessageDto[]>(`${this.apiUrl}/recent?count=${count}`);
  }

  getStatistics(): Observable<ChatStatisticsResponse> {
    return this.http.get<ChatStatisticsResponse>(`${this.apiUrl}/statistics`);
  }

  clearHistory(): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/history`);
  }
}
