import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  CreatePaymentTransactionCommand,
  GetPaymentTransactionByIdQueryDto,
  ListPaymentTransactionsRequest,
  ListPaymentTransactionsResponse,
  PaymentTransactionReportRequest,
  UpdatePaymentTransactionCommand
} from './payment-transactions-api.models';

@Injectable({
  providedIn: 'root'
})
export class PaymentTransactionsApiService {
  private readonly baseUrl = `${environment.apiUrl}/PaymentTransactions`;
  private http = inject(HttpClient);

  list(request?: ListPaymentTransactionsRequest): Observable<ListPaymentTransactionsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListPaymentTransactionsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetPaymentTransactionByIdQueryDto> {
    return this.http.get<GetPaymentTransactionByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreatePaymentTransactionCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdatePaymentTransactionCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  downloadReport(request: PaymentTransactionReportRequest): Observable<HttpResponse<Blob>> {
    const params = buildHttpParams(request as any);
    return this.http.get(`${this.baseUrl}/report`, {
      params,
      responseType: 'blob',
      observe: 'response'
    });
  }
}
