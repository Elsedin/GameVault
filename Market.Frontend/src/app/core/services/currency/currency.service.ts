import { computed, inject, Injectable, signal } from '@angular/core';
import { CurrenciesApiService } from '../../../api-services/currencies/currencies-api.service';
import { ListCurrenciesQueryDto } from '../../../api-services/currencies/currencies-api.model';

/** Currency in which the customer wants to SEE prices. */
export interface DisplayCurrency {
  code: string;
  name: string;
  symbol: string;
  decimalPlaces: number;
  /** how many KM one unit of this currency is worth */
  rateToBase: number;
  isBase: boolean;
}

/** Base currency – used until the currency list loads (or if loading fails). */
export const BASE_CURRENCY: DisplayCurrency = {
  code: 'BAM',
  name: 'Konvertibilna marka',
  symbol: 'KM',
  decimalPlaces: 2,
  rateToBase: 1,
  isBase: true
};

/**
 * Selected currency for DISPLAY of prices (signal) + conversion from KM.
 *
 * - The currency list (GET /Currencies) is loaded once, on first use (ensureLoaded).
 * - The selection is remembered in localStorage; the default is KM.
 * - fromBase() is for display ONLY: prices, the cart, and orders are in KM, and the server calculates amounts.
 *   An exact conversion for a given date goes through GET /Currencies/convert (the /converter page).
 *
 * Not used directly in the template – for prices use the pipe: {{ product.price | money }}.
 */
@Injectable({ providedIn: 'root' })
export class CurrencyService {
  private api = inject(CurrenciesApiService);

  private readonly STORAGE_KEY = 'currency';

  private readonly _currencies = signal<DisplayCurrency[]>([BASE_CURRENCY]);
  private readonly _selectedCode = signal<string>(this.readStoredCode() ?? BASE_CURRENCY.code);
  private loadState: 'idle' | 'loading' | 'loaded' = 'idle';

  /** Currencies that can be selected (only those that have a rate). */
  readonly currencies = this._currencies.asReadonly();

  /** Selected currency; until the list is loaded (or the selected currency no longer exists) → KM. */
  readonly selected = computed<DisplayCurrency>(
    () => this._currencies().find((c) => c.code === this._selectedCode()) ?? BASE_CURRENCY
  );

  /** true when prices are shown in KM (then there is no note about an informational amount). */
  readonly isBaseSelected = computed(() => this.selected().isBase);

  /** Loads the currency list if it is not loaded yet. Can be called more than once. */
  ensureLoaded(): void {
    if (this.loadState !== 'idle') {
      return;
    }
    this.load();
  }

  /** Reloads the rates (e.g. after an admin adds a rate or refreshes the rate list). */
  reload(): void {
    if (this.loadState === 'loading') {
      return;
    }
    this.load();
  }

  select(code: string): void {
    this._selectedCode.set(code);
    try {
      localStorage.setItem(this.STORAGE_KEY, code);
    } catch {
      // localStorage is unavailable (private mode, blocked) → the selection lasts only until refresh
    }
  }

  /** Amount in KM → amount in the selected currency (unrounded; the pipe rounds it on display). */
  fromBase(amountInBase: number): number {
    return amountInBase / this.selected().rateToBase;
  }

  private load(): void {
    this.loadState = 'loading';
    this.api.list().subscribe({
      next: (items) => {
        const usable = items
          .filter((c) => c.isBase || (c.rateToBase !== null && c.rateToBase > 0))
          .map((c) => this.toDisplayCurrency(c));
        // the base currency is always in the list, even when the server does not return it first
        this._currencies.set(usable.some((c) => c.isBase) ? usable : [BASE_CURRENCY, ...usable]);
        this.loadState = 'loaded';
      },
      error: (err) => {
        // without a currency list, prices stay in KM; the next ensureLoaded() tries again
        this.loadState = 'idle';
        console.error('Load currencies error:', err);
      }
    });
  }

  private toDisplayCurrency(dto: ListCurrenciesQueryDto): DisplayCurrency {
    return {
      code: dto.code,
      name: dto.name,
      symbol: dto.symbol,
      decimalPlaces: dto.decimalPlaces,
      rateToBase: dto.isBase ? 1 : (dto.rateToBase as number),
      isBase: dto.isBase
    };
  }

  private readStoredCode(): string | null {
    try {
      return localStorage.getItem(this.STORAGE_KEY);
    } catch {
      return null;
    }
  }
}
