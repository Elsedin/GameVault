import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { ListOrdersQueryDto } from '../../../../api-services/orders/orders-api.models';
import { OrdersApiService } from '../../../../api-services/orders/orders-api.service';
import { CreatePaymentTransactionCommand } from '../../../../api-services/payment-transactions/payment-transactions-api.models';
import { PaymentTransactionsApiService } from '../../../../api-services/payment-transactions/payment-transactions-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ListOrdersRequest } from '../../../../api-services/orders/orders-api.models';
import { ToasterService } from '../../../../core/services/toaster.service';
import {
  PaymentTransactionForm,
  PaymentTransactionFormService
} from '../services/payment-transaction-form.service';

@Component({
  selector: 'app-payment-transactions-add',
  standalone: false,
  templateUrl: './payment-transactions-add.component.html',
  styleUrl: './payment-transactions-add.component.scss',
  providers: [PaymentTransactionFormService]
})
export class PaymentTransactionsAddComponent
  extends BaseFormComponent<CreatePaymentTransactionCommand, FormGroup<PaymentTransactionForm>>
  implements OnInit
{
  private api = inject(PaymentTransactionsApiService);
  private ordersApi = inject(OrdersApiService);
  protected formService = inject(PaymentTransactionFormService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  orders: ListOrdersQueryDto[] = [];
  ordersLoaded = false;

  ngOnInit(): void {
    this.initForm(false);
    this.loadOrders();
  }

  protected loadData(): void {
    // Not needed in add mode
  }

  private loadOrders(): void {
    const request = new ListOrdersRequest();
    request.paging.page = allItemsPaging.page;
    request.paging.pageSize = allItemsPaging.pageSize;

    this.ordersApi.list(request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.orders = response.items;
          this.ordersLoaded = true;
        },
        error: (err) => {
          console.error('Load orders error:', err);
          this.toaster.error(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.ERROR_LOAD_ORDERS'));
          this.ordersLoaded = true;
        }
      });
  }

  onCurrencyChange(): void {
    this.formService.applyCurrencyDefaults(this.form);
  }

  onAmountChange(): void {
    if ((this.form.controls.currencyCode.value ?? '').toUpperCase() === 'BAM') {
      this.formService.applyCurrencyDefaults(this.form);
    }
  }

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const value = this.form.getRawValue();
    const command: CreatePaymentTransactionCommand = {
      orderId: value.orderId ?? 0,
      provider: value.provider.trim(),
      providerPaymentId: value.providerPaymentId.trim() || null,
      status: value.status,
      currencyCode: value.currencyCode.trim().toUpperCase(),
      amount: Number(value.amount),
      exchangeRateUsed: Number(value.exchangeRateUsed),
      amountBam: Number(value.amountBam),
      failureReason: value.failureReason.trim() || null,
      completedAtUtc: this.formService.fromDateTimeLocal(value.completedAtUtc)
    };

    this.api.create(command).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.SUCCESS_CREATE'));
        this.router.navigate(['/admin/payment-transactions']);
      },
      error: (err) => {
        this.stopLoading(applyServerErrors(this.form, err));
        console.error('Create payment transaction error:', err);
      }
    });
  }

  protected override initForm(isEdit: boolean): void {
    super.initForm(isEdit);
    this.form = this.formService.createForm();
  }

  onCancel(): void {
    this.router.navigate(['/admin/payment-transactions']);
  }
}
