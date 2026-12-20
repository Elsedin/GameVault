import { Injectable } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ValidationErrors,
  Validators
} from '@angular/forms';
import {
  GetPaymentTransactionByIdQueryDto,
  PaymentTransactionStatus
} from '../../../../api-services/payment-transactions/payment-transactions-api.models';

export interface PaymentTransactionForm {
  orderId: FormControl<number | null>;
  provider: FormControl<string>;
  providerPaymentId: FormControl<string>;
  status: FormControl<PaymentTransactionStatus>;
  currencyCode: FormControl<string>;
  amount: FormControl<number | null>;
  exchangeRateUsed: FormControl<number | null>;
  amountBam: FormControl<number | null>;
  failureReason: FormControl<string>;
  completedAtUtc: FormControl<string>;
}

function bamRateValidator(control: AbstractControl): ValidationErrors | null {
  const group = control as FormGroup<PaymentTransactionForm>;
  const currency = (group.controls.currencyCode.value ?? '').trim().toUpperCase();
  const rate = Number(group.controls.exchangeRateUsed.value);
  if (currency === 'BAM' && rate !== 1) {
    return { bamRate: true };
  }
  return null;
}

function amountBamValidator(control: AbstractControl): ValidationErrors | null {
  const group = control as FormGroup<PaymentTransactionForm>;
  const currency = (group.controls.currencyCode.value ?? '').trim().toUpperCase();
  const amount = Number(group.controls.amount.value);
  const amountBam = Number(group.controls.amountBam.value);

  if (currency === 'EUR' && (!(amountBam > 0))) {
    return { eurAmountBam: true };
  }

  if (currency === 'BAM' && amount > 0 && amountBam !== amount) {
    return { bamAmountBam: true };
  }

  return null;
}

@Injectable()
export class PaymentTransactionFormService {
  readonly providerMaxLength = 50;
  readonly providerPaymentIdMaxLength = 200;
  readonly failureReasonMaxLength = 500;

  readonly statusOptions: { value: PaymentTransactionStatus; labelKey: string }[] = [
    { value: PaymentTransactionStatus.Pending, labelKey: 'PAYMENT_TRANSACTIONS.STATUS.PENDING' },
    { value: PaymentTransactionStatus.Succeeded, labelKey: 'PAYMENT_TRANSACTIONS.STATUS.SUCCEEDED' },
    { value: PaymentTransactionStatus.Failed, labelKey: 'PAYMENT_TRANSACTIONS.STATUS.FAILED' },
    { value: PaymentTransactionStatus.Cancelled, labelKey: 'PAYMENT_TRANSACTIONS.STATUS.CANCELLED' }
  ];

  readonly currencyOptions = ['BAM', 'EUR'];

  createForm(transaction?: GetPaymentTransactionByIdQueryDto): FormGroup<PaymentTransactionForm> {
    const form = new FormGroup<PaymentTransactionForm>(
      {
        orderId: new FormControl<number | null>(transaction?.orderId ?? null, {
          validators: [Validators.required, Validators.min(1)]
        }),
        provider: new FormControl(transaction?.provider ?? 'Demo', {
          nonNullable: true,
          validators: [Validators.required, Validators.maxLength(this.providerMaxLength)]
        }),
        providerPaymentId: new FormControl(transaction?.providerPaymentId ?? '', {
          nonNullable: true,
          validators: [Validators.maxLength(this.providerPaymentIdMaxLength)]
        }),
        status: new FormControl<PaymentTransactionStatus>(
          transaction?.status ?? PaymentTransactionStatus.Pending,
          { nonNullable: true, validators: [Validators.required] }
        ),
        currencyCode: new FormControl(transaction?.currencyCode ?? 'BAM', {
          nonNullable: true,
          validators: [Validators.required]
        }),
        amount: new FormControl<number | null>(transaction?.amount ?? null, [
          Validators.required,
          Validators.min(0.01)
        ]),
        exchangeRateUsed: new FormControl<number | null>(transaction?.exchangeRateUsed ?? 1, [
          Validators.required,
          Validators.min(0.000001)
        ]),
        amountBam: new FormControl<number | null>(transaction?.amountBam ?? null, [
          Validators.required,
          Validators.min(0.01)
        ]),
        failureReason: new FormControl(transaction?.failureReason ?? '', {
          nonNullable: true,
          validators: [Validators.maxLength(this.failureReasonMaxLength)]
        }),
        completedAtUtc: new FormControl(this.toDateTimeLocal(transaction?.completedAtUtc), {
          nonNullable: true
        })
      },
      { validators: [bamRateValidator, amountBamValidator] }
    );

    if (transaction?.status === PaymentTransactionStatus.Succeeded) {
      form.controls.orderId.disable();
      form.controls.currencyCode.disable();
      form.controls.amount.disable();
      form.controls.exchangeRateUsed.disable();
      form.controls.amountBam.disable();
    }

    return form;
  }

  applyCurrencyDefaults(form: FormGroup<PaymentTransactionForm>): void {
    const currency = form.controls.currencyCode.value.trim().toUpperCase();
    form.controls.currencyCode.setValue(currency, { emitEvent: false });

    if (currency === 'BAM') {
      form.controls.exchangeRateUsed.setValue(1);
      const amount = form.controls.amount.value;
      if (amount != null) {
        form.controls.amountBam.setValue(amount);
      }
    }

    form.updateValueAndValidity();
  }

  toDateTimeLocal(iso: string | null | undefined): string {
    if (!iso) {
      return '';
    }
    const date = new Date(iso);
    if (Number.isNaN(date.getTime())) {
      return '';
    }
    const pad = (n: number) => String(n).padStart(2, '0');
    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
  }

  fromDateTimeLocal(value: string | null | undefined): string | null {
    if (!value) {
      return null;
    }
    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? null : date.toISOString();
  }
}
