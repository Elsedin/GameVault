// === QUERIES (READ) ===

/**
 * Query parameters for GET /Catalog/home
 * Corresponds to: GetCatalogHomeQuery.cs (backend limits: categories 1..50, products 1..100)
 */
export interface GetCatalogHomeRequest {
  categoryLimit?: number | null;
  productLimit?: number | null;
}

/**
 * Response for GET /Catalog/home (public home page)
 * Corresponds to: GetCatalogHomeQueryDto.cs
 */
export interface GetCatalogHomeQueryDto {
  /** genres used as browse categories */
  categories: GetCatalogHomeQueryDtoCategory[];
  /** newest published products */
  newestProducts: GetCatalogHomeQueryDtoProduct[];
  stats: GetCatalogHomeQueryDtoStats;
}

export interface GetCatalogHomeQueryDtoCategory {
  id: number;
  name: string;
}

export interface GetCatalogHomeQueryDtoProduct {
  id: number;
  name: string;
  description: string | null;
  /** price in KM (base currency) */
  priceBam: number;
  /** relative path, e.g. "/uploads/products/{guid}.webp", or null */
  coverImagePath: string | null;
}

export interface GetCatalogHomeQueryDtoStats {
  totalCategories: number;
  totalProducts: number;
}
