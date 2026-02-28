import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { API_URL } from '../utils/constants';
import { Message, Location } from '../utils/models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  async detectLocation(): Promise<any> {
    return firstValueFrom(this.http.get<any>(`${API_URL}/detect-location`));
  }

  async sendMessage(message: string, context: Message[], userLocation: Location | null): Promise<any> {
    return firstValueFrom(this.http.post<any>(`${API_URL}/chat`, {
      message,
      context: context.slice(-6),
      userLocation
    }));
  }
}