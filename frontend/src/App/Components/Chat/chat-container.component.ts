import { Component, Input, Output, EventEmitter, AfterViewChecked, ElementRef, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ChatMessageComponent } from './chat-message.component';
import { LoadingSpinnerComponent } from '../common/loading-spinner.component';
import { EmptyStateComponent } from '../common/empty-state.component';
import { Message, Place } from '../../utils/models';

@Component({
  selector: 'app-chat-container',
  standalone: true,
  imports: [CommonModule, ChatMessageComponent, LoadingSpinnerComponent, EmptyStateComponent],
  styles: [`
    :host {
      display: flex;
      flex-direction: column;
      flex: 1;
      min-height: 0;
      overflow: hidden;
    }
    .scroll-area {
      flex: 1;
      overflow-y: auto;
      overflow-x: hidden;
    }
    .scroll-area::-webkit-scrollbar {
      width: 4px;
    }
    .scroll-area::-webkit-scrollbar-track {
      background: transparent;
    }
    .scroll-area::-webkit-scrollbar-thumb {
      background: #3f3f46;
      border-radius: 2px;
    }
  `],
  template: `
    <!-- Empty state: fills full height centered -->
    <div *ngIf="messages.length === 0" class="scroll-area flex flex-col">
      <app-empty-state
        (selectQuery)="selectQuery.emit($event)"
        class="flex flex-col flex-1"
      />
    </div>

    <!-- Messages: scrollable area -->
    <div *ngIf="messages.length > 0" class="scroll-area p-4 space-y-6">
      <app-chat-message
        *ngFor="let msg of messages"
        [message]="msg"
        [selectedPlace]="selectedPlace"
        (selectPlace)="selectPlace.emit($event)"
      />
      <app-loading-spinner *ngIf="loading" />
      <div #scrollAnchor></div>
    </div>
  `
})
export class ChatContainerComponent implements AfterViewChecked {
  @Input() messages: Message[] = [];
  @Input() loading = false;
  @Input() selectedPlace: Place | null = null;
  @Output() selectPlace = new EventEmitter<Place>();
  @Output() selectQuery = new EventEmitter<string>();
  @ViewChild('scrollAnchor') scrollAnchor?: ElementRef;

  ngAfterViewChecked() {
    this.scrollAnchor?.nativeElement?.scrollIntoView({ behavior: 'smooth' });
  }
}