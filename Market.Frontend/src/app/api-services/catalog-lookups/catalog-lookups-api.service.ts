import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CatalogLookupItemDto } from './catalog-lookups-api.models';

/**
 * Admin lookup lists for product forms: genres, publishers, developer studios.
 */
@Injectable({
  providedIn: 'root'
})
export class CatalogLookupsApiService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listGenres(): Observable<CatalogLookupItemDto[]> {
    return this.http.get<CatalogLookupItemDto[]>(`${this.apiUrl}/Genres`);
  }

  listPublishers(): Observable<CatalogLookupItemDto[]> {
    return this.http.get<CatalogLookupItemDto[]>(`${this.apiUrl}/Publishers`);
  }

  listDeveloperStudios(): Observable<CatalogLookupItemDto[]> {
    return this.http.get<CatalogLookupItemDto[]>(`${this.apiUrl}/DeveloperStudios`);
  }
}
