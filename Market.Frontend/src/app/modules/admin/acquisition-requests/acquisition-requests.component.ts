import { HttpErrorResponse, HttpResponse } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Sort } from '@angular/material/sort';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import {
  AcquisitionRequestReportRequest,
  AcquisitionRequestStatus,
  ListAcquisitionRequestsQueryDto,
  ListAcquisitionRequestsRequest
} from '../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { AcquisitionRequestsApiService } from '../../../api-services/acquisition-requests/acquisition-requests-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { AcquisitionRequestReportDialogComponent } from './acquisition-request-report-dialog/acquisition-request-report-dialog.component';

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
  private dialog = inject(MatDialog);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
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

  onExportPdf(): void {
    const dialogRef = this.dialog.open(AcquisitionRequestReportDialogComponent, {
      width: '560px',
      maxWidth: '95vw'
    });

    dialogRef.afterClosed().subscribe((params: AcquisitionRequestReportRequest | undefined) => {
      if (!params) {
        return;
      }
      this.downloadReport(params);
    });
  }

  private downloadReport(params: AcquisitionRequestReportRequest): void {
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
      this.toaster.error(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.ERROR_REPORT'));
      return;
    }

    const fileName = fileNameFromDisposition(response.headers.get('content-disposition'))
      ?? 'acquisition-requests-report.pdf';
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = fileName;
    link.click();
    URL.revokeObjectURL(url);
    this.toaster.success(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.SUCCESS_REPORT'));
  }

  private async showReportError(err: HttpErrorResponse): Promise<void> {
    const fallback = this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.ERROR_REPORT');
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
