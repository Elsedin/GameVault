import { OrderStatusType } from '../orders/orders-api.models';
import { PaymentTransactionStatus } from '../payment-transactions/payment-transactions-api.models';

/**
 * Response for POST /Payments/orders/{orderId}
 * Corresponds to: StartOrderPaymentCommandDto.cs
 */
export interface StartOrderPaymentCommandDto {
  transactionId: number;
  orderId: number;
  clientSecret: string;
  publishableKey: string;
  amount: number;
  currencyCode: string;
}

/**
 * Response for POST /Payments/{transactionId}/confirm
 * Corresponds to: ConfirmOrderPaymentCommandDto.cs
 */
export interface ConfirmOrderPaymentCommandDto {
  transactionId: number;
  orderId: number;
  transactionStatus: PaymentTransactionStatus;
  orderStatus: OrderStatusType;
  stripeStatus: string;
}
