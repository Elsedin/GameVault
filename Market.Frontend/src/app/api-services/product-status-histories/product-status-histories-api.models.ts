import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { ProductStatus } from '../products/products-api.models';

export class ListProductStatusHistoriesRequest extends BasePagedQuery {
  productId?: number | null;
  changedByUserId?: number | null;
  fromStatus?: ProductStatus | null;
  toStatus?: ProductStatus | null;
  /** yyyy-MM-dd */
  dateFrom?: string | null;
  /** yyyy-MM-dd */
  dateTo?: string | null;
}

export interface ListProductStatusHistoriesQueryDto {
  id: number;
  productId: number;
  productName: string | null;
  fromStatus: ProductStatus;
  toStatus: ProductStatus;
  reason: string;
  changedByUserId: number;
  changedByUserName: string;
  changedAtUtc: string;
}

export type ListProductStatusHistoriesResponse = PageResult<ListProductStatusHistoriesQueryDto>;

export interface GetProductStatusHistoryByIdQueryDto {
  id: number;
  productId: number;
  productName: string | null;
  fromStatus: ProductStatus;
  toStatus: ProductStatus;
  reason: string;
  changedByUserId: number;
  changedByUserName: string;
  changedAtUtc: string;
}
