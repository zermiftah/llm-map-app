import { Component, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SUGGESTED_QUERIES } from '../../utils/constants';

@Component({
  selector: 'app-empty-state',
  standalone: true,
  imports: [CommonModule],
  styles: [`
    :host {
      display: flex;
      flex-direction: column;
      flex: 1;
      min-height: 0;
    }
  `],
  template: `
    <div class="flex flex-col items-center justify-center flex-1 text-center px-6 py-8">
      <div class="p-4 bg-zinc-800 rounded-full mb-5">
        <svg class="w-8 h-8 text-red-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
            d="M5 3v4M3 5h4M6 17v4m-2-2h4m5-16l2.286 6.857L21 12l-5.714 2.143L13 21l-2.286-6.857L5 12l5.714-2.143L13 3z" />
        </svg>
      </div>
      <h3 class="text-lg font-semibold text-white mb-2">Mulai Pencarian Anda</h3>
      <p class="text-sm text-zinc-400 mb-8 max-w-xs leading-relaxed">
        Tanyakan tempat makan, cafe, wisata, atau tempat menarik lainnya di sekitar Anda
      </p>
      <div class="flex flex-col gap-2 w-full max-w-xs">
        <button
          *ngFor="let query of queries"
          (click)="selectQuery.emit(query.text)"
          class="w-full px-4 py-3 bg-zinc-800 hover:bg-zinc-700 active:bg-zinc-600 rounded-xl text-sm text-left border border-zinc-700 hover:border-zinc-600 transition-all duration-150 text-zinc-100"
        >
          <span class="mr-2">{{ query.icon }}</span>{{ query.text }}
        </button>
      </div>
    </div>
  `
})
export class EmptyStateComponent {
  @Output() selectQuery = new EventEmitter<string>();
  queries = SUGGESTED_QUERIES;
}