import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-chat-input',
  standalone: true,
  imports: [CommonModule, FormsModule],
  styles: [`:host { display: block; flex-shrink: 0; }`],
  template: `
    <div class="px-4 py-3 border-t border-zinc-800 bg-zinc-900">
      <div class="flex gap-2 items-center">
        <input
          type="text"
          [(ngModel)]="input"
          (keydown.enter)="handleSubmit()"
          placeholder="Cari tempat menarik..."
          class="flex-1 px-4 py-2.5 bg-zinc-800 border border-zinc-700 rounded-xl text-sm text-white placeholder-zinc-500 focus:outline-none focus:border-red-600 focus:ring-1 focus:ring-red-600 transition-colors"
          [disabled]="disabled"
        />
        <button
          (click)="handleSubmit()"
          [disabled]="disabled || !input.trim()"
          class="w-10 h-10 flex-shrink-0 bg-red-600 hover:bg-red-700 disabled:bg-zinc-700 disabled:cursor-not-allowed rounded-xl transition-colors flex items-center justify-center"
        >
          <svg class="w-4 h-4 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
              d="M12 19l9 2-9-18-9 18 9-2zm0 0v-8" />
          </svg>
        </button>
      </div>
    </div>
  `
})
export class ChatInputComponent {
  @Input() disabled = false;
  @Output() submitMessage = new EventEmitter<string>();
  input = '';

  handleSubmit() {
    if (this.input.trim() && !this.disabled) {
      this.submitMessage.emit(this.input);
      this.input = '';
    }
  }
}