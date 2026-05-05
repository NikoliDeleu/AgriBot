import {
  afterNextRender,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  signal,
  viewChild
} from '@angular/core';
import { NgOptimizedImage } from '@angular/common';

@Component({
  selector: 'app-about-page',
  imports: [NgOptimizedImage],
  templateUrl: './about-page.component.html',
  styleUrl: './about-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class AboutPageComponent implements OnDestroy {
  private readonly techTextRef = viewChild<ElementRef<HTMLElement>>('techText');
  readonly visualCardHeight = signal<number | null>(null);

  private readonly desktopBreakpoint =
    typeof window !== 'undefined' ? window.matchMedia('(max-width: 960px)') : null;
  private readonly onViewportChange = () => this.syncVisualCardHeight();

  private resizeObserver?: ResizeObserver;

  constructor() {
    this.desktopBreakpoint?.addEventListener('change', this.onViewportChange);

    afterNextRender(() => {
      const techText = this.techTextRef()?.nativeElement;
      if (!techText || typeof ResizeObserver === 'undefined') {
        return;
      }

      this.resizeObserver = new ResizeObserver(() => this.syncVisualCardHeight());
      this.resizeObserver.observe(techText);
      this.syncVisualCardHeight();
    });
  }

  ngOnDestroy(): void {
    this.resizeObserver?.disconnect();
    this.desktopBreakpoint?.removeEventListener('change', this.onViewportChange);
  }

  private syncVisualCardHeight(): void {
    const techText = this.techTextRef()?.nativeElement;
    if (!techText || this.desktopBreakpoint?.matches) {
      this.visualCardHeight.set(null);
      return;
    }

    const textHeight = Math.ceil(techText.getBoundingClientRect().height);
    this.visualCardHeight.set(Math.min(textHeight, 360));
  }
}
