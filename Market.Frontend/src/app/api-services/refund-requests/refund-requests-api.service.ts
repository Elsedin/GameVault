import { HttpClient, HttpResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreateRefundRequestCommand,
  ListRefundRequestsRequest,
  ListRefundRequestsResponse,
  RefundRequestDto,
  RefundRequestReportRequest
} from './refund-requests-api.models';

@Injectable({
  providedIn: 'root'
})
export class RefundRequestsApiService {
  private readonly baseUrl = `${environment.apiUrl}/RefundRequests`;
  private http = inject(HttpClient);

  create(payload: CreateRefundRequestCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  getForOrder(orderId: number): Observable<RefundRequestDto> {
    return this.http.get<RefundRequestDto>(`${this.baseUrl}/orders/${orderId}`);
  }

  list(request?: ListRefundRequestsRequest): Observable<ListRefundRequestsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListRefundRequestsResponse>(this.baseUrl, { params });
  }

  approve(id: number): Observable<RefundRequestDto> {
    return this.http.post<RefundRequestDto>(`${this.baseUrl}/${id}/approve`, null);
  }

  reject(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/reject`, null);
  }

  downloadReport(request: RefundRequestReportRequest): Observable<HttpResponse<Blob>> {
    const params = buildHttpParams(request as any);
    return this.http.get(`${this.baseUrl}/report`, {
      params,
      responseType: 'blob',
      observe: 'response'
    });
  }
}
