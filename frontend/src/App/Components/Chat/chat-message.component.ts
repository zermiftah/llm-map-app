import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PlaceCardComponent } from './place-card.component';
import { Message, Place } from '../../utils/models';

@Component({
  selector: 'app-chat-message',
  standalone: true,
  imports: [CommonModule, PlaceCardComponent],
  template: `
    <div class="flex gap-3" [ngClass]="message.role === 'user' ? 'justify-end' : 'justify-start'">
      <div *ngIf="message.role !== 'user'" class="w-8 h-8 bg-red-600 rounded-lg flex items-center justify-center flex-shrink-0">
        <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
            d="M5 3v4M3 5h4M6 17v4m-2-2h4m5-16l2.286 6.857L21 12l-5.714 2.143L13 21l-2.286-6.857L5 12l5.714-2.143L13 3z" />
        </svg>
      </div>

      <div class="flex flex-col gap-3 max-w-[80%]" [ngClass]="message.role === 'user' ? 'items-end' : 'items-start'">
        <div class="px-4 py-3 rounded-xl"
          [ngClass]="message.role === 'user'
            ? 'bg-red-600 text-white'
            : message.error
            ? 'bg-red-950 border border-red-800 text-red-200'
            : 'bg-zinc-800 border border-zinc-700 text-zinc-100'"
        >
          <p class="text-sm whitespace-pre-wrap leading-relaxed">{{ message.content }}</p>
        </div>

        <div *ngIf="message.places && message.places.length > 0" class="w-full space-y-2.5">
          <app-place-card
            *ngFor="let place of message.places"
            [place]="place"
            [isSelected]="selectedPlace?.name === place.name"
            (onSelect)="selectPlace.emit($event)"
          />
        </div>
      </div>

      <div *ngIf="message.role === 'user'" class="w-8 h-8 bg-zinc-700 rounded-lg flex items-center justify-center flex-shrink-0">
        <svg class="w-5 h-5 text-zinc-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
            d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.03 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.03-8 9-8s9 3.582 9 8z" />
        </svg>
      </div>
    </div>
  `
})
export class ChatMessageComponent {
  @Input() message!: Message;
  @Input() selectedPlace: Place | null = null;
  @Output() selectPlace = new EventEmitter<Place>();
}