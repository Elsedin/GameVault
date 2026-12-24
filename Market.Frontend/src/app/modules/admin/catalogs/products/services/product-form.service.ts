import { Injectable, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import {
  GetProductByIdQueryDto,
  ProductStatus
} from '../../../../../api-services/products/products-api.models';
import { ProductsApiService } from '../../../../../api-services/products/products-api.service';
import { fromUtcDateIso } from '../../../../../core/forms/utc-date';
import { uniqueProductNameValidator } from '../validators/unique-product-name.validator';

/** Typed product form (the same shape for add and edit). */
export interface ProductForm {
  name: FormControl<string>;
  description: FormControl<string>;
  releaseDate: FormControl<Date | null>;
  publisherId: FormControl<number | null>;
  developerStudioId: FormControl<number | null>;
  priceBam: FormControl<number | null>;
  status: FormControl<ProductStatus>;
  availableLicenseCount: FormControl<number | null>;
  isPublished: FormControl<boolean>;
  genreIds: FormControl<number[]>;
  statusChangeReason: FormControl<string>;
}

/**
 * Service for creating and managing product forms.
 * Provides reusable form creation with validation for Add and Edit components.
 * Error messages are shown by <app-fit-field-error> (core/forms/validation-messages.ts).
 */
@Injectable()
export class ProductFormService {
  private api = inject(ProductsApiService);

  /** the same as ProductEntity.Constraints on the backend */
  readonly nameMaxLength = 150;
  readonly descriptionMaxLength = 1000;
  readonly statusChangeReasonMaxLength = 1000;

  readonly statusOptions: { value: ProductStatus; labelKey: string }[] = [
    { value: ProductStatus.Draft, labelKey: 'PRODUCTS.STATUS.DRAFT' },
    { value: ProductStatus.PendingApproval, labelKey: 'PRODUCTS.STATUS.PENDING_APPROVAL' },
    { value: ProductStatus.Published, labelKey: 'PRODUCTS.STATUS.PUBLISHED' },
    { value: ProductStatus.Suspended, labelKey: 'PRODUCTS.STATUS.SUSPENDED' },
    { value: ProductStatus.Withdrawn, labelKey: 'PRODUCTS.STATUS.WITHDRAWN' }
  ];

  /**
   * Create a product form with validation.
   * If product data is provided, form is pre-filled (edit mode).
   */
  createProductForm(product?: GetProductByIdQueryDto): FormGroup<ProductForm> {
    return new FormGroup<ProductForm>({
      name: new FormControl(product?.name ?? '', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(3),
          Validators.maxLength(this.nameMaxLength)
        ],
        asyncValidators: [uniqueProductNameValidator(this.api, product?.id)]
      }),
      description: new FormControl(product?.description ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.descriptionMaxLength)]
      }),
      releaseDate: new FormControl<Date | null>(fromUtcDateIso(product?.releaseDate)),
      publisherId: new FormControl<number | null>(product?.publisherId ?? null),
      developerStudioId: new FormControl<number | null>(product?.developerStudioId ?? null),
      priceBam: new FormControl<number | null>(product?.priceBam ?? null, [
        Validators.required,
        Validators.min(0),
        Validators.max(1000000)
      ]),
      status: new FormControl<ProductStatus>(product?.status ?? ProductStatus.Draft, {
        nonNullable: true,
        validators: [Validators.required]
      }),
      availableLicenseCount: new FormControl<number | null>(
        product?.availableLicenseCount ?? 0,
        [Validators.required, Validators.min(0), Validators.max(1000000)]
      ),
      isPublished: new FormControl(product?.isPublished ?? false, { nonNullable: true }),
      genreIds: new FormControl<number[]>(product?.genreIds ? [...product.genreIds] : [], {
        nonNullable: true
      }),
      statusChangeReason: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.statusChangeReasonMaxLength)]
      })
    });
  }
}
