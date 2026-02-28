import { Injectable, signal } from '@angular/core';
import { ApiService } from './api.service';
import { Message, Location } from '../utils/models';

@Injectable({ providedIn: 'root' })
export class ChatService {
  messages = signal<Message[]>([]);
  loading = signal(false);

  constructor(private api: ApiService) {}

  async sendMessage(content: string, userLocation: Location | null): Promise<Message | null> {
    if (!content.trim() || this.loading()) return null;

    const userMessage: Message = { role: 'user', content };
    this.messages.update(msgs => [...msgs, userMessage]);
    this.loading.set(true);

    try {
      const data = await this.api.sendMessage(content, this.messages(), userLocation);
      const aiMessage: Message = {
        role: 'assistant',
        content: data.response,
        places: data.places || []
      };
      this.messages.update(msgs => [...msgs, aiMessage]);
      return aiMessage;
    } catch {
      const errorMessage: Message = {
        role: 'assistant',
        content: 'Maaf, terjadi kesalahan. Pastikan backend sedang berjalan.',
        error: true
      };
      this.messages.update(msgs => [...msgs, errorMessage]);
      return null;
    } finally {
      this.loading.set(false);
    }
  }
}