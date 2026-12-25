import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/** Matches Market.Domain.Entities.Notifications.NotificationType */
export enum NotificationType {
  PaymentSucceeded = 1,
  PaymentFailed = 2,
  RefundApproved = 3,
  RefundRejected = 4,
  RefundCompleted = 5,
  AcquisitionSubmitted = 6,
  AcquisitionApproved = 7,
  AcquisitionRejected = 8,
  LowLicenseStock = 9
}

export class ListNotificationsRequest extends BasePagedQuery {
  isRead?: boolean | null;
}

export interface ListNotificationsQueryDto {
  id: number;
  title: string;
  body: string;
  type: NotificationType;
  relatedEntityType: string | null;
  relatedEntityId: number | null;
  isRead: boolean;
  readAtUtc: string | null;
  createdAtUtc: string;
}

export type ListNotificationsResponse = PageResult<ListNotificationsQueryDto>;

export interface GetUnreadNotificationCountQueryDto {
  count: number;
}
