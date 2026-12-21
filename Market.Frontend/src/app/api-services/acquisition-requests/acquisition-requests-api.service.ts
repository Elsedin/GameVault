import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  ListAcquisitionRequestsRequest,
  ListAcquisitionRequestsResponse
} from './acquisition-requests-api.models';

@Injectable({
  providedIn: 'root'
})
export class AcquisitionRequestsApiService {
  private readonly baseUrl = `${environment.apiUrl}/AcquisitionRequests`;
  private http = inject(HttpClient);

  list(request?: ListAcquisitionRequestsRequest): Observable<ListAcquisitionRequestsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListAcquisitionRequestsResponse>(this.baseUrl, { params });
  }
}
