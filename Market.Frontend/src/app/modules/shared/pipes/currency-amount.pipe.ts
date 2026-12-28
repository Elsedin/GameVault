import { formatCurrency } from '@angular/common';
import { inject, LOCALE_ID, Pipe, PipeTransform } from '@angular/core';

const CURRENCY_SYMBOLS: Record<string, string> = {
  BAM: 'KM',
  EUR: '€'
};

/**
 * Amount that is already in the given currency (no conversion), e.g. an order total in its payment currency.
 *
 *   {{ order.totalAmount | currencyAmount: order.currencyCode }}
 *
 * Unlike the "money" pipe, it does not depend on the currency selected in the header.
 */
@Pipe({
  name: 'currencyAmount',
  standalone: false
})
export class CurrencyAmountPipe implements PipeTransform {
  private locale = inject(LOCALE_ID);

  transform(amount: number | null | undefined, currencyCode: string | null | undefined): string {
    if (amount === null || amount === undefined || Number.isNaN(amount)) {
      return '';
    }

    const code = (currencyCode || 'BAM').toUpperCase();
    return formatCurrency(amount, this.locale, CURRENCY_SYMBOLS[code] ?? code, code, '1.2-2');
  }
}
