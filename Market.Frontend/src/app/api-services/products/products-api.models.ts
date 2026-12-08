import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Products
 * Corresponds to: ListProductsQuery.cs
 *
 * Anonymous users and customers receive only enabled products in enabled categories;
 * the admin sees everything.
 */
export class ListProductsRequest extends BasePagedQuery {
  /** search by name */
  search?: string | null;
  /** filter by genre (GameVault) */
  genreId?: number | null;
}

/**
 * Response item for GET /Products
 * Corresponds to: ListProductsQueryDto.cs
 */
export interface ListProductsQueryDto {
  id: number;
  name: string;
  description?: string | null;
  /** price in KM (base currency) */
  priceBam: number;
  isPublished: boolean;
  status: number;
  /** relative path, e.g. "/uploads/products/{guid}.webp" (display: apiUrl pipe) or null */
  coverImagePath: string | null;
}

/**
 * Response for GET /Products/{id}
 * Corresponds to: GetProductByIdQueryDto.cs
 */
export interface GetProductByIdQueryDto {
  id: number;
  name: string;
  description?: string | null;
  price: number;
  stockQuantity: number;
  categoryName: string;
  categoryId: number;
  isEnabled: boolean;
  /** relative path or null */
  imageUrl: string | null;
}

/**
 * Paged response for GET /Products
 */
export type ListProductsResponse = PageResult<ListProductsQueryDto>;

/**
 * Query parameters for GET /Products/name-available (Admin)
 * Corresponds to: CheckProductNameAvailabilityQuery.cs
 */
export interface CheckProductNameRequest {
  name: string;
  /** on update: the product that is excluded (it is not a duplicate of itself) */
  excludeId?: number | null;
}

/**
 * Response for GET /Products/name-available
 */
export interface CheckProductNameResponse {
  available: boolean;
}

/**
 * Response for POST /Products/{id}/image
 * Corresponds to: UploadProductImageCommandDto.cs
 */
export interface UploadProductImageResponse {
  /** new relative image path */
  imageUrl: string;
}

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Products
 * Corresponds to: CreateProductCommand.cs
 */
export interface CreateProductCommand {
  name: string;
  description?: string | null;
  price: number;
  /** integer ≥ 0 */
  stockQuantity: number;
  categoryId: number;
  isEnabled: boolean;
}

/**
 * Command for PUT /Products/{id}
 * Corresponds to: UpdateProductCommand.cs
 */
export interface UpdateProductCommand {
  name: string;
  description?: string | null;
  price: number;
  /** integer ≥ 0 */
  stockQuantity: number;
  categoryId: number;
  isEnabled: boolean;
}
