import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from './auth.service';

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

interface ChatRequestMessageDto {
  role: 'user' | 'assistant';
  content: string;
}

interface ChatRequestDto {
  userId?: string;
  sessionId?: string;
  messages: ChatRequestMessageDto[];
}

interface ChatSendApiResponse {
  response?: string;
  timestamp?: string | Date;
  message?: {
    content?: string;
    timestamp?: string | Date;
  };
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
  private readonly sessionKey = 'agrisense_chat_session_id';

  constructor(
    private readonly http: HttpClient,
    private readonly authService: AuthService
  ) {}

  sendMessage(message: string): Observable<ChatResponse> {
    const payload: ChatRequestDto = {
      userId: this.authService.getUserId() ?? undefined,
      sessionId: this.getOrCreateSessionId(),
      messages: [{ role: 'user', content: message }]
    };

    return this.http.post<ChatSendApiResponse>(`${this.apiUrl}/send`, payload).pipe(
      map((response) => this.mapChatResponse(response)),
      catchError(() =>
        this.http.post<ChatSendApiResponse>(this.apiUrl, { message }).pipe(
          map((response) => this.mapChatResponse(response))
        )
      )
    );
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

  private mapChatResponse(response: ChatSendApiResponse): ChatResponse {
    const content = response.message?.content ?? response.response ?? '';
    const timestamp = response.message?.timestamp ?? response.timestamp ?? new Date();

    return {
      response: content,
      timestamp: new Date(timestamp)
    };
  }

  private getOrCreateSessionId(): string {
    const existing = localStorage.getItem(this.sessionKey);

    if (existing && existing.trim()) {
      return existing;
    }

    const created = this.createSessionId();
    localStorage.setItem(this.sessionKey, created);
    return created;
  }

  private createSessionId(): string {
    if (typeof crypto !== 'undefined' && typeof crypto.randomUUID === 'function') {
      return crypto.randomUUID();
    }

    return `session-${Date.now()}`;
  }
}
