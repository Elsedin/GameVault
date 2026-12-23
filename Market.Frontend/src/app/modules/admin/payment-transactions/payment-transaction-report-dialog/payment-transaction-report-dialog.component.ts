import { Component, inject } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, Validators } from '@angular/forms';
import { MatDialogRef } from '@angular/material/dialog';
import { AppValidators, CrossFieldErrorStateMatcher } from '../../../../core/forms/validators';
import { toUtcDateIso } from '../../../../core/forms/utc-date';
import { PaymentTransactionReportRequest } from '../../../../api-services/payment-transactions/payment-transactions-api.models';

@Component({
  selector: 'app-payment-transaction-report-dialog',
  standalone: false,
  templateUrl: './payment-transaction-report-dialog.component.html',
  styleUrl: './payment-transaction-report-dialog.component.scss'
})
export class PaymentTransactionReportDialogComponent {
  private dialogRef = inject(MatDialogRef<PaymentTransactionReportDialogComponent>);

  readonly dateRangeMatcher = new CrossFieldErrorStateMatcher('dateRangeInclusive');

  readonly form = new FormGroup(
    {
      id: new FormControl<number | null>(null, {
        validators: [AppValidators.integer, Validators.min(1)]
      }),
      dateFrom: new FormControl<Date | null>(null),
      dateTo: new FormControl<Date | null>(null)
    },
    { validators: inclusiveDateRange('dateFrom', 'dateTo') }
  );

  constructor() {
    this.form.controls.id.valueChanges.subscribe(() => this.syncDateValidators());
    this.syncDateValidators();
  }

  get hasId(): boolean {
    const id = this.form.controls.id.value;
    return id !== null && id !== undefined && Number(id) > 0;
  }

  onCancel(): void {
    this.dialogRef.close(undefined);
  }

  onConfirm(): void {
    this.form.markAllAsTouched();
    this.syncDateValidators();
    if (this.form.invalid) {
      return;
    }

    const result: PaymentTransactionReportRequest = this.hasId
      ? { id: Number(this.form.controls.id.value) }
      : {
          dateFrom: toDateOnly(this.form.controls.dateFrom.value),
          dateTo: toDateOnly(this.form.controls.dateTo.value)
        };

    this.dialogRef.close(result);
  }

  private syncDateValidators(): void {
    const dateFrom = this.form.controls.dateFrom;
    const dateTo = this.form.controls.dateTo;

    if (this.hasId) {
      dateFrom.clearValidators();
      dateTo.clearValidators();
    } else {
      dateFrom.setValidators(Validators.required);
      dateTo.setValidators(Validators.required);
    }

    dateFrom.updateValueAndValidity({ emitEvent: false });
    dateTo.updateValueAndValidity({ emitEvent: false });
  }
}

function inclusiveDateRange(startKey: string, endKey: string) {
  return (group: AbstractControl): { dateRangeInclusive: true } | null => {
    const start = group.get(startKey)?.value as Date | null;
    const end = group.get(endKey)?.value as Date | null;
    if (!(start instanceof Date) || !(end instanceof Date)) {
      return null;
    }

    const startUtc = Date.UTC(start.getFullYear(), start.getMonth(), start.getDate());
    const endUtc = Date.UTC(end.getFullYear(), end.getMonth(), end.getDate());
    return endUtc >= startUtc ? null : { dateRangeInclusive: true };
  };
}

function toDateOnly(date: Date | null): string | null {
  const iso = toUtcDateIso(date);
  return iso ? iso.slice(0, 10) : null;
}
