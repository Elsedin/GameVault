import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import {
  GetOrderByIdQueryDto,
  OrderStatusType,
  PAYMENT_CURRENCY_CODES
} from '../../../api-services/orders/orders-api.models';
import { OrderStatusHelper } from '../../../api-services/orders/order-status.helper';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { RefundRequestsApiService } from '../../../api-services/refund-requests/refund-requests-api.service';
import {
  RefundRequestDto,
  RefundRequestStatus
} from '../../../api-services/refund-requests/refund-requests-api.models';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { HttpErrorResponse } from '@angular/common/http';

/**
 * Customer order details (/client/orders/:id). The backend returns 404 for someone else's order.
 * Item prices are in KM; the order total is in the payment currency, which can be changed until the order is paid.
 */
@Component({
  selector: 'app-client-order-details',
  standalone: false,
  templateUrl: './client-order-details.component.html',
  styleUrl: './client-order-details.component.scss'
})
export class ClientOrderDetailsComponent extends BaseComponent implements OnInit {
  private ordersApi = inject(OrdersApiService);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private refundsApi = inject(RefundRequestsApiService);
  private dialogHelper = inject(DialogHelperService);

  protected readonly statusHelper = OrderStatusHelper;
  readonly paymentCurrencies = PAYMENT_CURRENCY_CODES;

  order: GetOrderByIdQueryDto | null = null;
  selectedCurrency = 'BAM';
  isChangingCurrency = false;
  paymentInProgress = false;
  refund: RefundRequestDto | null = null;
  refundReason = '';
  isSubmittingRefund = false;
  readonly refundReasonMaxLength = 1000;

  /** same rule as the backend: only before payment (Draft, or Confirmed = PendingPayment on the backend) */
  get canChangeCurrency(): boolean {
    return !this.paymentInProgress
      && (this.order?.status === OrderStatusType.Draft || this.order?.status === OrderStatusType.Confirmed);
  }

  /** unpaid orders can still be paid with a card */
  get canPay(): boolean {
    return this.order?.status === OrderStatusType.Draft || this.order?.status === OrderStatusType.Confirmed;
  }

  get canRequestRefund(): boolean {
    if (this.order?.status !== OrderStatusType.Paid || !this.order.paidAtUtc) {
      return false;
    }

    const paidAt = new Date(this.order.paidAtUtc).getTime();
    const windowMs = 14 * 24 * 60 * 60 * 1000;
    if (Date.now() > paidAt + windowMs) {
      return false;
    }

    return !this.refund
      || this.refund.status === RefundRequestStatus.Rejected;
  }

  refundStatusKey(status: RefundRequestStatus): string {
    switch (status) {
      case RefundRequestStatus.Approved:
        return 'REFUND_REQUESTS.STATUS.APPROVED';
      case RefundRequestStatus.Rejected:
        return 'REFUND_REQUESTS.STATUS.REJECTED';
      case RefundRequestStatus.Completed:
        return 'REFUND_REQUESTS.STATUS.COMPLETED';
      default:
        return 'REFUND_REQUESTS.STATUS.PENDING';
    }
  }

  ngOnInit(): void {
    // paramMap (rather than snapshot): the same component is reused if only :id changes
    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((params) => {
      this.loadOrder(Number(params.get('id')));
    });
  }

  loadOrder(id: number): void {
    this.startLoading();
    this.order = null;

    this.ordersApi
      .getById(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (order) => {
          this.setOrder(order);
          this.loadRefund(order.id);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  changeCurrency(): void {
    const order = this.order;
    if (!order || this.isChangingCurrency || this.selectedCurrency === order.currencyCode) {
      return;
    }

    this.isChangingCurrency = true;
    this.ordersApi.changeCurrency(order.id, { currencyCode: this.selectedCurrency }).subscribe({
      next: () => {
        this.ordersApi.getById(order.id).subscribe({
          next: (updated) => {
            this.setOrder(updated);
            this.isChangingCurrency = false;
            this.toaster.success(this.translate.instant('CLIENT.ORDER_DETAILS.CURRENCY_CHANGED'));
          },
          error: (err) => {
            this.isChangingCurrency = false;
            this.toaster.error(getErrorMessage(err));
          }
        });
      },
      error: (err) => {
        this.isChangingCurrency = false;
        this.selectedCurrency = order.currencyCode;
        this.toaster.error(getErrorMessage(err));
      }
    });
  }

  retry(): void {
    this.loadOrder(Number(this.route.snapshot.paramMap.get('id')));
  }

  onPaymentStarted(): void {
    this.paymentInProgress = true;
  }

  onPaymentFailed(): void {
    this.paymentInProgress = false;
  }

  onPaid(): void {
    this.paymentInProgress = false;
    if (this.order) {
      this.loadOrder(this.order.id);
    }
  }

  submitRefund(): void {
    const order = this.order;
    const reason = this.refundReason.trim();
    if (!order || this.isSubmittingRefund) {
      return;
    }

    if (!reason) {
      this.toaster.error(this.translate.instant('CLIENT.REFUND.REASON_REQUIRED'));
      return;
    }

    this.dialogHelper.confirm(
      'CLIENT.REFUND.CONFIRM_TITLE',
      'CLIENT.REFUND.CONFIRM_MESSAGE'
    ).subscribe((result) => {
      if (result?.button !== DialogButton.YES) {
        return;
      }

      this.isSubmittingRefund = true;
      this.refundsApi.create({ orderId: order.id, reason }).subscribe({
        next: () => {
          this.isSubmittingRefund = false;
          this.refundReason = '';
          this.toaster.success(this.translate.instant('CLIENT.REFUND.SUCCESS'));
          this.loadRefund(order.id);
        },
        error: (err) => {
          this.isSubmittingRefund = false;
          this.toaster.error(getErrorMessage(err));
        }
      });
    });
  }

  private loadRefund(orderId: number): void {
    this.refund = null;
    this.refundsApi.getForOrder(orderId).subscribe({
      next: (refund) => {
        this.refund = refund;
      },
      error: (err: HttpErrorResponse) => {
        if (err.status !== 404) {
          this.toaster.error(getErrorMessage(err));
        }
      }
    });
  }

  private setOrder(order: GetOrderByIdQueryDto): void {
    this.order = order;
    this.selectedCurrency = order.currencyCode;
    this.paymentInProgress = false;
  }
}
