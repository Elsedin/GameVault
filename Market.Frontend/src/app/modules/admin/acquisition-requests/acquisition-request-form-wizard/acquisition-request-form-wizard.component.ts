import { Component, EventEmitter, Input, Output, inject } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { CatalogLookupItemDto } from '../../../../api-services/catalog-lookups/catalog-lookups-api.models';
import { GetAcquisitionRequestByIdQueryDto } from '../../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { ListProductsQueryDto } from '../../../../api-services/products/products-api.models';
import {
  AcquisitionRequestForm,
  AcquisitionRequestFormService,
  AcquisitionRequestItemForm
} from '../services/acquisition-request-form.service';

@Component({
  selector: 'app-acquisition-request-form-wizard',
  standalone: false,
  templateUrl: './acquisition-request-form-wizard.component.html',
  styleUrl: './acquisition-request-form-wizard.component.scss'
})
export class AcquisitionRequestFormWizardComponent {
  protected formService = inject(AcquisitionRequestFormService);

  @Input({ required: true }) form!: FormGroup<AcquisitionRequestForm>;
  @Input() publishers: CatalogLookupItemDto[] = [];
  @Input() studios: CatalogLookupItemDto[] = [];
  @Input() products: ListProductsQueryDto[] = [];
  @Input() model?: GetAcquisitionRequestByIdQueryDto;
  @Input() isLoading = false;
  @Input() errorMessage: string | null = null;
  @Input() notDraft = false;
  @Input() isEditMode = false;
  @Input() lookupsLoaded = true;
  @Input() savingLabelKey = 'ACQUISITION_REQUESTS.ADD.SAVING';

  @Output() save = new EventEmitter<void>();
  @Output() cancel = new EventEmitter<void>();
  @Output() addItem = new EventEmitter<void>();
  @Output() removeItem = new EventEmitter<number>();
  @Output() productSelected = new EventEmitter<FormGroup<AcquisitionRequestItemForm>>();

  get items() {
    return this.form.controls.items;
  }

  get detailsStepValid(): boolean {
    return this.formService.isDetailsStepValid(this.form);
  }

  get itemsStepValid(): boolean {
    return this.formService.isItemsStepValid(this.form);
  }

  onNextDetails(): void {
    this.formService.markDetailsStepTouched(this.form);
  }

  onNextItems(): void {
    this.formService.markItemsStepTouched(this.form);
  }

  onSave(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading || this.notDraft || !this.lookupsLoaded) {
      return;
    }
    this.save.emit();
  }

  lookupName(items: CatalogLookupItemDto[], id: number | null): string {
    if (id == null) {
      return '';
    }
    return items.find((item) => item.id === id)?.name ?? '';
  }

  productName(id: number | null): string {
    if (id == null) {
      return '';
    }
    return this.products.find((item) => item.id === id)?.name ?? '';
  }

  supplierLabel(): string {
    const supplierId = this.form.controls.supplierId.value;
    if (supplierId == null) {
      return '';
    }
    if (this.model?.supplierId === supplierId && this.model.supplierName) {
      return this.model.supplierName;
    }
    return String(supplierId);
  }
}
