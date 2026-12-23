import { HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  ListPaymentTransactionsQueryDto,
  ListPaymentTransactionsRequest,
  PaymentTransactionReportRequest,
  PaymentTransactionStatus
} from '../../../api-services/payment-transactions/payment-transactions-api.models';
import { PaymentTransactionsApiService } from '../../../api-services/payment-transactions/payment-transactions-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { PaymentTransactionReportDialogComponent } from './payment-transaction-report-dialog/payment-transaction-report-dialog.component';
import { PaymentTransactionFormService } from './services/payment-transaction-form.service';

const STATUS_LABEL_KEYS: Record<PaymentTransactionStatus, string> = {
  [PaymentTransactionStatus.Pending]: 'PAYMENT_TRANSACTIONS.STATUS.PENDING',
  [PaymentTransactionStatus.Succeeded]: 'PAYMENT_TRANSACTIONS.STATUS.SUCCEEDED',
  [PaymentTransactionStatus.Failed]: 'PAYMENT_TRANSACTIONS.STATUS.FAILED',
  [PaymentTransactionStatus.Cancelled]: 'PAYMENT_TRANSACTIONS.STATUS.CANCELLED'
};

@Component({
  selector: 'app-payment-transactions',
  standalone: false,
  templateUrl: './payment-transactions.component.html',
  styleUrl: './payment-transactions.component.scss',
  providers: [PaymentTransactionFormService]
})
export class PaymentTransactionsComponent
  extends BaseListPagedComponent<ListPaymentTransactionsQueryDto, ListPaymentTransactionsRequest>
  implements OnInit {

  private api = inject(PaymentTransactionsApiService);
  private router = inject(Router);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  readonly formService = inject(PaymentTransactionFormService);

  displayedColumns: string[] = [
    'orderNumber',
    'userEmail',
    'status',
    'amount',
    'exchangeRateUsed',
    'amountBam',
    'createdAtUtc',
    'actions'
  ];

  statusFilter: PaymentTransactionStatus | null = null;
  currencyFilter: string | null = null;

  constructor() {
    super();
    this.request = new ListPaymentTransactionsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  statusLabelKey(status: PaymentTransactionStatus): string {
    return STATUS_LABEL_KEYS[status] ?? 'PAYMENT_TRANSACTIONS.STATUS.PENDING';
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load payment transactions error:', err);
      }
    });
  }

  onCreate(): void {
    this.router.navigate(['/admin/payment-transactions/add']);
  }

  onExportPdf(): void {
    const dialogRef = this.dialog.open(PaymentTransactionReportDialogComponent, {
      width: '560px',
      maxWidth: '95vw'
    });

    dialogRef.afterClosed().subscribe((params: PaymentTransactionReportRequest | undefined) => {
      if (!params) {
        return;
      }
      this.downloadReport(params);
    });
  }

  private downloadReport(params: PaymentTransactionReportRequest): void {
    this.api.downloadReport(params).subscribe({
      next: (response) => this.savePdf(response),
      error: (err: HttpErrorResponse) => {
        void this.showReportError(err);
      }
    });
  }

  private savePdf(response: HttpResponse<Blob>): void {
    const blob = response.body;
    if (!blob) {
      this.toaster.error(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.ERROR_REPORT'));
      return;
    }

    const fileName = fileNameFromDisposition(response.headers.get('content-disposition'))
      ?? 'payment-transactions-report.pdf';
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
    this.toaster.success(this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.SUCCESS_REPORT'));
  }

  private async showReportError(err: HttpErrorResponse): Promise<void> {
    const fallback = this.translate.instant('PAYMENT_TRANSACTIONS.DIALOGS.ERROR_REPORT');
    let message = fallback;

    if (err.error instanceof Blob) {
      try {
        const text = await err.error.text();
        const json = JSON.parse(text) as { message?: string };
        if (json.message) {
          message = json.message;
        }
      } catch {
        message = fallback;
      }
    }

    this.toaster.error(message);
  }

  onEdit(item: ListPaymentTransactionsQueryDto): void {
    this.router.navigate(['/admin/payment-transactions', item.id, 'edit']);
  }

  onDelete(item: ListPaymentTransactionsQueryDto): void {
    const name = item.orderNumber || `#${item.id}`;
    this.dialogHelper.confirmDelete(name, 'PAYMENT_TRANSACTIONS.DIALOGS.DELETE_MESSAGE').subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(item);
      }
    });
  }

  private performDelete(item: ListPaymentTransactionsQueryDto): void {
    this.startLoading();

    this.api.delete(item.id).subscribe({
      next: () => {
        this.dialogHelper.showSuccess(
          'DIALOGS.TITLES.SUCCESS',
          'PAYMENT_TRANSACTIONS.DIALOGS.SUCCESS_DELETE'
        ).subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          'PAYMENT_TRANSACTIONS.DIALOGS.ERROR_DELETE'
        ).subscribe();
        console.error('Delete payment transaction error:', err);
      }
    });
  }

  onSortChange(sort: Sort): void {
    this.request.sortBy = sort.active || null;
    this.request.sortDesc = sort.direction === 'desc';
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  get sortDirection(): 'asc' | 'desc' | '' {
    if (!this.request.sortBy) {
      return '';
    }
    return this.request.sortDesc ? 'desc' : 'asc';
  }

  onSearch(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStatusFilterChange(status: PaymentTransactionStatus | null): void {
    this.statusFilter = status;
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCurrencyFilterChange(currency: string | null): void {
    this.currencyFilter = currency;
    this.request.currencyCode = currency;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  clearFilters(): void {
    this.request.search = null;
    this.statusFilter = null;
    this.currencyFilter = null;
    this.request.status = null;
    this.request.currencyCode = null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  get hasFilters(): boolean {
    return !!(this.request.search || this.statusFilter || this.currencyFilter);
  }
}

function fileNameFromDisposition(header: string | null): string | null {
  if (!header) {
    return null;
  }

  const utfMatch = /filename\*=UTF-8''([^;]+)/i.exec(header);
  if (utfMatch?.[1]) {
    return decodeURIComponent(utfMatch[1]);
  }

  const match = /filename="?([^"]+)"?/i.exec(header);
  return match?.[1] ?? null;
}
