import { Injectable } from '@angular/core';
import { FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import {
  CreateAcquisitionRequestCommand,
  GetAcquisitionRequestByIdQueryDto,
  GetAcquisitionRequestByIdQueryDtoItem
} from '../../../../api-services/acquisition-requests/acquisition-requests-api.models';
import { AppValidators } from '../../../../core/forms/validators';
import { fromUtcDateIso, toUtcDateIso } from '../../../../core/forms/utc-date';

export interface AcquisitionRequestItemForm {
  productId: FormControl<number | null>;
  title: FormControl<string>;
  quantity: FormControl<number | null>;
  estimatedUnitCostBam: FormControl<number | null>;
}

export interface AcquisitionRequestForm {
  proposedProductName: FormControl<string>;
  description: FormControl<string>;
  releaseDate: FormControl<Date | null>;
  publisherId: FormControl<number | null>;
  developerStudioId: FormControl<number | null>;
  supplierId: FormControl<number | null>;
  proposedLicenseQty: FormControl<number | null>;
  estimatedCostBam: FormControl<number | null>;
  items: FormArray<FormGroup<AcquisitionRequestItemForm>>;
}

@Injectable()
export class AcquisitionRequestFormService {
  /** the same as AcquisitionRequestEntity.Constraints / Item constraints on the backend */
  readonly productNameMaxLength = 150;
  readonly descriptionMaxLength = 2000;
  readonly itemTitleMaxLength = 150;

  createForm(request?: GetAcquisitionRequestByIdQueryDto): FormGroup<AcquisitionRequestForm> {
    const items = new FormArray<FormGroup<AcquisitionRequestItemForm>>(
      (request?.items ?? []).map((item) => this.createItemForm(item))
    );

    return new FormGroup<AcquisitionRequestForm>({
      proposedProductName: new FormControl(request?.proposedProductName ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.productNameMaxLength)]
      }),
      description: new FormControl(request?.description ?? '', {
        nonNullable: true,
        validators: [Validators.maxLength(this.descriptionMaxLength)]
      }),
      releaseDate: new FormControl<Date | null>(fromUtcDateIso(request?.releaseDate)),
      publisherId: new FormControl<number | null>(request?.publisherId ?? null),
      developerStudioId: new FormControl<number | null>(request?.developerStudioId ?? null),
      supplierId: new FormControl<number | null>(request?.supplierId ?? null),
      proposedLicenseQty: new FormControl<number | null>(request?.proposedLicenseQty ?? null, [
        Validators.required,
        Validators.min(1),
        AppValidators.integer
      ]),
      estimatedCostBam: new FormControl<number | null>(request?.estimatedCostBam ?? null, [
        Validators.required,
        Validators.min(0)
      ]),
      items
    });
  }

  createItemForm(item?: GetAcquisitionRequestByIdQueryDtoItem): FormGroup<AcquisitionRequestItemForm> {
    return new FormGroup<AcquisitionRequestItemForm>({
      productId: new FormControl<number | null>(item?.productId ?? null),
      title: new FormControl(item?.title ?? '', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.itemTitleMaxLength)]
      }),
      quantity: new FormControl<number | null>(item?.quantity ?? 1, [
        Validators.required,
        Validators.min(1),
        AppValidators.integer
      ]),
      estimatedUnitCostBam: new FormControl<number | null>(item?.estimatedUnitCostBam ?? 0, [
        Validators.required,
        Validators.min(0)
      ])
    });
  }

  isDetailsStepValid(form: FormGroup<AcquisitionRequestForm>): boolean {
    const controls = form.controls;
    return controls.proposedProductName.valid
      && controls.description.valid
      && controls.releaseDate.valid
      && controls.publisherId.valid
      && controls.developerStudioId.valid
      && controls.supplierId.valid
      && controls.proposedLicenseQty.valid
      && controls.estimatedCostBam.valid;
  }

  isItemsStepValid(form: FormGroup<AcquisitionRequestForm>): boolean {
    return form.controls.items.valid;
  }

  markDetailsStepTouched(form: FormGroup<AcquisitionRequestForm>): void {
    const controls = form.controls;
    controls.proposedProductName.markAsTouched();
    controls.description.markAsTouched();
    controls.releaseDate.markAsTouched();
    controls.publisherId.markAsTouched();
    controls.developerStudioId.markAsTouched();
    controls.supplierId.markAsTouched();
    controls.proposedLicenseQty.markAsTouched();
    controls.estimatedCostBam.markAsTouched();
  }

  markItemsStepTouched(form: FormGroup<AcquisitionRequestForm>): void {
    form.controls.items.markAllAsTouched();
  }

  toCommand(form: FormGroup<AcquisitionRequestForm>): CreateAcquisitionRequestCommand {
    const value = form.getRawValue();
    return {
      proposedProductName: value.proposedProductName.trim(),
      description: value.description.trim() || null,
      releaseDate: toUtcDateIso(value.releaseDate),
      publisherId: value.publisherId,
      developerStudioId: value.developerStudioId,
      supplierId: value.supplierId,
      proposedLicenseQty: Number(value.proposedLicenseQty),
      estimatedCostBam: Number(value.estimatedCostBam),
      items: value.items.map((item) => ({
        productId: item.productId,
        title: item.title.trim(),
        quantity: Number(item.quantity),
        estimatedUnitCostBam: Number(item.estimatedUnitCostBam)
      }))
    };
  }
}
