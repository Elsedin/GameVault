import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { CatalogLookupItemDto } from '../../../../../api-services/catalog-lookups/catalog-lookups-api.models';
import { CatalogLookupsApiService } from '../../../../../api-services/catalog-lookups/catalog-lookups-api.service';
import {
  GetProductByIdQueryDto,
  UpdateProductCommand
} from '../../../../../api-services/products/products-api.models';
import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import { BaseFormComponent } from '../../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../../core/forms/server-errors';
import { toUtcDateIso } from '../../../../../core/forms/utc-date';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { ProductForm, ProductFormService } from '../services/product-form.service';

@Component({
  selector: 'app-products-edit',
  standalone: false,
  templateUrl: './products-edit.component.html',
  styleUrl: './products-edit.component.scss',
  providers: [ProductFormService]
})
export class ProductsEditComponent
  extends BaseFormComponent<GetProductByIdQueryDto, FormGroup<ProductForm>>
  implements OnInit
{
  private api = inject(ProductsApiService);
  private lookupsApi = inject(CatalogLookupsApiService);
  protected formService = inject(ProductFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  productId!: number;
  /** the image is changed separately from the form (ProductImageComponent) */
  imageUrl: string | null = null;

  publishers: CatalogLookupItemDto[] = [];
  studios: CatalogLookupItemDto[] = [];
  genres: CatalogLookupItemDto[] = [];

  ngOnInit(): void {
    this.productId = +this.route.snapshot.params['id'];
    this.initForm(true);
  }

  protected loadData(): void {
    this.startLoading();

    forkJoin({
      product: this.api.getById(this.productId),
      publishers: this.lookupsApi.listPublishers(),
      studios: this.lookupsApi.listDeveloperStudios(),
      genres: this.lookupsApi.listGenres()
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ product, publishers, studios, genres }) => {
          this.publishers = publishers;
          this.studios = studios;
          this.genres = genres;
          this.model = product;
          this.imageUrl = product.coverImagePath;
          this.form = this.formService.createProductForm(product);
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(this.translate.instant('PRODUCTS.DIALOGS.ERROR_LOAD'));
          console.error('Load product error:', err);
          this.router.navigate(['/admin/products']);
        }
      });
  }

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const value = this.form.getRawValue();
    const command: UpdateProductCommand = {
      name: value.name.trim(),
      description: value.description.trim() || null,
      releaseDate: toUtcDateIso(value.releaseDate),
      publisherId: value.publisherId,
      developerStudioId: value.developerStudioId,
      priceBam: value.priceBam ?? 0,
      status: value.status,
      availableLicenseCount: value.availableLicenseCount ?? 0,
      isPublished: value.isPublished,
      genreIds: value.genreIds ?? [],
      statusChangeReason: value.statusChangeReason.trim() || null
    };

    this.api.update(this.productId, command).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('PRODUCTS.DIALOGS.SUCCESS_UPDATE'));
        this.router.navigate(['/admin/products']);
      },
      error: (err) => {
        this.stopLoading(applyServerErrors(this.form, err));
        console.error('Update product error:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/products']);
  }
}
