import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/** Matches Market.Domain.Entities.Catalog.ProductStatus */
export enum ProductStatus {
  Draft = 1,
  PendingApproval = 2,
  Published = 3,
  Suspended = 4,
  Withdrawn = 5
}

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Products
 * Corresponds to: ListProductsQuery.cs
 *
 * Anonymous users and customers receive only published products;
 * the admin sees everything.
 */
export class ListProductsRequest extends BasePagedQuery {
  /** search by name, description, genre, publisher, or developer studio */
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
  /** price in BAM (base currency) */
  priceBam: number;
  isPublished: boolean;
  status: ProductStatus;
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
  releaseDate: string | null;
  publisherId: number | null;
  publisherName: string | null;
  developerStudioId: number | null;
  developerStudioName: string | null;
  priceBam: number;
  status: ProductStatus;
  availableLicenseCount: number;
  isPublished: boolean;
  /** relative path or null */
  coverImagePath: string | null;
  genreIds: number[];
}

/**
 * Paged response for GET /Products
 */
export type ListProductsResponse = PageResult<ListProductsQueryDto>;

/** Matches ProductReviewEntity.Constraints on the backend. */
export const PRODUCT_REVIEW_MIN_RATING = 1;
export const PRODUCT_REVIEW_MAX_RATING = 5;
export const PRODUCT_REVIEW_COMMENT_MAX_LENGTH = 1000;

/**
 * Response item for GET /Products/{id}/reviews
 * Corresponds to: ProductReviewDto.cs
 */
export interface ProductReviewDto {
  id: number;
  productId: number;
  userId: number;
  customerName: string;
  rating: number;
  comment: string;
  createdAtUtc: string;
  modifiedAtUtc: string | null;
  /** Last change of the review: modifiedAtUtc when updated, otherwise createdAtUtc. */
  reviewedAtUtc: string;
}

/**
 * Response for GET /Products/{id}/reviews/summary
 * Corresponds to: ProductRatingSummaryDto.cs
 */
export interface ProductRatingSummaryDto {
  productId: number;
  averageRating: number;
  reviewCount: number;
}

/**
 * Query parameters for GET /Products/{id}/reviews
 */
export class ListProductReviewsRequest extends BasePagedQuery {}

export type ListProductReviewsResponse = PageResult<ProductReviewDto>;

/**
 * Command for PUT /Products/{id}/reviews
 * Corresponds to: UpsertProductReviewCommand.cs (product id comes from the route)
 */
export interface UpsertProductReviewCommand {
  rating: number;
  comment: string;
}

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
  releaseDate?: string | null;
  publisherId?: number | null;
  developerStudioId?: number | null;
  priceBam: number;
  status?: ProductStatus | null;
  availableLicenseCount: number;
  isPublished: boolean;
  genreIds: number[];
  statusChangeReason?: string | null;
}

/**
 * Command for PUT /Products/{id}
 * Corresponds to: UpdateProductCommand.cs
 */
export interface UpdateProductCommand {
  name: string;
  description?: string | null;
  releaseDate?: string | null;
  publisherId?: number | null;
  developerStudioId?: number | null;
  priceBam: number;
  status: ProductStatus;
  availableLicenseCount: number;
  isPublished: boolean;
  genreIds: number[];
  statusChangeReason?: string | null;
}
