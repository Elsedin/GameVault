import { Component, inject, OnInit } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { ProductStatus, ListProductsQueryDto, ListProductsRequest } from '../../../api-services/products/products-api.models';
import { ProductsApiService } from '../../../api-services/products/products-api.service';
import {
  ListProductStatusHistoriesQueryDto,
  ListProductStatusHistoriesRequest
} from '../../../api-services/product-status-histories/product-status-histories-api.models';
import { ProductStatusHistoriesApiService } from '../../../api-services/product-status-histories/product-status-histories-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { allItemsPaging } from '../../../core/models/paging/paging-utils';
import { toUtcDateIso } from '../../../core/forms/utc-date';
import { ProductStatusHistoryDetailsDialogComponent } from './product-status-history-details-dialog/product-status-history-details-dialog.component';

const STATUS_LABEL_KEYS: Record<ProductStatus, string> = {
  [ProductStatus.Draft]: 'PRODUCTS.STATUS.DRAFT',
  [ProductStatus.PendingApproval]: 'PRODUCTS.STATUS.PENDING_APPROVAL',
  [ProductStatus.Published]: 'PRODUCTS.STATUS.PUBLISHED',
  [ProductStatus.Suspended]: 'PRODUCTS.STATUS.SUSPENDED',
  [ProductStatus.Withdrawn]: 'PRODUCTS.STATUS.WITHDRAWN'
};

@Component({
  selector: 'app-product-status-histories',
  standalone: false,
  templateUrl: './product-status-histories.component.html',
  styleUrl: './product-status-histories.component.scss'
})
export class ProductStatusHistoriesComponent
  extends BaseListPagedComponent<ListProductStatusHistoriesQueryDto, ListProductStatusHistoriesRequest>
  implements OnInit
{
  private api = inject(ProductStatusHistoriesApiService);
  private productsApi = inject(ProductsApiService);
  private dialog = inject(MatDialog);
  private translate = inject(TranslateService);

  displayedColumns: string[] = [
    'productName',
    'fromStatus',
    'toStatus',
    'changedByUserName',
    'changedAtUtc',
    'reason',
    'actions'
  ];

  readonly statusOptions: { value: ProductStatus; labelKey: string }[] = [
    { value: ProductStatus.Draft, labelKey: 'PRODUCTS.STATUS.DRAFT' },
    { value: ProductStatus.PendingApproval, labelKey: 'PRODUCTS.STATUS.PENDING_APPROVAL' },
    { value: ProductStatus.Published, labelKey: 'PRODUCTS.STATUS.PUBLISHED' },
    { value: ProductStatus.Suspended, labelKey: 'PRODUCTS.STATUS.SUSPENDED' },
    { value: ProductStatus.Withdrawn, labelKey: 'PRODUCTS.STATUS.WITHDRAWN' }
  ];

  products: ListProductsQueryDto[] = [];
  users: { id: number; name: string }[] = [];

  productFilter: number | null = null;
  userFilter: number | null = null;
  fromStatusFilter: ProductStatus | null = null;
  toStatusFilter: ProductStatus | null = null;
  dateFrom: Date | null = null;
  dateTo: Date | null = null;

  constructor() {
    super();
    this.request = new ListProductStatusHistoriesRequest();
  }

  ngOnInit(): void {
    this.loadLookups();
    this.initList();
  }

  statusLabelKey(status: ProductStatus): string {
    return STATUS_LABEL_KEYS[status] ?? 'PRODUCTS.STATUS.DRAFT';
  }

  protected loadPagedData(): void {
    if (!this.applyDateFilters()) {
      return;
    }

    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading(this.translate.instant('PRODUCT_STATUS_HISTORIES.DIALOGS.ERROR_LOAD_LIST'));
        console.error('Load product status histories error:', err);
      }
    });
  }

  onProductFilterChange(productId: number | null): void {
    this.productFilter = productId;
    this.request.productId = productId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onUserFilterChange(userId: number | null): void {
    this.userFilter = userId;
    this.request.changedByUserId = userId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onFromStatusFilterChange(status: ProductStatus | null): void {
    this.fromStatusFilter = status;
    this.request.fromStatus = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onToStatusFilterChange(status: ProductStatus | null): void {
    this.toStatusFilter = status;
    this.request.toStatus = status;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onDateFilterChange(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  clearFilters(): void {
    this.productFilter = null;
    this.userFilter = null;
    this.fromStatusFilter = null;
    this.toStatusFilter = null;
    this.dateFrom = null;
    this.dateTo = null;
    this.request.productId = null;
    this.request.changedByUserId = null;
    this.request.fromStatus = null;
    this.request.toStatus = null;
    this.request.dateFrom = null;
    this.request.dateTo = null;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  get hasFilters(): boolean {
    return !!(
      this.productFilter ||
      this.userFilter ||
      this.fromStatusFilter ||
      this.toStatusFilter ||
      this.dateFrom ||
      this.dateTo
    );
  }

  onView(item: ListProductStatusHistoriesQueryDto): void {
    this.dialog.open(ProductStatusHistoryDetailsDialogComponent, {
      width: '560px',
      maxWidth: '95vw',
      data: { historyId: item.id }
    });
  }

  private loadLookups(): void {
    const productsRequest = new ListProductsRequest();
    productsRequest.paging.page = allItemsPaging.page;
    productsRequest.paging.pageSize = allItemsPaging.pageSize;

    const historiesRequest = new ListProductStatusHistoriesRequest();
    historiesRequest.paging.page = allItemsPaging.page;
    historiesRequest.paging.pageSize = allItemsPaging.pageSize;

    forkJoin({
      products: this.productsApi.list(productsRequest),
      histories: this.api.list(historiesRequest)
    }).subscribe({
      next: ({ products, histories }) => {
        this.products = products.items;
        const uniqueUsers = new Map<number, string>();
        for (const row of histories.items) {
          if (!uniqueUsers.has(row.changedByUserId)) {
            uniqueUsers.set(row.changedByUserId, row.changedByUserName || `#${row.changedByUserId}`);
          }
        }
        this.users = [...uniqueUsers.entries()]
          .map(([id, name]) => ({ id, name }))
          .sort((a, b) => a.name.localeCompare(b.name));
      },
      error: (err) => {
        console.error('Load product status history lookups error:', err);
      }
    });
  }

  private applyDateFilters(): boolean {
    this.request.dateFrom = toDateOnly(this.dateFrom);
    this.request.dateTo = toDateOnly(this.dateTo);

    if (this.dateFrom && this.dateTo) {
      const fromUtc = Date.UTC(this.dateFrom.getFullYear(), this.dateFrom.getMonth(), this.dateFrom.getDate());
      const toUtc = Date.UTC(this.dateTo.getFullYear(), this.dateTo.getMonth(), this.dateTo.getDate());
      if (fromUtc > toUtc) {
        this.stopLoading(this.translate.instant('PRODUCT_STATUS_HISTORIES.DATE_RANGE'));
        return false;
      }
    }

    return true;
  }
}

function toDateOnly(date: Date | null): string | null {
  const iso = toUtcDateIso(date);
  return iso ? iso.slice(0, 10) : null;
}
