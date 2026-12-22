import { Component, inject, OnInit } from '@angular/core';
import { Sort } from '@angular/material/sort';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  AcquisitionRequestStatus,
  ListAcquisitionRequestsQueryDto,
  ListAcquisitionRequestsRequest
} from '../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { AcquisitionRequestsApiService } from '../../../api-services/acquisition-requests/acquisition-requests-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

const STATUS_LABEL_KEYS: Record<AcquisitionRequestStatus, string> = {
  [AcquisitionRequestStatus.Draft]: 'ACQUISITION_REQUESTS.STATUS.DRAFT',
  [AcquisitionRequestStatus.Pending]: 'ACQUISITION_REQUESTS.STATUS.PENDING',
  [AcquisitionRequestStatus.Approved]: 'ACQUISITION_REQUESTS.STATUS.APPROVED',
  [AcquisitionRequestStatus.Rejected]: 'ACQUISITION_REQUESTS.STATUS.REJECTED',
  [AcquisitionRequestStatus.ReturnedForEdit]: 'ACQUISITION_REQUESTS.STATUS.RETURNED_FOR_EDIT',
  [AcquisitionRequestStatus.Completed]: 'ACQUISITION_REQUESTS.STATUS.COMPLETED'
};

@Component({
  selector: 'app-acquisition-requests',
  standalone: false,
  templateUrl: './acquisition-requests.component.html',
  styleUrl: './acquisition-requests.component.scss'
})
export class AcquisitionRequestsComponent
  extends BaseListPagedComponent<ListAcquisitionRequestsQueryDto, ListAcquisitionRequestsRequest>
  implements OnInit
{
  private api = inject(AcquisitionRequestsApiService);
  private router = inject(Router);
  private dialogHelper = inject(DialogHelperService);
  private translate = inject(TranslateService);

  displayedColumns: string[] = [
    'requestNumber',
    'proposedProductName',
    'supplierName',
    'proposedLicenseQty',
    'estimatedCostBam',
    'status',
    'createdAtUtc',
    'actions'
  ];

  statusFilter: AcquisitionRequestStatus | null = null;
  readonly draftStatus = AcquisitionRequestStatus.Draft;

  readonly statusOptions: { value: AcquisitionRequestStatus; labelKey: string }[] = [
    { value: AcquisitionRequestStatus.Draft, labelKey: 'ACQUISITION_REQUESTS.STATUS.DRAFT' },
    { value: AcquisitionRequestStatus.Pending, labelKey: 'ACQUISITION_REQUESTS.STATUS.PENDING' },
    { value: AcquisitionRequestStatus.Approved, labelKey: 'ACQUISITION_REQUESTS.STATUS.APPROVED' },
    { value: AcquisitionRequestStatus.Rejected, labelKey: 'ACQUISITION_REQUESTS.STATUS.REJECTED' },
    { value: AcquisitionRequestStatus.ReturnedForEdit, labelKey: 'ACQUISITION_REQUESTS.STATUS.RETURNED_FOR_EDIT' },
    { value: AcquisitionRequestStatus.Completed, labelKey: 'ACQUISITION_REQUESTS.STATUS.COMPLETED' }
  ];

  constructor() {
    super();
    this.request = new ListAcquisitionRequestsRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  statusLabelKey(status: AcquisitionRequestStatus): string {
    return STATUS_LABEL_KEYS[status] ?? 'ACQUISITION_REQUESTS.STATUS.DRAFT';
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load acquisition requests error:', err);
      }
    });
  }

  onCreate(): void {
    this.router.navigate(['/admin/acquisition-requests/add']);
  }

  onEdit(item: ListAcquisitionRequestsQueryDto): void {
    this.router.navigate(['/admin/acquisition-requests', item.id, 'edit']);
  }

  onDelete(item: ListAcquisitionRequestsQueryDto): void {
    if (item.status !== AcquisitionRequestStatus.Draft) {
      return;
    }

    const name = item.requestNumber || `#${item.id}`;
    this.dialogHelper.confirmDelete(name, 'ACQUISITION_REQUESTS.DIALOGS.DELETE_MESSAGE').subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDelete(item);
      }
    });
  }

  private performDelete(item: ListAcquisitionRequestsQueryDto): void {
    this.startLoading();

    this.api.delete(item.id).subscribe({
      next: () => {
        this.dialogHelper.showSuccess(
          'DIALOGS.TITLES.SUCCESS',
          'ACQUISITION_REQUESTS.DIALOGS.SUCCESS_DELETE'
        ).subscribe();
        this.loadPagedData();
      },
      error: (err) => {
        this.stopLoading();
        this.dialogHelper.showError(
          'DIALOGS.TITLES.ERROR',
          'ACQUISITION_REQUESTS.DIALOGS.ERROR_DELETE'
        ).subscribe();
        console.error('Delete acquisition request error:', err);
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

  onStatusFilterChange(status: AcquisitionRequestStatus | null): void {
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
