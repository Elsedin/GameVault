import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CatalogApiService } from '../../../api-services/catalog/catalog-api.service';
import { GetCatalogHomeQueryDto } from '../../../api-services/catalog/catalog-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

/**
 * Home (landing) page of the public area of the app.
 * Route: '' inside PublicLayoutComponent (see public-routing-module.ts).
 *
 * Data comes from GET /Catalog/home (anonymous): promotions, categories, newest products, counts.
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
  protected currentUser = inject(CurrentUserService);

  home: GetCatalogHomeQueryDto | null = null;

  ngOnInit(): void {
    this.loadHome();
  }

  loadHome(): void {
    this.startLoading();

    this.catalogApi
      .getHome({ categoryLimit: 8, productLimit: 8 })
      // the user leaves the page before the response → the response is no longer handled
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (home) => {
          this.home = home;
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading(getErrorMessage(err));
        }
      });
  }
}
