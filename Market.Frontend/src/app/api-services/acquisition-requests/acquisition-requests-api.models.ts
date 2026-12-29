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
  sortBy?: string | null;
  sortDesc?: boolean | null;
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

export interface GetAcquisitionRequestByIdQueryDtoItem {
  id: number;
  productId: number | null;
  title: string;
  quantity: number;
  estimatedUnitCostBam: number;
  lineEstimatedCostBam: number;
}

export interface GetAcquisitionRequestByIdQueryDto {
  id: number;
  requestNumber: string;
  createdByUserId: number;
  createdByUserName: string;
  supplierId: number | null;
  supplierName: string | null;
  proposedProductName: string;
  description: string | null;
  releaseDate: string | null;
  publisherId: number | null;
  publisherName: string | null;
  developerStudioId: number | null;
  developerStudioName: string | null;
  proposedLicenseQty: number;
  estimatedCostBam: number;
  status: AcquisitionRequestStatus;
  createdAtUtc: string;
  submittedAtUtc: string | null;
  decisionByUserId: number | null;
  decisionByUserName: string | null;
  decisionAtUtc: string | null;
  decisionComment: string | null;
  items: GetAcquisitionRequestByIdQueryDtoItem[];
}

export interface AcquisitionRequestCommandItem {
  productId?: number | null;
  title: string;
  quantity: number;
  estimatedUnitCostBam: number;
}

export interface CreateAcquisitionRequestCommand {
  proposedProductName: string;
  description?: string | null;
  releaseDate?: string | null;
  publisherId?: number | null;
  developerStudioId?: number | null;
  supplierId?: number | null;
  proposedLicenseQty: number;
  estimatedCostBam: number;
  items: AcquisitionRequestCommandItem[];
}

export type UpdateAcquisitionRequestCommand = CreateAcquisitionRequestCommand;

export interface AcquisitionRequestReportRequest {
  id?: number | null;
  dateFrom?: string | null;
  dateTo?: string | null;
}

export type AcquisitionRequestExportFormat = 'csv' | 'xlsx' | 'json';

export interface AcquisitionRequestExportRequest {
  format: AcquisitionRequestExportFormat;
  search?: string | null;
  status?: AcquisitionRequestStatus | null;
}

export interface ImportAcquisitionRequestRowError {
  row: number;
  message: string;
}

export interface ImportAcquisitionRequestsResult {
  importedCount: number;
  skippedCount: number;
  errors: ImportAcquisitionRequestRowError[];
}
