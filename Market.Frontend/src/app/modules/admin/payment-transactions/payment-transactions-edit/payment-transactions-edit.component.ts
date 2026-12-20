import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { ListOrdersQueryDto, ListOrdersRequest } from '../../../../api-services/orders/orders-api.models';
import { OrdersApiService } from '../../../../api-services/orders/orders-api.service';
import {
  GetPaymentTransactionByIdQueryDto,
  PaymentTransactionStatus,
  UpdatePaymentTransactionCommand
} from '../../../../api-services/payment-transactions/payment-transactions-api.models';
import { PaymentTransactionsApiService } from '../../../../api-services/payment-transactions/payment-transactions-api.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../core/services/toaster.service';
import {
  PaymentTransactionForm,
  PaymentTransactionFormService
} from '../services/payment-transaction-form.service';

@Component({
  selector: 'app-payment-transactions-edit',
  standalone: false,
  templateUrl: './payment-transactions-edit.component.html',
  styleUrl: './payment-transactions-edit.component.scss',
  providers: [PaymentTransactionFormService]
})
export class PaymentTransactionsEditComponent
  extends BaseFormComponent<GetPaymentTransactionByIdQueryDto, FormGroup<PaymentTransactionForm>>
  implements OnInit
{
  private api = inject(PaymentTransactionsApiService);
  private ordersApi = inject(OrdersApiService);
  protected formService = inject(PaymentTransactionFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  transactionId!: number;
  orders: ListOrdersQueryDto[] = [];
  moneyLocked = false;

  ngOnInit(): void {
    this.transactionId = +this.route.snapshot.params['id'];
    this.initForm(true);
  }

  protected loadData(): void {
    this.startLoading();

    const ordersRequest = new ListOrdersRequest();
    ordersRequest.paging.page = allItemsPaging.page;
    ordersRequest.paging.pageSize = allItemsPaging.pageSize;

    forkJoin({
      transaction: this.api.getById(this.transactionId),
      orders: this.ordersApi.list(ordersRequest)
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ transaction, orders }) => {
          this.orders = orders.items;
          this.model = transaction;
          this.moneyLocked = transaction.status === PaymentTransactionStatus.Succeeded;
          this.form = this.formService.createForm(transaction);
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.ERROR_LOAD'));
          console.error('Load payment transaction error:', err);
          this.router.navigate(['/admin/payment-transactions']);
        }
      });
  }

  onCurrencyChange(): void {
    if (this.moneyLocked) {
      return;
    }
    this.formService.applyCurrencyDefaults(this.form);
  }

  onAmountChange(): void {
    if (this.moneyLocked) {
      return;
    }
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
    const command: UpdatePaymentTransactionCommand = {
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

    this.api.update(this.transactionId, command).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.SUCCESS_UPDATE'));
        this.router.navigate(['/admin/payment-transactions']);
      },
      error: (err) => {
        this.stopLoading(applyServerErrors(this.form, err));
        console.error('Update payment transaction error:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/payment-transactions']);
  }
}
