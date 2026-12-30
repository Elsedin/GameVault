import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  EventEmitter,
  inject,
  Input,
  OnChanges,
  OnDestroy,
  Output,
  SimpleChanges,
  ViewChild
} from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import {
  loadStripe,
  Stripe,
  StripeElements,
  StripePaymentElement
} from '@stripe/stripe-js';
import { HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { OrderStatusType } from '../../../api-services/orders/orders-api.models';
import { PaymentTransactionStatus } from '../../../api-services/payment-transactions/payment-transactions-api.models';
import { PaymentsApiService } from '../../../api-services/payments/payments-api.service';
import { StartOrderPaymentCommandDto } from '../../../api-services/payments/payments-api.models';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';

/**
 * Card payment form for an unpaid order.
 * The backend creates the PaymentIntent; Stripe.js collects the card.
 * After Stripe accepts the card, the backend confirms the result and marks the order paid.
 */
@Component({
  selector: 'app-card-payment',
  standalone: false,
  templateUrl: './card-payment.component.html',
  styleUrl: './card-payment.component.scss'
})
export class CardPaymentComponent implements OnChanges, OnDestroy {
  private paymentsApi = inject(PaymentsApiService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private cdr = inject(ChangeDetectorRef);

  @Input({ required: true }) orderId!: number;
  @Input({ required: true }) amount!: number;
  @Input({ required: true }) currencyCode!: string;

  @Output() paid = new EventEmitter<void>();
  @Output() paymentStarted = new EventEmitter<void>();
  @Output() paymentFailed = new EventEmitter<void>();

  @ViewChild('paymentElementHost') paymentElementHost?: ElementRef<HTMLDivElement>;

  started: StartOrderPaymentCommandDto | null = null;
  isStarting = false;
  isPaying = false;
  formReady = false;
  errorMessage: string | null = null;

  private stripe: Stripe | null = null;
  private elements: StripeElements | null = null;
  private paymentElement: StripePaymentElement | null = null;

  ngOnChanges(changes: SimpleChanges): void {
    // a new amount or currency needs a new PaymentIntent
    if (
      (changes['orderId'] && !changes['orderId'].firstChange) ||
      (changes['amount'] && !changes['amount'].firstChange) ||
      (changes['currencyCode'] && !changes['currencyCode'].firstChange)
    ) {
      this.resetForm();
    }
  }

  ngOnDestroy(): void {
    this.unmountElement();
  }

  async startPayment(): Promise<void> {
    if (this.isStarting || this.started) {
      return;
    }

    this.isStarting = true;
    this.errorMessage = null;

    try {
      this.started = await firstValueFrom(this.paymentsApi.start(this.orderId));
      this.paymentStarted.emit();
      this.cdr.detectChanges();
      await this.mountElement(this.started);
    } catch (err) {
      this.started = null;
      this.errorMessage = this.readError(err);
    } finally {
      this.isStarting = false;
    }
  }

  async pay(): Promise<void> {
    if (!this.stripe || !this.elements || !this.started || this.isPaying) {
      return;
    }

    this.isPaying = true;
    this.errorMessage = null;

    try {
      const result = await this.stripe.confirmPayment({
        elements: this.elements,
        redirect: 'if_required',
        confirmParams: {
          return_url: window.location.href
        }
      });

      if (result.error) {
        const message = result.error.message ?? this.translate.instant('CLIENT.PAYMENT.CARD_ERROR');
        if (await this.recordFailedAttempt()) {
          return;
        }
        this.resetForRetry(message);
        this.paymentFailed.emit();
        return;
      }

      const confirmed = await firstValueFrom(this.paymentsApi.confirm(this.started.transactionId));
      if (confirmed.orderStatus === OrderStatusType.Paid) {
        this.toaster.success(this.translate.instant('CLIENT.PAYMENT.SUCCESS'));
        this.paid.emit();
        return;
      }

      if (confirmed.transactionStatus === PaymentTransactionStatus.Failed) {
        this.resetForRetry(this.translate.instant('CLIENT.PAYMENT.CARD_ERROR'));
        this.paymentFailed.emit();
        return;
      }

      this.errorMessage = this.translate.instant('CLIENT.PAYMENT.NOT_PAID');
    } catch (err) {
      this.errorMessage = this.readError(err);
    } finally {
      this.isPaying = false;
    }
  }

  private readError(err: unknown): string {
    return err instanceof HttpErrorResponse
      ? getErrorMessage(err)
      : this.translate.instant('CLIENT.PAYMENT.FORM_ERROR');
  }

  private async mountElement(started: StartOrderPaymentCommandDto): Promise<void> {
    const host = this.paymentElementHost?.nativeElement;
    if (!host) {
      this.errorMessage = this.translate.instant('CLIENT.PAYMENT.FORM_ERROR');
      return;
    }

    this.stripe = await loadStripe(started.publishableKey);
    if (!this.stripe) {
      this.errorMessage = this.translate.instant('CLIENT.PAYMENT.FORM_ERROR');
      return;
    }

    this.unmountElement();
    this.elements = this.stripe.elements({
      clientSecret: started.clientSecret,
      appearance: {
        theme: 'night',
        variables: {
          colorPrimary: '#7b3fe4'
        }
      }
    });
    this.paymentElement = this.elements.create('payment');
    this.paymentElement.mount(host);
    this.formReady = true;
  }

  private async recordFailedAttempt(): Promise<boolean> {
    if (!this.started) {
      return false;
    }

    try {
      const confirmed = await firstValueFrom(this.paymentsApi.confirm(this.started.transactionId));
      if (confirmed.orderStatus === OrderStatusType.Paid) {
        this.toaster.success(this.translate.instant('CLIENT.PAYMENT.SUCCESS'));
        this.paid.emit();
        return true;
      }
    } catch {
      // the card error is already shown; confirm can be retried from a later attempt
    }

    return false;
  }

  private resetForRetry(message: string): void {
    this.unmountElement();
    this.started = null;
    this.formReady = false;
    this.isStarting = false;
    this.isPaying = false;
    this.errorMessage = message;
  }

  private resetForm(): void {
    this.resetForRetry('');
    this.errorMessage = null;
  }

  private unmountElement(): void {
    this.paymentElement?.unmount();
    this.paymentElement = null;
    this.elements = null;
  }
}
