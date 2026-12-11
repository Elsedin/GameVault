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
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ProductCardItem } from '../components/product-card/product-card.component';

/**
 * Public product search (/search, anonymous).
 * Filters live in the address: /search?search=...&genreId=2.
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
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private destroyRef = inject(DestroyRef);

  readonly searchControl = new FormControl('', { nonNullable: true });

  private loadSubscription?: Subscription;

  constructor() {
    super();
    this.request = new ListProductsRequest();
  }

  ngOnInit(): void {
    this.route.queryParamMap
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((params) => {
        const search = params.get('search') ?? '';
        const genreId = toPositiveInt(params.get('genreId'));

        this.searchControl.setValue(search, { emitEvent: false });

        this.request.search = search || null;
        this.request.genreId = genreId;
        this.request.paging.page = 1;
        this.loadPagedData();
      });

    this.searchControl.valueChanges
      .pipe(
        map((value) => value.trim()),
        debounceTime(400),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((search) => this.updateUrl({ search: search || null }));
  }

  toCard(product: ListProductsQueryDto): ProductCardItem {
    return {
      id: product.id,
      name: product.name,
      description: product.description,
      price: product.priceBam,
      imageUrl: product.coverImagePath
    };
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
    this.updateUrl({ search: null, genreId: null });
  }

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
