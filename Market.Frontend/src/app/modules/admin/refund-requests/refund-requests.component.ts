import { HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import {
  ListRefundRequestsRequest,
  RefundRequestDto,
  RefundRequestReportRequest,
  RefundRequestStatus
} from '../../../api-services/refund-requests/refund-requests-api.models';
import { RefundRequestsApiService } from '../../../api-services/refund-requests/refund-requests-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { RefundRequestReportDialogComponent } from './refund-request-report-dialog/refund-request-report-dialog.component';

const STATUS_LABEL_KEYS: Record<RefundRequestStatus, string> = {
  [RefundRequestStatus.Pending]: 'REFUND_REQUESTS.STATUS.PENDING',
  [RefundRequestStatus.Approved]: 'REFUND_REQUESTS.STATUS.APPROVED',
  [RefundRequestStatus.Rejected]: 'REFUND_REQUESTS.STATUS.REJECTED',
  [RefundRequestStatus.Completed]: 'REFUND_REQUESTS.STATUS.COMPLETED'
};

@Component({
  selector: 'app-refund-requests',
  standalone: false,
  templateUrl: './refund-requests.component.html',
  styleUrl: './refund-requests.component.scss'
})
export class RefundRequestsComponent
  extends BaseListPagedComponent<RefundRequestDto, ListRefundRequestsRequest>
  implements OnInit {

  private api = inject(RefundRequestsApiService);
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = [
    'orderNumber',
    'userEmail',
    'status',
    'refundAmount',
    'exchangeRateUsed',
    'requestedAtUtc',
    'reason',
    'actions'
  ];

  statusFilter: RefundRequestStatus | null = null;
  readonly statusOptions = [
    { value: RefundRequestStatus.Pending, labelKey: 'REFUND_REQUESTS.STATUS.PENDING' },
    { value: RefundRequestStatus.Approved, labelKey: 'REFUND_REQUESTS.STATUS.APPROVED' },
    { value: RefundRequestStatus.Rejected, labelKey: 'REFUND_REQUESTS.STATUS.REJECTED' },
    { value: RefundRequestStatus.Completed, labelKey: 'REFUND_REQUESTS.STATUS.COMPLETED' }
  ];

  constructor() {
    super();
    this.request = new ListRefundRequestsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  statusLabelKey(status: RefundRequestStatus): string {
    return STATUS_LABEL_KEYS[status] ?? 'REFUND_REQUESTS.STATUS.PENDING';
  }

  canReview(item: RefundRequestDto): boolean {
    return item.status === RefundRequestStatus.Pending;
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: () => {
        this.stopLoading(this.translate.instant('REFUND_REQUESTS.ERROR_LOAD_LIST'));
      }
    });
  }

  onApprove(item: RefundRequestDto): void {
    this.dialogHelper.confirm(
      'REFUND_REQUESTS.DIALOGS.APPROVE_TITLE',
      'REFUND_REQUESTS.DIALOGS.APPROVE_MESSAGE'
    ).subscribe((result) => {
      if (result?.button !== DialogButton.YES) {
        return;
      }

      this.api.approve(item.id).subscribe({
        next: (updated) => {
          const key = updated.status === RefundRequestStatus.Completed
            ? 'REFUND_REQUESTS.DIALOGS.SUCCESS_APPROVE'
            : 'REFUND_REQUESTS.DIALOGS.SUCCESS_APPROVE_PENDING';
          this.toaster.success(this.translate.instant(key));
          this.loadPagedData();
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
    });
  }

  onReject(item: RefundRequestDto): void {
    this.dialogHelper.confirm(
      'REFUND_REQUESTS.DIALOGS.REJECT_TITLE',
      'REFUND_REQUESTS.DIALOGS.REJECT_MESSAGE'
    ).subscribe((result) => {
      if (result?.button !== DialogButton.YES) {
        return;
      }

      this.api.reject(item.id).subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('REFUND_REQUESTS.DIALOGS.SUCCESS_REJECT'));
          this.loadPagedData();
        },
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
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

  onExportPdf(): void {
    const dialogRef = this.dialog.open(RefundRequestReportDialogComponent, {
      width: '560px',
      maxWidth: '95vw'
    });

    dialogRef.afterClosed().subscribe((params: RefundRequestReportRequest | undefined) => {
      if (!params) {
        return;
      }
      this.downloadReport(params);
    });
  }

  onSearch(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onStatusFilterChange(status: RefundRequestStatus | null): void {
    this.statusFilter = status;
    this.request.status = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  clearFilters(): void {
    this.request.search = null;
    this.statusFilter = null;
    this.request.status = null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  get hasFilters(): boolean {
    return !!(this.request.search || this.statusFilter);
  }

  private downloadReport(params: RefundRequestReportRequest): void {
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
      this.toaster.error(this.translate.instant('REFUND_REQUESTS.DIALOGS.ERROR_REPORT'));
      return;
    }

    const fileName = fileNameFromDisposition(response.headers.get('content-disposition'))
      ?? 'refund-requests-report.pdf';
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
    this.toaster.success(this.translate.instant('REFUND_REQUESTS.DIALOGS.SUCCESS_REPORT'));
  }

  private async showReportError(err: HttpErrorResponse): Promise<void> {
    const fallback = this.translate.instant('REFUND_REQUESTS.DIALOGS.ERROR_REPORT');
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
