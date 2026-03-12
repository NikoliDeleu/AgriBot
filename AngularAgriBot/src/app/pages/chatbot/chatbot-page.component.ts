import { Component, OnInit, ViewChild, ElementRef, AfterViewChecked, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  ChatbotService,
  ChatMessageDto,
  ChatStatisticsResponse
} from '../../core/services/chatbot.service';

@Component({
  selector: 'app-chatbot-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chatbot-page.component.html',
  styleUrl: './chatbot-page.component.css'
})
export class ChatbotPageComponent implements OnInit, AfterViewChecked {
  @ViewChild('messagesContainer') private messagesContainer!: ElementRef<HTMLDivElement>;

  messages: ChatMessageDto[] = [];
  userInput = '';
  loading = false;
  ollamaAvailable: boolean | null = null;
  statistics?: ChatStatisticsResponse;
  totalMessages = 0;
  loadingMore = false;
  showStats = false;
  private currentPage = 1;
  private shouldScrollToBottom = true;

  constructor(
    private readonly chatService: ChatbotService,
    private readonly cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.checkStatus();
    this.loadRecentMessages();
  }

  ngAfterViewChecked(): void {
    if (this.shouldScrollToBottom) {
      this.scrollToBottom();
      this.shouldScrollToBottom = false;
    }
  }

  private scrollToBottom(): void {
    try {
      const el = this.messagesContainer?.nativeElement;
      if (el) el.scrollTop = el.scrollHeight;
    } catch { /* ignore */ }
  }

  checkStatus(): void {
    this.chatService.checkStatus().subscribe({
      next: (res) => {
        this.ollamaAvailable = res.available;
        this.cdr.detectChanges();
      },
      error: () => {
        this.ollamaAvailable = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadRecentMessages(): void {
    this.chatService.getRecentMessages(30).subscribe({
      next: (messages) => {
        this.messages = this.normalizeMessages(messages);
        this.shouldScrollToBottom = true;
        this.cdr.detectChanges();
        this.loadStatistics();
      },
      error: () => {}
    });
  }

  private normalizeMessages(messages: ChatMessageDto[]): ChatMessageDto[] {
    return messages.map((message) => ({
      ...message,
      timestamp: new Date(message.timestamp)
    }));
  }

  loadStatistics(): void {
    this.chatService.getStatistics().subscribe({
      next: (stats) => {
        this.statistics = stats;
        this.totalMessages = stats.totalMessages;
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  loadMoreHistory(): void {
    if (this.loadingMore) return;
    this.loadingMore = true;
    this.currentPage++;
    const container = this.messagesContainer?.nativeElement;
    const prevScrollHeight = container?.scrollHeight ?? 0;

    this.chatService.getHistory(this.currentPage, 50).subscribe({
      next: (history) => {
        this.messages = [...this.normalizeMessages(history.messages), ...this.messages];
        this.totalMessages = history.totalMessages;
        this.loadingMore = false;
        this.cdr.detectChanges();
        // Keep scroll position after prepending
        setTimeout(() => {
          if (container) {
            container.scrollTop = container.scrollHeight - prevScrollHeight;
          }
        }, 0);
      },
      error: () => {
        this.loadingMore = false;
        this.cdr.detectChanges();
      }
    });
  }

  sendMessage(): void {
    const text = this.userInput.trim();
    if (!text || this.loading) return;

    this.messages.push({ id: 0, message: text, sender: 'User', timestamp: new Date() });
    this.userInput = '';
    this.loading = true;
    this.shouldScrollToBottom = true;
    this.cdr.detectChanges();

    this.chatService.sendMessage(text).subscribe({
      next: (res) => {
        this.messages.push({
          id: 0,
          message: res.response,
          sender: 'AI',
          timestamp: new Date(res.timestamp)
        });
        this.loading = false;
        this.shouldScrollToBottom = true;
        this.cdr.detectChanges();
        this.loadRecentMessages();
        this.loadStatistics();
      },
      error: () => {
        this.messages.push({
          id: 0,
          message: 'Could not get a response. Please try again.',

          sender: 'AI',
          timestamp: new Date()
        });
        this.loading = false;
        this.shouldScrollToBottom = true;
        this.cdr.detectChanges();
      }
    });
  }

  clearHistory(): void {
    if (!confirm('Delete your entire chat history?')) return;
    this.chatService.clearHistory().subscribe({
      next: () => {
        this.messages = [];
        this.statistics = undefined;
        this.totalMessages = 0;
        this.currentPage = 1;
        this.cdr.detectChanges();
      },
      error: () => {}
    });
  }

  onKeyDown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.sendMessage();
    }
  }

  toggleStats(): void {
    this.showStats = !this.showStats;
    if (this.showStats) this.loadStatistics();
  }

  get canLoadMore(): boolean {
    return this.messages.length < this.totalMessages;
  }

  trackById(_: number, msg: ChatMessageDto): number {
    return msg.id;
  }

  renderMessageHtml(message: string): string {
    const escaped = message
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;');

    return escaped
      .replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>')
      .replace(/\n/g, '<br>');
  }
}

