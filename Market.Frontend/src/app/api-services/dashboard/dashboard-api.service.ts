import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GetCatalogDashboardStatsQueryDto } from './dashboard-api.models';

@Injectable({
  providedIn: 'root'
})
export class DashboardApiService {
  private readonly baseUrl = `${environment.apiUrl}/Dashboard`;
  private http = inject(HttpClient);

  catalogStats(): Observable<GetCatalogDashboardStatsQueryDto> {
    return this.http.get<GetCatalogDashboardStatsQueryDto>(`${this.baseUrl}/catalog-stats`);
  }
}
