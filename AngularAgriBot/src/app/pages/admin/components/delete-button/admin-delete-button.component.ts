import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-admin-delete-button',
  standalone: true,
  template: '<button class="action-btn" type="button" (click)="onDelete()">{{ label }}</button>',
  styles: [
    `
    .action-btn {
      border: 1px solid #1d4ed8;
      color: #fff;
      background: linear-gradient(135deg, #2563eb, #1e40af);
      border-radius: 10px;
      padding: 7px 11px;
      cursor: pointer;
      transition: all .2s ease;
      font: inherit;
    }

    .action-btn:hover {
      transform: translateY(-1px);
      box-shadow: 0 8px 14px rgba(15, 23, 42, .08);
    }
    `
  ]
})
export class AdminDeleteButtonComponent {
  @Input() label = 'Delete';
  @Output() action = new EventEmitter<void>();

  onDelete(): void {
    this.action.emit();
  }
}
