import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from './header.component';
import { ChatContainerComponent } from '../chat/chat-container.component';
import { ChatInputComponent } from '../chat/chat-input.component';
import { Message, Location, Place } from '../../utils/models';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, HeaderComponent, ChatContainerComponent, ChatInputComponent],
  styles: [`
    :host {
      display: flex;
      flex-direction: column;
      width: 100%;
      max-width: 384px;
      height: 100vh;
      max-height: 100vh;
      overflow: hidden;
      flex-shrink: 0;
    }
    @media (max-width: 1024px) {
      :host { max-width: 100%; }
    }
  `],
  template: `
    <div class="flex flex-col h-full overflow-hidden border-r border-zinc-800 bg-zinc-900">
      <!-- Header: fixed height -->
      <app-header [location]="location" [locationLoading]="locationLoading" />

      <!-- Chat area: grows to fill remaining space, scrollable inside -->
      <div class="flex flex-col flex-1 min-h-0">
        <app-chat-container
          [messages]="messages"
          [loading]="chatLoading"
          [selectedPlace]="selectedPlace"
          (selectPlace)="selectPlace.emit($event)"
          (selectQuery)="selectQuery.emit($event)"
        />
      </div>

      <!-- Input: fixed at bottom -->
      <app-chat-input [disabled]="chatLoading" (submitMessage)="sendMessage.emit($event)" />
    </div>
  `
})
export class SidebarComponent {
  @Input() location: Location | null = null;
  @Input() locationLoading = false;
  @Input() messages: Message[] = [];
  @Input() chatLoading = false;
  @Input() selectedPlace: Place | null = null;
  @Output() selectPlace = new EventEmitter<Place>();
  @Output() sendMessage = new EventEmitter<string>();
  @Output() selectQuery = new EventEmitter<string>();
}