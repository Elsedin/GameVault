/**
 * Body of the "201 Created" response returned by POST endpoints that create a resource
 * (backend: CreatedAtAction(..., new { id }) → { "id": 5 }).
 */
export interface CreatedResponse {
  id: number;
}
