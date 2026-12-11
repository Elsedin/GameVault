/**
 * Pagination parameters for API requests.
 * Corresponds to: PageRequest.cs (backend: page >= 1, pageSize 1..1000)
 *
 * The default is 10 records per page (it must be one of the options in fit-paginator-bar).
 * For a dropdown that needs every record, use allItemsPaging from paging-utils.ts.
 */
export class PageRequest {
  page: number;
  pageSize: number;

  constructor(page: number = 1, pageSize: number = 10) {
    this.page = page;
    this.pageSize = pageSize;
  }
}
