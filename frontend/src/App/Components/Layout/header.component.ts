import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Location } from '../../utils/models';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  styles: [`
    :host { display: block; flex-shrink: 0; }
  `],
  template: `
    <div class="px-5 py-4 border-b border-zinc-800 bg-gradient-to-br from-zinc-900 to-zinc-950">
      <!-- Brand row -->
      <div class="flex items-center gap-3">
        <div class="p-2 bg-red-600 rounded-lg flex-shrink-0">
          <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
              d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7" />
          </svg>
        </div>
        <div>
          <h1 class="text-base font-bold text-white leading-tight">Local Finder</h1>
          <p class="text-xs text-zinc-400">AI-Powered Location Search</p>
        </div>
      </div>

      <!-- Location row -->
      <div *ngIf="locationLoading" class="mt-3 px-3 py-2.5 bg-zinc-800 rounded-lg border border-zinc-700 flex items-center gap-2">
        <svg class="w-3.5 h-3.5 text-zinc-400 animate-spin flex-shrink-0" fill="none" viewBox="0 0 24 24">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8H4z"></path>
        </svg>
        <span class="text-xs text-zinc-400">Mendeteksi lokasi...</span>
      </div>

      <div *ngIf="!locationLoading && location" class="mt-3 px-3 py-2.5 bg-zinc-800 rounded-lg border border-zinc-700">
        <div class="flex items-center gap-2">
          <svg class="w-3.5 h-3.5 text-red-500 flex-shrink-0" fill="currentColor" viewBox="0 0 24 24">
            <path d="M12 2C8.13 2 5 5.13 5 9c0 5.25 7 13 7 13s7-7.75 7-13c0-3.87-3.13-7-7-7zm0 9.5c-1.38 0-2.5-1.12-2.5-2.5S10.62 6.5 12 6.5s2.5 1.12 2.5 2.5S13.38 11.5 12 11.5z"/>
          </svg>
          <div class="min-w-0">
            <p class="text-sm font-medium text-white truncate leading-tight">{{ location.city }}, {{ location.region }}</p>
            <p class="text-xs text-zinc-400">{{ location.country }}</p>
          </div>
        </div>
      </div>
    </div>
  `
})
export class HeaderComponent {
  @Input() location: Location | null = null;
  @Input() locationLoading = false;
}