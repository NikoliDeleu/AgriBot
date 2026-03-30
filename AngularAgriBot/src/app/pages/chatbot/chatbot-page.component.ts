import {
  Component,
  OnInit,
  ViewChild,
  ElementRef,
  AfterViewChecked,
  ChangeDetectorRef,
  DestroyRef,
  ViewRef,
  inject
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { marked } from 'marked';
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
  private readonly destroyRef = inject(DestroyRef);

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
    this.chatService.checkStatus().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (res) => {
        this.ollamaAvailable = res.available;
        this.safeDetectChanges();
      },
      error: () => {
        this.ollamaAvailable = false;
        this.safeDetectChanges();
      }
    });
  }

  loadRecentMessages(): void {
    this.chatService.getRecentMessages(30).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (messages) => {
        this.messages = this.normalizeMessages(messages);
        this.shouldScrollToBottom = true;
        this.safeDetectChanges();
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
    this.chatService.getStatistics().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (stats) => {
        this.statistics = stats;
        this.totalMessages = stats.totalMessages;
        this.safeDetectChanges();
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

    this.chatService.getHistory(this.currentPage, 50).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (history) => {
        this.messages = [...this.normalizeMessages(history.messages), ...this.messages];
        this.totalMessages = history.totalMessages;
        this.loadingMore = false;
        this.safeDetectChanges();
        // Keep scroll position after prepending
        setTimeout(() => {
          if (container) {
            container.scrollTop = container.scrollHeight - prevScrollHeight;
          }
        }, 0);
      },
      error: () => {
        this.loadingMore = false;
        this.safeDetectChanges();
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
    this.safeDetectChanges();

    this.chatService.sendMessage(text).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (res) => {
        this.messages.push({
          id: 0,
          message: res.response,
          sender: 'AI',
          timestamp: new Date(res.timestamp)
        });
        this.loading = false;
        this.shouldScrollToBottom = true;
        this.safeDetectChanges();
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
        this.safeDetectChanges();
      }
    });
  }

  clearHistory(): void {
    if (!confirm('Delete your entire chat history?')) return;
    this.chatService.clearHistory().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.messages = [];
        this.statistics = undefined;
        this.totalMessages = 0;
        this.currentPage = 1;
        this.safeDetectChanges();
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

  private safeDetectChanges(): void {
    if (!(this.cdr as ViewRef).destroyed) {
      this.cdr.detectChanges();
    }
  }

  renderMessageHtml(message: string): string {
    const parsed = marked.parse(message ?? '', { gfm: true, breaks: true, async: false });
    return typeof parsed === 'string' ? parsed : message;
  }
}

