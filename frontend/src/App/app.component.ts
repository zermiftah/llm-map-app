import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SidebarComponent } from './components/layout/sidebar.component';
import { MapContainerComponent } from './components/map/map-container.component';
import { ChatService } from './services/chat.service';
import { LocationService } from './services/location.service';
import { Place } from './utils/models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, SidebarComponent, MapContainerComponent],
  styles: [`
    :host {
      display: flex;
      width: 100%;
      height: 100vh;
      max-height: 100vh;
      overflow: hidden;
    }
  `],
  template: `
    <div class="flex w-full h-screen max-h-screen overflow-hidden bg-zinc-950 text-zinc-100">
      <app-sidebar
        [location]="locationService.location()"
        [locationLoading]="locationService.loading()"
        [messages]="chatService.messages()"
        [chatLoading]="chatService.loading()"
        [selectedPlace]="selectedPlace()"
        (selectPlace)="selectedPlace.set($event)"
        (sendMessage)="handleSendMessage($event)"
        (selectQuery)="handleSendMessage($event)"
      />
      <div class="hidden lg:flex flex-1 flex-col bg-zinc-950 overflow-hidden">
        <app-map-container
          [selectedPlace]="selectedPlace()"
          (close)="selectedPlace.set(null)"
        />
      </div>
    </div>
  `
})
export class AppComponent {
  selectedPlace = signal<Place | null>(null);

  constructor(
    public chatService: ChatService,
    public locationService: LocationService
  ) {}

  async handleSendMessage(content: string) {
    const aiMessage = await this.chatService.sendMessage(content, this.locationService.location());
    if (aiMessage?.places && aiMessage.places.length > 0) {
      this.selectedPlace.set(aiMessage.places[0]);
    }
  }
}