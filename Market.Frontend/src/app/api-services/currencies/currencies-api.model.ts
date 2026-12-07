import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// The base currency is BAM (KM). rateToBase = how many KM one unit of the currency is worth (EUR = 1.95583).

// === QUERIES (READ) ===

/**
 * Response item for GET /Currencies (anonymous; enabled currencies only, base first)
 * Corresponds to: ListCurrenciesQueryDto.cs
 */
export interface ListCurrenciesQueryDto {
  /** ISO 4217, e.g. "BAM", "EUR" */
  code: string;
  name: string;
  /** e.g. "KM", "€" */
  symbol: string;
  /** how many decimal places amounts in this currency are rounded to */
  decimalPlaces: number;
  isBase: boolean;
  /** rate that applies now (1 for the base); null = the currency has no rate yet */
  rateToBase: number | null;
  /** since when the current rate applies (ISO, UTC); null for the base and for a currency without a rate */
  rateValidFromUtc: string | null;
}

/**
 * Query parameters for GET /Currencies/convert (anonymous)
 * Corresponds to: ConvertCurrencyQuery.cs
 */
export interface ConvertCurrencyRequest {
  amount: number;
  from: string;
  to: string;
  /** rates that applied at that moment (ISO, UTC); without it → now */
  atUtc?: string | null;
}

/**
 * Response for GET /Currencies/convert – the server is the source of truth for conversion
 * Corresponds to: ConvertCurrencyQueryDto.cs
 */
export interface ConvertCurrencyQueryDto {
  amount: number;
  from: string;
  to: string;
  /** rounded to the target currency's decimal places */
  convertedAmount: number;
  /** effective rate from → to (6 decimal places) */
  rate: number;
  /** since when the applied rates are valid (ISO, UTC) */
  rateDateUtc: string;
}

/**
 * Query parameters for GET /Currencies/rates (Admin)
 * Corresponds to: ListExchangeRatesQuery.cs
 */
export class ListExchangeRatesRequest extends BasePagedQuery {
  currencyCode?: string | null;
}

/**
 * Response item for GET /Currencies/rates (newest first)
 * Corresponds to: ListExchangeRatesQueryDto.cs
 */
export interface ListExchangeRatesQueryDto {
  id: number;
  currencyCode: string;
  rateToBase: number;
  /** ISO string (UTC) */
  validFromUtc: string;
  /** e.g. "Ručni unos", "Frankfurter (ECB)" */
  source: string;
}

/**
 * Paged response for GET /Currencies/rates
 */
export type ListExchangeRatesResponse = PageResult<ListExchangeRatesQueryDto>;

// === COMMANDS (WRITE) ===

/**
 * Command for POST /Currencies/rates (Admin) – rates are not changed; a new one is added
 * Corresponds to: CreateExchangeRateCommand.cs
 */
export interface CreateExchangeRateCommand {
  /** a currency that is not the base, e.g. "USD" */
  currencyCode: string;
  /** > 0, at most 6 decimal places */
  rateToBase: number;
  /** ISO string (UTC) */
  validFromUtc: string;
}

/**
 * Response for POST /Currencies/rates/refresh (Admin)
 * Corresponds to: RefreshExchangeRatesCommandDto.cs
 */
export interface RefreshExchangeRatesCommandDto {
  /** number of new rates */
  updated: number;
  /** source, e.g. "Frankfurter (ECB)" */
  source: string;
  /** enabled currencies that the source does not publish (they were not updated) */
  skipped: string[];
}
