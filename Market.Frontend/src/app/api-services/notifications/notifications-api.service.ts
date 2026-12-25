import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetUnreadNotificationCountQueryDto,
  ListNotificationsRequest,
  ListNotificationsResponse
} from './notifications-api.models';

@Injectable({
  providedIn: 'root'
})
export class NotificationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Notifications`;
  private http = inject(HttpClient);

  list(request?: ListNotificationsRequest): Observable<ListNotificationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListNotificationsResponse>(this.baseUrl, { params });
  }

  unreadCount(): Observable<GetUnreadNotificationCountQueryDto> {
    return this.http.get<GetUnreadNotificationCountQueryDto>(`${this.baseUrl}/unread-count`);
  }

  markRead(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/read`, {});
  }

  markUnread(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/unread`, {});
  }
}
