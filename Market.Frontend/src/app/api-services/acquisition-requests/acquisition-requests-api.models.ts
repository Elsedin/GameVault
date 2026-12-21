import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/** Matches Market.Domain.Entities.Acquisition.AcquisitionRequestStatus */
export enum AcquisitionRequestStatus {
  Draft = 1,
  Pending = 2,
  Approved = 3,
  Rejected = 4,
  ReturnedForEdit = 5,
  Completed = 6
}

export class ListAcquisitionRequestsRequest extends BasePagedQuery {
  search?: string | null;
  status?: AcquisitionRequestStatus | null;
}

export interface ListAcquisitionRequestsQueryDto {
  id: number;
  requestNumber: string;
  proposedProductName: string;
  supplierId: number | null;
  supplierName: string | null;
  proposedLicenseQty: number;
  estimatedCostBam: number;
  status: AcquisitionRequestStatus;
  createdAtUtc: string;
  submittedAtUtc: string | null;
}

export type ListAcquisitionRequestsResponse = PageResult<ListAcquisitionRequestsQueryDto>;
