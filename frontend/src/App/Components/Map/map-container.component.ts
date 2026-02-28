import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MapViewComponent } from './map-view.component';
import { Place } from '../../utils/models';

@Component({
  selector: 'app-map-container',
  standalone: true,
  imports: [CommonModule, MapViewComponent],
  styles: [`:host { display: flex; flex: 1; flex-direction: column; overflow: hidden; }`],
  template: `
    <ng-container *ngIf="!selectedPlace">
      <div class="flex flex-col flex-1 items-center justify-center text-center p-8">
        <div class="p-6 bg-zinc-900 rounded-2xl border border-zinc-800 mb-5">
          <svg class="w-16 h-16 text-zinc-700" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
              d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7" />
          </svg>
        </div>
        <h3 class="text-xl font-semibold text-white mb-2">Pilih Lokasi</h3>
        <p class="text-zinc-400 max-w-md leading-relaxed">
          Cari tempat menarik menggunakan chat, lalu pilih salah satu hasil untuk melihat lokasi di peta
        </p>
      </div>
    </ng-container>

    <ng-container *ngIf="selectedPlace">
      <div class="flex flex-col flex-1 overflow-hidden">
        <div class="px-6 py-5 border-b border-zinc-800 bg-zinc-900 flex-shrink-0">
          <div class="flex items-start justify-between gap-4">
            <div class="flex-1 min-w-0">
              <h2 class="text-xl font-bold text-white mb-1 truncate">{{ selectedPlace.name }}</h2>
              <p class="text-sm text-zinc-400 mb-3 line-clamp-2">{{ selectedPlace.description }}</p>
              <p *ngIf="selectedPlace.displayName" class="text-xs text-zinc-500 flex items-start gap-1.5">
                <svg class="w-3.5 h-3.5 flex-shrink-0 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                    d="M17.657 16.657L13.414 20.9a1.998 1.998 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z" />
                </svg>
                <span class="line-clamp-2">{{ selectedPlace.displayName }}</span>
              </p>
            </div>
            <button (click)="close.emit()" class="p-2 hover:bg-zinc-800 rounded-lg transition-colors flex-shrink-0">
              <svg class="w-5 h-5 text-zinc-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
          <button
            (click)="openInGoogleMaps(selectedPlace)"
            class="mt-4 w-full px-4 py-2.5 bg-red-600 hover:bg-red-700 rounded-xl font-medium transition-colors flex items-center justify-center gap-2 text-sm"
          >
            <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                d="M9 20l-5.447-2.724A1 1 0 013 16.382V5.618a1 1 0 011.447-.894L9 7m0 13l6-3m-6 3V7m6 10l4.553 2.276A1 1 0 0021 18.382V7.618a1 1 0 00-.553-.894L15 4m0 13V4m0 0L9 7" />
            </svg>
            Buka di Google Maps
          </button>
        </div>
        <app-map-view [place]="selectedPlace" class="flex-1" />
      </div>
    </ng-container>
  `
})
export class MapContainerComponent {
  @Input() selectedPlace: Place | null = null;
  @Output() close = new EventEmitter<void>();

  openInGoogleMaps(place: Place) {
    const url = `https://www.google.com/maps/search/?api=1&query=${encodeURIComponent(place.displayName || place.name)}`;
    window.open(url, '_blank');
  }
}