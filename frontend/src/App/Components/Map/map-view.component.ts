import { Component, Input, OnChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { Place } from '../../utils/models';
import { MAP_CONFIG } from '../../utils/constants';

@Component({
  selector: 'app-map-view',
  standalone: true,
  imports: [CommonModule],
  styles: [`
    :host {
      display: flex;
      flex: 1;
      min-height: 0;
      overflow: hidden;
    }
    iframe {
      width: 100%;
      height: 100%;
      border: none;
      display: block;
    }
  `],
  template: `
    <iframe
      *ngIf="mapUrl"
      [src]="mapUrl"
      title="Map"
      loading="lazy"
    ></iframe>
  `
})
export class MapViewComponent implements OnChanges {
  @Input() place!: Place;
  mapUrl: SafeResourceUrl | null = null;

  constructor(private sanitizer: DomSanitizer) {}

  ngOnChanges() {
    if (this.place) {
      const { lat, lon } = this.place;
      const { markerOffset } = MAP_CONFIG;
      const url = `https://www.openstreetmap.org/export/embed.html?bbox=${lon - markerOffset},${lat - markerOffset},${lon + markerOffset},${lat + markerOffset}&layer=mapnik&marker=${lat},${lon}`;
      this.mapUrl = this.sanitizer.bypassSecurityTrustResourceUrl(url);
    }
  }
}