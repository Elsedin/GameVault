import { registerLocaleData } from '@angular/common';
import localeBs from '@angular/common/locales/bs';
import { Injectable } from '@angular/core';
import { MAT_NATIVE_DATE_FORMATS, MatDateFormats, NativeDateAdapter } from '@angular/material/core';

/**
 * Localization of numbers, dates, and currencies (DatePipe, DecimalPipe, CurrencyPipe, mat-datepicker).
 *
 * The app always formats using Bosnian (bs-BA): 1.234,56 KM, 19.10.2026.
 * The text language (bs/en, TranslateService) changes at runtime, but Angular's LOCALE_ID is
 * set only once, at startup – so the formats stay bs-BA even when the text is in English.
 *
 * Registration and providers are in app-module.ts.
 */
export const APP_LOCALE = 'bs-BA';

/** Loads Angular's data for Bosnian (month names, decimal comma, "KM" for BAM). */
export function registerAppLocale(): void {
  registerLocaleData(localeBs, APP_LOCALE);
}

/** Date format in the datepicker field – the same as {{ datum | date: 'dd.MM.yyyy' }} in tables. */
const INPUT_DATE_FORMAT = 'dd.MM.yyyy';

/**
 * Formats for mat-datepicker: the field shows dd.MM.yyyy; the rest (month name in the calendar,
 * screen readers) is done by Intl for the bs-BA locale.
 */
export const BS_DATE_FORMATS: MatDateFormats = {
  ...MAT_NATIVE_DATE_FORMATS,
  display: { ...MAT_NATIVE_DATE_FORMATS.display, dateInput: INPUT_DATE_FORMAT }
};

/**
 * mat-datepicker adapter for the Bosnian date format.
 *
 * NativeDateAdapter formats through Intl (bs-BA → "19. 10. 2026.", and a browser without data
 * for bs may even show "2026-10-19"), and it parses typed text through Date.parse(), which does not
 * understand "19.10.2026". Here the field always displays and accepts d.M.yyyy (with or without spaces
 * and a trailing dot); everything else is done by NativeDateAdapter.
 */
@Injectable()
export class BsDateAdapter extends NativeDateAdapter {
  override parse(value: unknown, parseFormat?: unknown): Date | null {
    if (typeof value === 'string') {
      const match = /^\s*(\d{1,2})\.\s*(\d{1,2})\.\s*(\d{4})\.?\s*$/.exec(value);
      if (match) {
        const day = Number(match[1]);
        const month = Number(match[2]) - 1;
        const year = Number(match[3]);
        const date = new Date(year, month, day);
        // JS would turn 31.02.2026 into 03.03.2026 → that input is an invalid date
        const sameDay =
          date.getFullYear() === year && date.getMonth() === month && date.getDate() === day;
        return sameDay ? date : this.invalid();
      }
    }
    return super.parse(value, parseFormat);
  }

  override format(date: Date, displayFormat: object | string): string {
    if (displayFormat === INPUT_DATE_FORMAT && this.isValid(date)) {
      const day = String(date.getDate()).padStart(2, '0');
      const month = String(date.getMonth() + 1).padStart(2, '0');
      return `${day}.${month}.${date.getFullYear()}`;
    }
    return super.format(date, displayFormat as object);
  }

  /** The calendar week starts on Monday (some browsers do not know that for bs-BA). */
  override getFirstDayOfWeek(): number {
    return 1;
  }
}
