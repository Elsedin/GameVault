import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { CatalogLookupItemDto } from '../../../../api-services/catalog-lookups/catalog-lookups-api.models';
import { CatalogLookupsApiService } from '../../../../api-services/catalog-lookups/catalog-lookups-api.service';
import { ListProductsQueryDto, ListProductsRequest } from '../../../../api-services/products/products-api.models';
import { ProductsApiService } from '../../../../api-services/products/products-api.service';
import { AcquisitionRequestsApiService } from '../../../../api-services/acquisition-requests/acquisition-requests-api.service';
import { GetAcquisitionRequestByIdQueryDto } from '../../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { allItemsPaging } from '../../../../core/models/paging/paging-utils';
import { ToasterService } from '../../../../core/services/toaster.service';
import {
  AcquisitionRequestForm,
  AcquisitionRequestFormService,
  AcquisitionRequestItemForm
} from '../services/acquisition-request-form.service';

@Component({
  selector: 'app-acquisition-requests-add',
  standalone: false,
  templateUrl: './acquisition-requests-add.component.html',
  styleUrl: './acquisition-requests-add.component.scss',
  providers: [AcquisitionRequestFormService]
})
export class AcquisitionRequestsAddComponent
  extends BaseFormComponent<GetAcquisitionRequestByIdQueryDto, FormGroup<AcquisitionRequestForm>>
  implements OnInit
{
  private api = inject(AcquisitionRequestsApiService);
  private lookupsApi = inject(CatalogLookupsApiService);
  private productsApi = inject(ProductsApiService);
  protected formService = inject(AcquisitionRequestFormService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  publishers: CatalogLookupItemDto[] = [];
  studios: CatalogLookupItemDto[] = [];
  products: ListProductsQueryDto[] = [];
  lookupsLoaded = false;

  ngOnInit(): void {
    this.initForm(false);
    this.loadLookups();
  }

  protected loadData(): void {
    // Not needed in add mode
  }

  get items() {
    return this.form.controls.items;
  }

  addItem(): void {
    this.items.push(this.formService.createItemForm());
  }

  removeItem(index: number): void {
    this.items.removeAt(index);
  }

  onProductSelected(item: FormGroup<AcquisitionRequestItemForm>): void {
    const productId = item.controls.productId.value;
    const product = this.products.find((p) => p.id === productId);
    if (product && !item.controls.title.value.trim()) {
      item.controls.title.setValue(product.name);
    }
  }

  private loadLookups(): void {
    const productsRequest = new ListProductsRequest();
    productsRequest.paging.page = allItemsPaging.page;
    productsRequest.paging.pageSize = allItemsPaging.pageSize;

    forkJoin({
      publishers: this.lookupsApi.listPublishers(),
      studios: this.lookupsApi.listDeveloperStudios(),
      products: this.productsApi.list(productsRequest)
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ publishers, studios, products }) => {
          this.publishers = publishers;
          this.studios = studios;
          this.products = products.items;
          this.lookupsLoaded = true;
        },
        error: (err) => {
          console.error('Load acquisition request lookups error:', err);
          this.toaster.error(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.ERROR_LOAD_LOOKUPS'));
          this.lookupsLoaded = true;
        }
      });
  }

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    this.api.create(this.formService.toCommand(this.form)).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.SUCCESS_CREATE'));
        this.router.navigate(['/admin/acquisition-requests']);
      },
      error: (err) => {
        this.stopLoading(applyServerErrors(this.form, err));
        console.error('Create acquisition request error:', err);
      }
    });
  }

  protected override initForm(isEdit: boolean): void {
    super.initForm(isEdit);
    this.form = this.formService.createForm();
  }

  onCancel(): void {
    this.router.navigate(['/admin/acquisition-requests']);
  }
}
