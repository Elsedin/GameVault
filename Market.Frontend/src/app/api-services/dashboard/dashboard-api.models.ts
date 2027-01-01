import { AcquisitionRequestStatus } from '../acquisition-requests/acquisition-requests-api.models';
import { ProductStatus } from '../products/products-api.models';

/** Matches GetCatalogDashboardStatsQueryDto from GET /Dashboard/catalog-stats */
export interface CatalogDashboardStatusCount<TStatus> {
  status: TStatus;
  count: number;
}

export interface GetCatalogDashboardStatsQueryDto {
  acquisitionRequestsByStatus: CatalogDashboardStatusCount<AcquisitionRequestStatus>[];
  productsByStatus: CatalogDashboardStatusCount<ProductStatus>[];
}
