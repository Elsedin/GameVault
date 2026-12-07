import { Injectable } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import {GetProductCategoryByIdQueryDto} from '../../../../../api-services/product-categories/product-categories-api.model';

/** Typed category form: form.controls.name.value is a string, not any. */
export interface ProductCategoryForm {
  name: FormControl<string>;
  isEnabled: FormControl<boolean>;
}

/**
 * Service for creating and managing product category forms.
 * Used in modal dialog for both create and edit operations.
 * Error messages are shown by <app-fit-field-error> (core/forms/validation-messages.ts).
 */
@Injectable()
export class ProductCategoryFormService {
  /** the same as ProductCategoryEntity.Constraints.NameMaxLength on the backend */
  readonly nameMaxLength = 100;

  /**
   * Create a product category form with validation.
   * If category data is provided, form is pre-filled (edit mode).
   */
  createCategoryForm(category?: GetProductCategoryByIdQueryDto): FormGroup<ProductCategoryForm> {
    return new FormGroup<ProductCategoryForm>({
      name: new FormControl(category?.name ?? '', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(2),
          Validators.maxLength(this.nameMaxLength)
        ]
      }),
      // a new category is active; the backend returns 409 if a category with active products is turned off
      isEnabled: new FormControl(category?.isEnabled ?? true, { nonNullable: true })
    });
  }
}
