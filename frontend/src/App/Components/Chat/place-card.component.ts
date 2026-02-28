import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Place } from '../../utils/models';

@Component({
  selector: 'app-place-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <button
      (click)="onSelect.emit(place)"
      class="w-full p-3 rounded-lg border text-left transition-all"
      [ngClass]="isSelected
        ? 'bg-red-600 border-red-500 text-white'
        : 'bg-zinc-800 border-zinc-700 text-zinc-100 hover:border-red-600'"
    >
      <div class="flex items-start gap-2">
        <svg class="w-5 h-5 flex-shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
            d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 11a3 3 0 11-6 0 3 3 0 016 0z" />
        </svg>
        <div class="flex-1 min-w-0">
          <p class="font-semibold text-sm truncate">{{ place.name }}</p>
          <p class="text-xs opacity-80 mt-1 line-clamp-2">{{ place.description }}</p>
          <p *ngIf="place.address" class="text-xs opacity-60 mt-1 truncate">
            {{ place.address?.road || place.address?.suburb || place.address?.city }}
          </p>
        </div>
      </div>
    </button>
  `
})
export class PlaceCardComponent {
  @Input() place!: Place;
  @Input() isSelected = false;
  @Output() onSelect = new EventEmitter<Place>();
}