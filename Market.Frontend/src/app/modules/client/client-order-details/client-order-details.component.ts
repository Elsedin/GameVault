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

  protected readonly statusHelper = OrderStatusHelper;
  readonly paymentCurrencies = PAYMENT_CURRENCY_CODES;

  order: GetOrderByIdQueryDto | null = null;
  selectedCurrency = 'BAM';
  isChangingCurrency = false;
  paymentInProgress = false;

  /** same rule as the backend: only before payment (Draft, or Confirmed = PendingPayment on the backend) */
  get canChangeCurrency(): boolean {
    return !this.paymentInProgress
      && (this.order?.status === OrderStatusType.Draft || this.order?.status === OrderStatusType.Confirmed);
  }

  /** unpaid orders can still be paid with a card */
  get canPay(): boolean {
    return this.order?.status === OrderStatusType.Draft || this.order?.status === OrderStatusType.Confirmed;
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

  private setOrder(order: GetOrderByIdQueryDto): void {
    this.order = order;
    this.selectedCurrency = order.currencyCode;
    this.paymentInProgress = false;
  }
}
