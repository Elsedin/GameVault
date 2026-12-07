/**
 * Standard error shape returned by the backend (Market.Shared/Dtos/ErrorDto.cs).
 *
 * code:
 *  - "validation.error"  (400) – the errors array is filled in as well
 *  - "auth.unauthorized" (401)
 *  - "auth.forbidden"    (403) – a 403 returned by the ASP.NET policy itself can have an EMPTY body
 *  - "entity.error"      (404 / 409)
 *  - "database.error"    (409)
 *  - "internal.error"    (500)
 */
export interface ErrorDto {
  code: string;
  message: string;
  traceId?: string | null;
  /** stack trace – only in the backend's Development environment */
  details?: string | null;
  errors?: FieldErrorDto[] | null;
}

/**
 * Error for a single form field (Market.Shared/Dtos/FieldErrorDto.cs).
 */
export interface FieldErrorDto {
  /** camelCase field path, e.g. "name" or "items[0].quantity" */
  field: string;
  message: string;
  errorCode?: string | null;
}
