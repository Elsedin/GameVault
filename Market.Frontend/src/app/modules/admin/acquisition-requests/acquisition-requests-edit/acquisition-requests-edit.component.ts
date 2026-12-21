import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { forkJoin } from 'rxjs';
import { CatalogLookupItemDto } from '../../../../api-services/catalog-lookups/catalog-lookups-api.models';
import { CatalogLookupsApiService } from '../../../../api-services/catalog-lookups/catalog-lookups-api.service';
import {
  AcquisitionRequestStatus,
  GetAcquisitionRequestByIdQueryDto
} from '../../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { AcquisitionRequestsApiService } from '../../../../api-services/acquisition-requests/acquisition-requests-api.service';
import { ListProductsQueryDto, ListProductsRequest } from '../../../../api-services/products/products-api.models';
import { ProductsApiService } from '../../../../api-services/products/products-api.service';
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
  selector: 'app-acquisition-requests-edit',
  standalone: false,
  templateUrl: './acquisition-requests-edit.component.html',
  styleUrl: './acquisition-requests-edit.component.scss',
  providers: [AcquisitionRequestFormService]
})
export class AcquisitionRequestsEditComponent
  extends BaseFormComponent<GetAcquisitionRequestByIdQueryDto, FormGroup<AcquisitionRequestForm>>
  implements OnInit
{
  private api = inject(AcquisitionRequestsApiService);
  private lookupsApi = inject(CatalogLookupsApiService);
  private productsApi = inject(ProductsApiService);
  protected formService = inject(AcquisitionRequestFormService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  requestId!: number;
  publishers: CatalogLookupItemDto[] = [];
  studios: CatalogLookupItemDto[] = [];
  products: ListProductsQueryDto[] = [];
  notDraft = false;

  ngOnInit(): void {
    this.requestId = +this.route.snapshot.params['id'];
    this.initForm(true);
  }

  get items() {
    return this.form.controls.items;
  }

  addItem(): void {
    if (this.notDraft) {
      return;
    }
    this.items.push(this.formService.createItemForm());
  }

  removeItem(index: number): void {
    if (this.notDraft) {
      return;
    }
    this.items.removeAt(index);
  }

  onProductSelected(item: FormGroup<AcquisitionRequestItemForm>): void {
    const productId = item.controls.productId.value;
    const product = this.products.find((p) => p.id === productId);
    if (product && !item.controls.title.value.trim()) {
      item.controls.title.setValue(product.name);
    }
  }

  protected loadData(): void {
    this.startLoading();

    const productsRequest = new ListProductsRequest();
    productsRequest.paging.page = allItemsPaging.page;
    productsRequest.paging.pageSize = allItemsPaging.pageSize;

    forkJoin({
      request: this.api.getById(this.requestId),
      publishers: this.lookupsApi.listPublishers(),
      studios: this.lookupsApi.listDeveloperStudios(),
      products: this.productsApi.list(productsRequest)
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ request, publishers, studios, products }) => {
          this.publishers = publishers;
          this.studios = studios;
          this.products = products.items;
          this.model = request;
          this.notDraft = request.status !== AcquisitionRequestStatus.Draft;
          this.form = this.formService.createForm(request);
          if (this.notDraft) {
            this.form.disable();
          }
          this.stopLoading();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.ERROR_LOAD'));
          console.error('Load acquisition request error:', err);
          this.router.navigate(['/admin/acquisition-requests']);
        }
      });
  }

  protected save(): void {
    if (this.notDraft || this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    this.api.update(this.requestId, this.formService.toCommand(this.form)).subscribe({
      next: () => {
        this.stopLoading();
        this.toaster.success(this.translate.instant('ACQUISITION_REQUESTS.DIALOGS.SUCCESS_UPDATE'));
        this.router.navigate(['/admin/acquisition-requests']);
      },
      error: (err) => {
        this.stopLoading(applyServerErrors(this.form, err));
        console.error('Update acquisition request error:', err);
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/admin/acquisition-requests']);
  }
}
