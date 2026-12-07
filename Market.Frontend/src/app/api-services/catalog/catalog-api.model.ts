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
  /** enabled categories, by name */
  categories: GetCatalogHomeQueryDtoCategory[];
  /** newest enabled products in enabled categories */
  newestProducts: GetCatalogHomeQueryDtoProduct[];
  /** active promotions within the validity period, by sortOrder */
  promotions: GetCatalogHomeQueryDtoPromotion[];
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
  price: number;
  categoryId: number;
  categoryName: string;
  /** relative path, e.g. "/uploads/products/{guid}.webp" (display: apiUrl pipe) or null */
  imageUrl: string | null;
}

export interface GetCatalogHomeQueryDtoPromotion {
  id: number;
  title: string;
  /** absolute http(s) image URL */
  imageUrl: string;
  /** absolute http(s) URL or application route ("/search?...") or null */
  targetUrl: string | null;
  sortOrder: number;
}

export interface GetCatalogHomeQueryDtoStats {
  totalCategories: number;
  totalProducts: number;
}
