import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup, FormGroupDirective, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { filter, switchMap, tap } from 'rxjs';
import { CurrenciesApiService } from '../../../../api-services/currencies/currencies-api.service';
import {
  CreateExchangeRateCommand,
  ListCurrenciesQueryDto,
  ListExchangeRatesQueryDto,
  ListExchangeRatesRequest
} from '../../../../api-services/currencies/currencies-api.model';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { toUtcDateIso } from '../../../../core/forms/utc-date';
import { AppValidators } from '../../../../core/forms/validators';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { CurrencyService } from '../../../../core/services/currency/currency.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../../../shared/models/dialog-config.model';

interface ExchangeRateForm {
  currencyCode: FormControl<string | null>;
  /** how many KM one unit of the currency is worth; > 0, at most 6 decimals */
  rateToBase: FormControl<number | null>;
  validFromUtc: FormControl<Date | null>;
}

/**
 * Exchange rates (/admin/exchange-rates): rate history, manual entry, delete, and
 * fetching rates from the ECB (POST /Currencies/rates/refresh).
 *
 * Rates are not edited: a new rate applies from its date, and the old one stays for conversions in the past.
 */
@Component({
  selector: 'app-exchange-rates',
  standalone: false,
  templateUrl: './exchange-rates.component.html',
  styleUrl: './exchange-rates.component.scss'
})
export class ExchangeRatesComponent
  extends BaseListPagedComponent<ListExchangeRatesQueryDto, ListExchangeRatesRequest>
  implements OnInit
{
  private api = inject(CurrenciesApiService);
  private currencyService = inject(CurrencyService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  readonly displayedColumns = ['currencyCode', 'rateToBase', 'validFromUtc', 'source', 'actions'];

  /** currencies that can have a rate (everything except the base KM), including those that do not have a rate yet */
  currencies: ListCurrenciesQueryDto[] = [];

  readonly currencyFilter = new FormControl<string | null>(null);

  readonly rateForm = new FormGroup<ExchangeRateForm>({
    currencyCode: new FormControl<string | null>(null, [Validators.required]),
    rateToBase: new FormControl<number | null>(null, [
      Validators.required,
      // smallest positive number with 6 decimals
      Validators.min(0.000001),
      AppValidators.maxDecimals(6)
    ]),
    validFromUtc: new FormControl<Date | null>(new Date(), [Validators.required])
  });

  isSavingRate = false;
  rateFormError: string | null = null;
  isRefreshing = false;

  constructor() {
    super();
    this.request = new ListExchangeRatesRequest();
  }

  ngOnInit(): void {
    this.initList();
    this.loadCurrencies();

    this.currencyFilter.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((code) => {
        this.request.currencyCode = code;
        this.request.paging.page = 1;
        this.loadPagedData();
      });
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api
      .listRates(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (response) => {
          this.handlePageResult(response);
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  /**
   * FormGroupDirective (from the template) is needed for resetForm(): reset() of the form alone does not clear
   * the "submitted" state, so empty required fields would turn red immediately.
   */
  addRate(formDirective: FormGroupDirective): void {
    if (this.rateForm.invalid || this.isSavingRate) {
      this.rateForm.markAllAsTouched();
      return;
    }

    const value = this.rateForm.getRawValue();
    const command: CreateExchangeRateCommand = {
      currencyCode: value.currencyCode ?? '',
      rateToBase: value.rateToBase ?? 0,
      // calendar day as UTC midnight (core/forms/utc-date.ts)
      validFromUtc: toUtcDateIso(value.validFromUtc) ?? ''
    };

    this.isSavingRate = true;
    this.rateFormError = null;

    this.api.createRate(command).subscribe({
      next: () => {
        this.isSavingRate = false;
        this.toaster.success(this.translate.instant('EXCHANGE_RATES.SAVED'));
        // the same currency stays selected (several rates for the same currency are often entered)
        formDirective.resetForm({
          currencyCode: value.currencyCode,
          rateToBase: null,
          validFromUtc: new Date()
        });
        this.onRatesChanged();
      },
      error: (err) => {
        this.isSavingRate = false;
        this.rateFormError = applyServerErrors(this.rateForm, err);
      }
    });
  }

  onDelete(rate: ListExchangeRatesQueryDto): void {
    this.dialogHelper
      .confirm('EXCHANGE_RATES.DELETE_TITLE', 'EXCHANGE_RATES.DELETE_MESSAGE', {
        code: rate.currencyCode
      })
      .pipe(
        filter((result) => result?.button === DialogButton.YES),
        tap(() => this.startLoading()),
        switchMap(() => this.api.deleteRate(rate.id))
      )
      .subscribe({
        next: () => {
          this.toaster.success(this.translate.instant('EXCHANGE_RATES.DELETED'));
          this.onRatesChanged();
        },
        error: (err) => {
          this.stopLoading();
          this.toaster.error(getErrorMessage(err));
        }
      });
  }

  /** "Osvježi s ECB": the backend fetches the rates; 409 = the rate source is not enabled in configuration. */
  refreshFromProvider(): void {
    this.isRefreshing = true;

    this.api.refreshRates().subscribe({
      next: (result) => {
        this.isRefreshing = false;
        const skipped = result.skipped.length
          ? ' ' +
            this.translate.instant('EXCHANGE_RATES.REFRESH_SKIPPED', {
              codes: result.skipped.join(', ')
            })
          : '';
        this.toaster.success(
          this.translate.instant('EXCHANGE_RATES.REFRESH_DONE', {
            updated: result.updated,
            source: result.source
          }) + skipped,
          6000
        );
        this.onRatesChanged();
      },
      error: (err: HttpErrorResponse) => {
        this.isRefreshing = false;
        // the message from the backend says how the source is enabled (appsettings)
        this.dialogHelper
          .open({
            type: err.status === 409 ? DialogType.WARNING : DialogType.ERROR,
            titleKey: 'EXCHANGE_RATES.REFRESH_FAILED',
            message: getErrorMessage(err),
            buttons: [{ type: DialogButton.OK, color: 'primary' }]
          })
          .subscribe();
      }
    });
  }

  private onRatesChanged(): void {
    this.loadPagedData();
    // the public area (the "money" pipe, the converter) needs the new rates
    this.currencyService.reload();
  }

  private loadCurrencies(): void {
    this.api
      .list()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (currencies) => (this.currencies = currencies.filter((c) => !c.isBase)),
        error: (err) => this.toaster.error(getErrorMessage(err))
      });
  }
}
