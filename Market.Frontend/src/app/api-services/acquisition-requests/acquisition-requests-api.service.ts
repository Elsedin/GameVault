import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  AcquisitionRequestExportRequest,
  AcquisitionRequestReportRequest,
  CreateAcquisitionRequestCommand,
  GetAcquisitionRequestByIdQueryDto,
  ImportAcquisitionRequestsResult,
  ListAcquisitionRequestsRequest,
  ListAcquisitionRequestsResponse,
  UpdateAcquisitionRequestCommand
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

  getById(id: number): Observable<GetAcquisitionRequestByIdQueryDto> {
    return this.http.get<GetAcquisitionRequestByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateAcquisitionRequestCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateAcquisitionRequestCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  downloadReport(request: AcquisitionRequestReportRequest): Observable<HttpResponse<Blob>> {
    const params = buildHttpParams(request as any);
    return this.http.get(`${this.baseUrl}/report`, {
      params,
      responseType: 'blob',
      observe: 'response'
    });
  }

  downloadExport(request: AcquisitionRequestExportRequest): Observable<HttpResponse<Blob>> {
    const params = buildHttpParams(request as any);
    return this.http.get(`${this.baseUrl}/export`, {
      params,
      responseType: 'blob',
      observe: 'response'
    });
  }

  /**
   * POST /AcquisitionRequests/import (Admin), multipart/form-data, field "file".
   * The browser sets Content-Type (including the "boundary") itself when the body is FormData.
   */
  importFile(file: File): Observable<ImportAcquisitionRequestsResult> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post<ImportAcquisitionRequestsResult>(`${this.baseUrl}/import`, formData);
  }
}
