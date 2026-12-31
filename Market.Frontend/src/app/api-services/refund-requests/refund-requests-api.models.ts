import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/** Matches Market.Domain.Entities.Sales.RefundRequestStatus */
export enum RefundRequestStatus {
  Pending = 1,
  Approved = 2,
  Rejected = 3,
  Completed = 4
}

export class ListRefundRequestsRequest extends BasePagedQuery {
  search?: string | null;
  status?: RefundRequestStatus | null;
  sortBy?: string | null;
  sortDesc?: boolean | null;
}

export interface RefundRequestDto {
  id: number;
  orderId: number;
  orderNumber: string | null;
  userId: number;
  userEmail: string | null;
  paymentTransactionId: number;
  reason: string;
  status: RefundRequestStatus;
  requestedAtUtc: string;
  reviewedAtUtc: string | null;
  reviewComment: string | null;
  refundCurrencyCode: string;
  refundAmount: number;
  exchangeRateUsed: number;
  providerRefundId: string | null;
  completedAtUtc: string | null;
}

export type ListRefundRequestsResponse = PageResult<RefundRequestDto>;

export interface CreateRefundRequestCommand {
  orderId: number;
  reason: string;
}

export interface RefundRequestReportRequest {
  id?: number | null;
  dateFrom?: string | null;
  dateTo?: string | null;
}
