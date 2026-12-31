import { Component, inject, OnInit } from '@angular/core';
import { Sort } from '@angular/material/sort';
import { TranslateService } from '@ngx-translate/core';
import {
  ListRefundRequestsRequest,
  RefundRequestDto,
  RefundRequestStatus
} from '../../../api-services/refund-requests/refund-requests-api.models';
import { RefundRequestsApiService } from '../../../api-services/refund-requests/refund-requests-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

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
}
