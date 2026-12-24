import { Component, inject, Inject, OnInit } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { TranslateService } from '@ngx-translate/core';
import { ProductStatus } from '../../../../api-services/products/products-api.models';
import { GetProductStatusHistoryByIdQueryDto } from '../../../../api-services/product-status-histories/product-status-histories-api.models';
import { ProductStatusHistoriesApiService } from '../../../../api-services/product-status-histories/product-status-histories-api.service';

export interface ProductStatusHistoryDetailsDialogData {
  historyId: number;
}

const STATUS_LABEL_KEYS: Record<ProductStatus, string> = {
  [ProductStatus.Draft]: 'PRODUCTS.STATUS.DRAFT',
  [ProductStatus.PendingApproval]: 'PRODUCTS.STATUS.PENDING_APPROVAL',
  [ProductStatus.Published]: 'PRODUCTS.STATUS.PUBLISHED',
  [ProductStatus.Suspended]: 'PRODUCTS.STATUS.SUSPENDED',
  [ProductStatus.Withdrawn]: 'PRODUCTS.STATUS.WITHDRAWN'
};

@Component({
  selector: 'app-product-status-history-details-dialog',
  standalone: false,
  templateUrl: './product-status-history-details-dialog.component.html',
  styleUrl: './product-status-history-details-dialog.component.scss'
})
export class ProductStatusHistoryDetailsDialogComponent implements OnInit {
  private api = inject(ProductStatusHistoriesApiService);
  private dialogRef = inject(MatDialogRef<ProductStatusHistoryDetailsDialogComponent>);
  private translate = inject(TranslateService);

  entry?: GetProductStatusHistoryByIdQueryDto;
  isLoading = false;
  errorMessage: string | null = null;

  constructor(@Inject(MAT_DIALOG_DATA) public data: ProductStatusHistoryDetailsDialogData) {}

  ngOnInit(): void {
    this.loadEntry();
  }

  statusLabelKey(status: ProductStatus): string {
    return STATUS_LABEL_KEYS[status] ?? 'PRODUCTS.STATUS.DRAFT';
  }

  retry(): void {
    this.loadEntry();
  }

  onClose(): void {
    this.dialogRef.close();
  }

  private loadEntry(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.api.getById(this.data.historyId).subscribe({
      next: (entry) => {
        this.entry = entry;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = this.translate.instant('PRODUCT_STATUS_HISTORIES.DIALOGS.ERROR_LOAD');
        console.error('Load product status history error:', err);
      }
    });
  }
}
