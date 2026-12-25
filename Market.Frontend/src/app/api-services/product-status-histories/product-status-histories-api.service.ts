import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetProductStatusHistoryByIdQueryDto,
  ListProductStatusHistoriesRequest,
  ListProductStatusHistoriesResponse
} from './product-status-histories-api.models';

@Injectable({
  providedIn: 'root'
})
export class ProductStatusHistoriesApiService {
  private readonly baseUrl = `${environment.apiUrl}/ProductStatusHistories`;
  private http = inject(HttpClient);

  list(request?: ListProductStatusHistoriesRequest): Observable<ListProductStatusHistoriesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListProductStatusHistoriesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetProductStatusHistoryByIdQueryDto> {
    return this.http.get<GetProductStatusHistoryByIdQueryDto>(`${this.baseUrl}/${id}`);
  }
}
