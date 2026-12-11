import { PageRequest } from './page-request';

/**
 * Utility functions for creating common paging configurations.
 *
 * The constants below are frozen (Object.freeze) because everyone who uses them shares them:
 * use them only for one-off calls (e.g. a dropdown). A paginated list changes
 * page/pageSize, so it needs its own object: new PageRequest() or createPaging().
 */

/**
 * Default paging (10 items per page).
 */
export const defaultPaging: Readonly<PageRequest> = Object.freeze(new PageRequest(1, 10));

/**
 * Paging for fetching all items (1000 items – backend maximum).
 * Use for dropdowns and small datasets.
 */
export const allItemsPaging: Readonly<PageRequest> = Object.freeze(new PageRequest(1, 1000));

/**
 * Large page size (100 items).
 */
export const largePaging: Readonly<PageRequest> = Object.freeze(new PageRequest(1, 100));

/**
 * Small page size (5 items).
 */
export const smallPaging: Readonly<PageRequest> = Object.freeze(new PageRequest(1, 5));

/**
 * Create a custom paging configuration.
 */
export function createPaging(page: number = 1, pageSize: number = 10): PageRequest {
  return new PageRequest(page, pageSize);
}
