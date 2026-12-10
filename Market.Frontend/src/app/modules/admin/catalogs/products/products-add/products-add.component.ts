import {Component, inject, OnInit} from '@angular/core';
import {FormGroup} from '@angular/forms';
import {Router} from '@angular/router';
import {TranslateService} from '@ngx-translate/core';
import {ProductForm, ProductFormService} from '../services/product-form.service';
import {CreateProductCommand, GetProductByIdQueryDto} from '../../../../../api-services/products/products-api.models';
import {BaseFormComponent} from '../../../../../core/components/base-classes/base-form-component';
import {ProductsApiService} from '../../../../../api-services/products/products-api.service';
import {ToasterService} from '../../../../../core/services/toaster.service';
import {applyServerErrors} from '../../../../../core/forms/server-errors';

@Component({
  selector: 'app-products-add',
  standalone: false,
  templateUrl: './products-add.component.html',
  styleUrl: './products-add.component.scss',
  providers: [ProductFormService]
})
export class ProductsAddComponent
  extends BaseFormComponent<GetProductByIdQueryDto, FormGroup<ProductForm>>
  implements OnInit {

  private api = inject(ProductsApiService);
  protected formService = inject(ProductFormService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  ngOnInit(): void {
    this.initForm(false); // Add mode
  }

  protected loadData(): void {
    // Not needed in add mode
  }

  protected save(): void {
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();

    const value = this.form.getRawValue();
    const command: CreateProductCommand = {
      name: value.name.trim(),
      description: value.description.trim() || null,
      priceBam: value.priceBam ?? 0,
      isPublished: value.isPublished
    };

    this.api.create(command).subscribe({
      next: ({ id }) => {
        this.stopLoading();
        // the image is added on the edit page (upload needs the product id)
        this.toaster.success(this.translate.instant('PRODUCTS.DIALOGS.SUCCESS_CREATE_ADD_IMAGE'));
        this.router.navigate(['/admin/products', id, 'edit']);
      },
      error: (err) => {
        // field errors go into mat-error, the general message into the error-banner; the form stays filled in
        this.stopLoading(applyServerErrors(this.form, err));
        console.error('Create product error:', err);
      }
    });
  }

  protected override initForm(isEdit: boolean): void {
    super.initForm(isEdit);
    this.form = this.formService.createProductForm();
  }

  onCancel(): void {
    this.router.navigate(['/admin/products']);
  }
}
