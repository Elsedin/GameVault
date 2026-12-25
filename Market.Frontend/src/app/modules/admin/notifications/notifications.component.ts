import { Component, inject, OnInit } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import {
  ListNotificationsQueryDto,
  ListNotificationsRequest,
  NotificationType
} from '../../../api-services/notifications/notifications-api.models';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { UnreadNotificationsService } from '../../../core/services/notifications/unread-notifications.service';
import { ToasterService } from '../../../core/services/toaster.service';

const TYPE_LABEL_KEYS: Record<NotificationType, string> = {
  [NotificationType.PaymentSucceeded]: 'NOTIFICATIONS.TYPE.PAYMENT_SUCCEEDED',
  [NotificationType.PaymentFailed]: 'NOTIFICATIONS.TYPE.PAYMENT_FAILED',
  [NotificationType.RefundApproved]: 'NOTIFICATIONS.TYPE.REFUND_APPROVED',
  [NotificationType.RefundRejected]: 'NOTIFICATIONS.TYPE.REFUND_REJECTED',
  [NotificationType.RefundCompleted]: 'NOTIFICATIONS.TYPE.REFUND_COMPLETED',
  [NotificationType.AcquisitionSubmitted]: 'NOTIFICATIONS.TYPE.ACQUISITION_SUBMITTED',
  [NotificationType.AcquisitionApproved]: 'NOTIFICATIONS.TYPE.ACQUISITION_APPROVED',
  [NotificationType.AcquisitionRejected]: 'NOTIFICATIONS.TYPE.ACQUISITION_REJECTED',
  [NotificationType.LowLicenseStock]: 'NOTIFICATIONS.TYPE.LOW_LICENSE_STOCK'
};

@Component({
  selector: 'app-notifications',
  standalone: false,
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.scss'
})
export class NotificationsComponent
  extends BaseListPagedComponent<ListNotificationsQueryDto, ListNotificationsRequest>
  implements OnInit
{
  private api = inject(NotificationsApiService);
  private unread = inject(UnreadNotificationsService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = ['title', 'body', 'type', 'createdAtUtc', 'status', 'actions'];

  readonly readFilterOptions: { value: 'all' | 'unread' | 'read'; labelKey: string }[] = [
    { value: 'all', labelKey: 'NOTIFICATIONS.FILTER_ALL' },
    { value: 'unread', labelKey: 'NOTIFICATIONS.FILTER_UNREAD' },
    { value: 'read', labelKey: 'NOTIFICATIONS.FILTER_READ' }
  ];

  readFilter: 'all' | 'unread' | 'read' = 'all';
  markingId: number | null = null;

  constructor() {
    super();
    this.request = new ListNotificationsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  typeLabelKey(type: NotificationType): string {
    return TYPE_LABEL_KEYS[type] ?? 'NOTIFICATIONS.TYPE.ACQUISITION_SUBMITTED';
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('NOTIFICATIONS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load notifications error:', err);
      }
    });
  }

  onReadFilterChange(filter: 'all' | 'unread' | 'read'): void {
    this.readFilter = filter;
    this.request.isRead = filter === 'all' ? null : filter === 'read';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  clearFilters(): void {
    this.readFilter = 'all';
    this.request.isRead = null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  get hasFilters(): boolean {
    return this.readFilter !== 'all';
  }

  onMarkRead(item: ListNotificationsQueryDto): void {
    this.mark(item, true);
  }

  onMarkUnread(item: ListNotificationsQueryDto): void {
    this.mark(item, false);
  }

  private mark(item: ListNotificationsQueryDto, isRead: boolean): void {
    if (this.markingId !== null) {
      return;
    }

    this.markingId = item.id;
    const request$ = isRead ? this.api.markRead(item.id) : this.api.markUnread(item.id);

    request$.subscribe({
      next: () => {
        this.markingId = null;
        this.unread.refresh();
        this.loadPagedData();
        this.toaster.success(
          this.translate.instant(isRead ? 'NOTIFICATIONS.MARKED_READ' : 'NOTIFICATIONS.MARKED_UNREAD')
        );
      },
      error: (err) => {
        this.markingId = null;
        this.toaster.error(this.translate.instant('NOTIFICATIONS.DIALOGS.ERROR_MARK'));
        console.error('Mark notification error:', err);
      }
    });
  }
}
