import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ListProductsRequest,
  ListProductsResponse,
  GetProductByIdQueryDto,
  CreateProductCommand,
  UpdateProductCommand,
  CheckProductNameRequest,
  CheckProductNameResponse,
  UploadProductImageResponse,
  ListProductReviewsRequest,
  ListProductReviewsResponse,
  ProductRatingSummaryDto,
  ProductReviewDto,
  UpsertProductReviewCommand
} from './products-api.models';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

@Injectable({
  providedIn: 'root'
})
export class ProductsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Products`;
  private http = inject(HttpClient);

  /**
   * GET /Products
   * List products with optional query parameters (search, genreId, paging).
   */
  list(request?: ListProductsRequest): Observable<ListProductsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;

    return this.http.get<ListProductsResponse>(this.baseUrl, {
      params,
    });
  }

  /**
   * GET /Products/{id}
   * Get a single product by ID.
   */
  getById(id: number): Observable<GetProductByIdQueryDto> {
    return this.http.get<GetProductByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * GET /Products/{id}/reviews (anonymous)
   * Public paged reviews, newest first.
   */
  listReviews(id: number, request?: ListProductReviewsRequest): Observable<ListProductReviewsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListProductReviewsResponse>(`${this.baseUrl}/${id}/reviews`, { params });
  }

  /**
   * GET /Products/{id}/reviews/summary (anonymous)
   */
  getReviewSummary(id: number): Observable<ProductRatingSummaryDto> {
    return this.http.get<ProductRatingSummaryDto>(`${this.baseUrl}/${id}/reviews/summary`);
  }

  /**
   * GET /Products/{id}/reviews/me → 404 when the signed-in customer has not reviewed this product yet.
   */
  getMyReview(id: number): Observable<ProductReviewDto> {
    return this.http.get<ProductReviewDto>(`${this.baseUrl}/${id}/reviews/me`);
  }

  /**
   * PUT /Products/{id}/reviews
   * Create or update the signed-in customer's review. Allowed only after a paid order that contains the product.
   */
  upsertReview(id: number, payload: UpsertProductReviewCommand): Observable<ProductReviewDto> {
    return this.http.put<ProductReviewDto>(`${this.baseUrl}/${id}/reviews`, payload);
  }

  /**
   * GET /Products/name-available?name=&excludeId= (Admin)
   * Whether the name is available (case-insensitive). Used by the form's async validator;
   * create/update on the server still check uniqueness themselves.
   */
  checkNameAvailable(request: CheckProductNameRequest): Observable<CheckProductNameResponse> {
    const params = buildHttpParams(request as any);
    return this.http.get<CheckProductNameResponse>(`${this.baseUrl}/name-available`, { params });
  }

  /**
   * POST /Products
   * Create a new product.
   * @returns { id } of the newly created product
   */
  create(payload: CreateProductCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  /**
   * PUT /Products/{id}
   * Update an existing product.
   */
  update(id: number, payload: UpdateProductCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * DELETE /Products/{id}
   * Delete a product.
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  /**
   * POST /Products/{id}/image (Admin), multipart/form-data, field "file".
   * The browser sets Content-Type (including the "boundary") itself when the body is FormData – do not set it manually.
   * The old image is deleted on the server.
   */
  uploadImage(id: number, file: File): Observable<UploadProductImageResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<UploadProductImageResponse>(`${this.baseUrl}/${id}/image`, formData);
  }

  /**
   * DELETE /Products/{id}/image (Admin) → 204
   */
  deleteImage(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}/image`);
  }
}
