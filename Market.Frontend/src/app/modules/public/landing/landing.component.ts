import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CatalogApiService } from '../../../api-services/catalog/catalog-api.service';
import { GetCatalogHomeQueryDto } from '../../../api-services/catalog/catalog-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { ProductCardItem } from '../components/product-card/product-card.component';

/** Simple icon map for genre tiles on the landing page. */
const GENRE_ICONS: Record<string, string> = {
  Action: 'sports_esports',
  RPG: 'swords',
  Strategy: 'psychology',
  Racing: 'directions_car',
  Adventure: 'explore',
  Indie: 'auto_awesome'
};

/**
 * Home (landing) page of the public store.
 * Data from GET /Catalog/home (anonymous).
 */
@Component({
  selector: 'app-landing',
  standalone: false,
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.scss',
})
export class LandingComponent extends BaseComponent implements OnInit {
  private catalogApi = inject(CatalogApiService);
  private destroyRef = inject(DestroyRef);

  home: GetCatalogHomeQueryDto | null = null;
  popularGames: ProductCardItem[] = [];

  /** Display-only discounts so the store layout matches the mockup. */
  private readonly demoDiscounts = [20, 15, 25, 10, 30];

  ngOnInit(): void {
    this.loadHome();
  }

  loadHome(): void {
    this.startLoading();

    this.catalogApi
      .getHome({ categoryLimit: 6, productLimit: 5 })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (home) => {
          this.home = home;
          this.popularGames = home.newestProducts.map((p, i) => ({
            id: p.id,
            name: p.name,
            description: p.description,
            price: p.priceBam,
            imageUrl: p.coverImagePath,
            categoryName: undefined,
            discountPercent: this.demoDiscounts[i % this.demoDiscounts.length]
          }));
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading(getErrorMessage(err));
        }
      });
  }

  genreIcon(name: string): string {
    return GENRE_ICONS[name] ?? 'category';
  }
}
