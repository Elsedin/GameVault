import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ConfirmOrderPaymentCommandDto,
  StartOrderPaymentCommandDto
} from './payments-api.models';

@Injectable({
  providedIn: 'root'
})
export class PaymentsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Payments`;
  private http = inject(HttpClient);

  /**
   * POST /Payments/orders/{orderId}
   * Start a card payment for the signed-in customer's unpaid order.
   */
  start(orderId: number): Observable<StartOrderPaymentCommandDto> {
    return this.http.post<StartOrderPaymentCommandDto>(`${this.baseUrl}/orders/${orderId}`, null);
  }

  /**
   * POST /Payments/{transactionId}/confirm
   * Confirm the Stripe result and mark the order paid when the payment succeeded.
   */
  confirm(transactionId: number): Observable<ConfirmOrderPaymentCommandDto> {
    return this.http.post<ConfirmOrderPaymentCommandDto>(`${this.baseUrl}/${transactionId}/confirm`, null);
  }
}
