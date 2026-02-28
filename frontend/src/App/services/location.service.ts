import { Injectable, signal } from '@angular/core';
import { ApiService } from './api.service';
import { Location } from '../utils/models';

@Injectable({ providedIn: 'root' })
export class LocationService {
  location = signal<Location | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  constructor(private api: ApiService) {
    this.detectLocation();
  }

  async detectLocation() {
    try {
      this.loading.set(true);
      this.error.set(null);
      const data = await this.api.detectLocation();
      if (data.success) {
        this.location.set(data.location);
      } else {
        throw new Error('Location detection failed');
      }
    } catch (err: any) {
      this.error.set(err.message);
    } finally {
      this.loading.set(false);
    }
  }
}