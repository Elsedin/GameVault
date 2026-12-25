import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreatedResponse } from '../../core/models/created-response';
import {
  AddCartItemCommand,
  ListCartItemsQueryDto,
  UpdateCartItemCommand
} from './cart-items-api.models';

@Injectable({
  providedIn: 'root'
})
export class CartItemsApiService {
  private readonly baseUrl = `${environment.apiUrl}/CartItems`;
  private http = inject(HttpClient);

  list(): Observable<ListCartItemsQueryDto[]> {
    return this.http.get<ListCartItemsQueryDto[]>(this.baseUrl);
  }

  listSaved(): Observable<ListCartItemsQueryDto[]> {
    return this.http.get<ListCartItemsQueryDto[]>(`${this.baseUrl}/saved`);
  }

  add(payload: AddCartItemCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateCartItemCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  saveForLater(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/save-for-later`, {});
  }

  moveToCart(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/move-to-cart`, {});
  }
}
