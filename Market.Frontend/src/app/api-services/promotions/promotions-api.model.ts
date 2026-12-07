import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Promotions (Admin)
 * Corresponds to: ListPromotionsQuery.cs
 */
export class ListPromotionsRequest extends BasePagedQuery {
  /** search by title */
  search?: string | null;
  /** true = active only, false = inactive only, null = all */
  isActive?: boolean | null;
}

/**
 * Response item for GET /Promotions (sorted by sortOrder, then id)
 * Corresponds to: ListPromotionsQueryDto.cs
 */
export interface ListPromotionsQueryDto {
  id: number;
  title: string;
  imageUrl: string;
  targetUrl: string | null;
  isActive: boolean;
  /** ISO string (UTC) or null = no limit */
  startsAtUtc: string | null;
  /** ISO string (UTC) or null = no limit */
  endsAtUtc: string | null;
  sortOrder: number;
}

/**
 * Response for GET /Promotions/{id} (same shape as a list item)
 * Corresponds to: GetPromotionByIdQueryDto.cs
 */
export type GetPromotionByIdQueryDto = ListPromotionsQueryDto;

/**
 * Paged response for GET /Promotions
 */
export type ListPromotionsResponse = PageResult<ListPromotionsQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Promotions and PUT /Promotions/{id}
 * Corresponds to: CreatePromotionCommand.cs / UpdatePromotionCommand.cs
 */
export interface UpsertPromotionCommand {
  title: string;
  imageUrl: string;
  targetUrl?: string | null;
  isActive: boolean;
  /** ISO string (UTC) or null */
  startsAtUtc?: string | null;
  /** ISO string (UTC) or null; if both dates are set, it must be after startsAtUtc */
  endsAtUtc?: string | null;
  sortOrder: number;
}
