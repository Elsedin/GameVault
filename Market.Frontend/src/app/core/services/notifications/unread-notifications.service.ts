import { inject, Injectable, signal } from '@angular/core';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';

/**
 * Unread notification count for the admin bell.
 * The API service stays a thin HTTP layer; this holds the badge state.
 */
@Injectable({
  providedIn: 'root'
})
export class UnreadNotificationsService {
  private api = inject(NotificationsApiService);
  private readonly _count = signal(0);

  readonly count = this._count.asReadonly();

  refresh(): void {
    this.api.unreadCount().subscribe({
      next: (dto) => this._count.set(dto.count),
      error: () => this._count.set(0)
    });
  }
}
