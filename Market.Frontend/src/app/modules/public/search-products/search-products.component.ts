import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { ActivatedRoute, Params, Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, map, Subscription } from 'rxjs';
import { ProductsApiService } from '../../../api-services/products/products-api.service';
import {
  ListProductsQueryDto,
  ListProductsRequest
} from '../../../api-services/products/products-api.models';
import { ProductCategoriesApiService } from '../../../api-services/product-categories/product-categories-api.service';
import { ListProductCategoriesQueryDto } from '../../../api-services/product-categories/product-categories-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { allItemsPaging } from '../../../core/models/paging/paging-utils';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * Public product search (/search, anonymous).
 *
 * Filters live in the address: /search?search=mlijeko&categoryId=2. The address is the source of truth —
 * a link from the home page, refresh, and back/forward give the same result. Form fields only
 * change the address, and a change of address loads the data.
 */
@Component({
  selector: 'app-search-products',
  standalone: false,
  templateUrl: './search-products.component.html',
  styleUrl: './search-products.component.scss',
})
export class SearchProductsComponent
  extends BaseListPagedComponent<ListProductsQueryDto, ListProductsRequest>
  implements OnInit
{
  private productsApi = inject(ProductsApiService);
  private categoriesApi = inject(ProductCategoriesApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  readonly searchControl = new FormControl('', { nonNullable: true });
  readonly categoryControl = new FormControl<number | null>(null);

  categories: ListProductCategoriesQueryDto[] = [];

  /** request in progress — a new request cancels it (an older response must not overwrite a newer one) */
  private loadSubscription?: Subscription;

  constructor() {
    super();
    this.request = new ListProductsRequest();
  }

  ngOnInit(): void {
    this.loadCategories();

    // 1) address → filters → load
    this.route.queryParamMap
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((params) => {
        const search = params.get('search') ?? '';
        const categoryId = toPositiveInt(params.get('categoryId'));

        // emitEvent: false → does not fire valueChanges below (no address ↔ form loop)
        this.searchControl.setValue(search, { emitEvent: false });
        this.categoryControl.setValue(categoryId, { emitEvent: false });

        this.request.search = search || null;
        this.request.categoryId = categoryId;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    // 2) typing in search → address (only after the user pauses for 400 ms)
    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((search) => this.updateUrl({ search: search || null }));

    // 3) category choice → address
    this.categoryControl.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((categoryId) => this.updateUrl({ categoryId }));
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.loadSubscription?.unsubscribe();
    this.loadSubscription = this.productsApi
      .list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  clearFilters(): void {
    this.updateUrl({ search: null, categoryId: null });
  }

  private loadCategories(): void {
    // the dropdown needs ALL categories → allItemsPaging
    this.categoriesApi
      .list({ onlyEnabled: true, paging: allItemsPaging })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => (this.categories = response.items),
        // without categories, search still works — the filter just stays empty
        error: (err) => console.error('Load categories error:', err)
      });
  }

  /** null in queryParams removes the parameter from the address. replaceUrl: typing does not fill history. */
  private updateUrl(queryParams: Params): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams,
      queryParamsHandling: 'merge',
      replaceUrl: true
    });
  }
}

function toPositiveInt(value: string | null): number | null {
  const n = Number(value);
  return value && Number.isInteger(n) && n > 0 ? n : null;
}
