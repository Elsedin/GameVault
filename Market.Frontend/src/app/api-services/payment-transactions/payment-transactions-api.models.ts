import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/** Matches Market.Domain.Entities.Sales.PaymentTransactionStatus */
export enum PaymentTransactionStatus {
  Pending = 1,
  Succeeded = 2,
  Failed = 3,
  Cancelled = 4
}

export class ListPaymentTransactionsRequest extends BasePagedQuery {
  search?: string | null;
  status?: PaymentTransactionStatus | null;
  currencyCode?: string | null;
  sortBy?: string | null;
  sortDesc?: boolean | null;
}

export interface ListPaymentTransactionsQueryDto {
  id: number;
  orderId: number;
  orderNumber: string | null;
  userId: number;
  userEmail: string | null;
  provider: string;
  providerPaymentId: string | null;
  status: PaymentTransactionStatus;
  currencyCode: string;
  amount: number;
  exchangeRateUsed: number;
  amountBam: number;
  failureReason: string | null;
  createdAtUtc: string;
  completedAtUtc: string | null;
}

export interface GetPaymentTransactionByIdQueryDto extends ListPaymentTransactionsQueryDto {
  modifiedAtUtc: string | null;
}

export type ListPaymentTransactionsResponse = PageResult<ListPaymentTransactionsQueryDto>;

export interface CreatePaymentTransactionCommand {
  orderId: number;
  userId?: number | null;
  provider: string;
  providerPaymentId?: string | null;
  status: PaymentTransactionStatus;
  currencyCode: string;
  amount: number;
  exchangeRateUsed: number;
  amountBam: number;
  failureReason?: string | null;
  completedAtUtc?: string | null;
}

export interface UpdatePaymentTransactionCommand {
  orderId: number;
  userId?: number | null;
  provider: string;
  providerPaymentId?: string | null;
  status: PaymentTransactionStatus;
  currencyCode: string;
  amount: number;
  exchangeRateUsed: number;
  amountBam: number;
  failureReason?: string | null;
  completedAtUtc?: string | null;
}

export interface PaymentTransactionReportRequest {
  id?: number | null;
  dateFrom?: string | null;
  dateTo?: string | null;
}
