import { AbstractControl, FormGroupDirective, NgForm, ValidationErrors, ValidatorFn } from '@angular/forms';
import { ErrorStateMatcher } from '@angular/material/core';

/** Minimum password length – the same rule as on the backend (registration, new password). */
export const PASSWORD_MIN_LENGTH = 8;

/**
 * Validators that Angular does not provide (additions to Validators.required, Validators.min, ...).
 *
 * Each validator returns null when the value is valid or EMPTY – required-ness is
 * set separately with Validators.required (the same as Angular's own validators).
 * Messages for these errors are in core/forms/validation-messages.ts (VALIDATION.* keys).
 *
 * Example:
 *   sortOrder: new FormControl(0, { nonNullable: true,
 *     validators: [Validators.required, Validators.min(0), AppValidators.integer] })
 */
export class AppValidators {
  /** Whole number (no decimals). Error: { integer: true } */
  static integer(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (isEmpty(value)) {
      return null;
    }
    return Number.isInteger(Number(value)) ? null : { integer: true };
  }

  /** Absolute http(s) URL, e.g. "https://example.com/image.jpg". Error: { url: true } */
  static absoluteHttpUrl(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (isEmpty(value)) {
      return null;
    }
    return isAbsoluteHttpUrl(String(value)) ? null : { url: true };
  }

  /**
   * Absolute http(s) URL or an application route that starts with "/" (e.g. "/search?categoryId=2").
   * "//something" is not a route but another server's address. Error: { urlOrPath: true }
   */
  static httpUrlOrAppPath(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    if (isEmpty(value)) {
      return null;
    }
    const text = String(value).trim();
    const isAppPath = text.startsWith('/') && !text.startsWith('//') && !text.includes('\\');
    return isAppPath || isAbsoluteHttpUrl(text) ? null : { urlOrPath: true };
  }

  /** At most `max` decimal places (e.g. a rate with 6 decimal places). Error: { maxDecimals: { max } } */
  static maxDecimals(max: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const value = control.value;
      if (isEmpty(value) || Number.isNaN(Number(value))) {
        return null;
      }
      // decimals are counted from the text form ("1.955830" → 6); an exponent (1e-7) is not allowed
      const text = String(value);
      if (/e/i.test(text)) {
        return { maxDecimals: { max } };
      }
      const decimals = text.includes('.') ? text.split('.')[1].replace(/0+$/, '').length : 0;
      return decimals <= max ? null : { maxDecimals: { max } };
    };
  }

  /**
   * CROSS-FIELD validator – goes on the FormGroup, not on a single field, because it compares TWO fields:
   * the end (endKey) must be AFTER the start (startKey). If either field is empty → valid.
   * The error is on the group: { dateRange: true }. To show it under the "end" field, the field uses
   * CrossFieldErrorStateMatcher (below).
   *
   * Example:
   *   this.form = new FormGroup({ startsAtUtc: ..., endsAtUtc: ... },
   *     { validators: AppValidators.dateRange('startsAtUtc', 'endsAtUtc') });
   */
  static dateRange(startKey: string, endKey: string): ValidatorFn {
    return (group: AbstractControl): ValidationErrors | null => {
      const start = group.get(startKey)?.value as Date | null | undefined;
      const end = group.get(endKey)?.value as Date | null | undefined;
      if (!(start instanceof Date) || !(end instanceof Date)) {
        return null;
      }
      return end.getTime() > start.getTime() ? null : { dateRange: true };
    };
  }

  /**
   * Password by the backend rule: at least PASSWORD_MIN_LENGTH characters, at least one letter and at least
   * one digit (\p{L} = any letter, including č, ć, š...). The server checks the same rule –
   * this is only so the user sees the error immediately. Error: { password: { minLength } }
   */
  static password(control: AbstractControl): ValidationErrors | null {
    const value = control.value;
    // no trim: spaces are part of the password
    if (value === null || value === undefined || value === '') {
      return null;
    }
    const text = String(value);
    const valid = text.length >= PASSWORD_MIN_LENGTH && /\p{L}/u.test(text) && /\d/.test(text);
    return valid ? null : { password: { minLength: PASSWORD_MIN_LENGTH } };
  }

  /**
   * CROSS-FIELD validator (on the group, like dateRange): the "repeat password" field (confirmKey) must
   * match the password (passwordKey). While the confirmation is empty → valid (required catches that).
   * The error is on the group: { passwordMismatch: true }; under the confirmation field it is shown by
   * CrossFieldErrorStateMatcher('passwordMismatch').
   *
   * Example:
   *   new FormGroup({ newPassword: ..., confirmPassword: ... },
   *     { validators: AppValidators.passwordsMatch('newPassword', 'confirmPassword') });
   */
  static passwordsMatch(passwordKey: string, confirmKey: string): ValidatorFn {
    return (group: AbstractControl): ValidationErrors | null => {
      const password = group.get(passwordKey)?.value;
      const confirm = group.get(confirmKey)?.value;
      if (!confirm) {
        return null;
      }
      return password === confirm ? null : { passwordMismatch: true };
    };
  }
}

/**
 * A Material field (mat-form-field) shows mat-error only when the control ITSELF is invalid.
 * A cross-field validator's error is on the parent group, so this matcher tells the field that it is
 * in error when the group has the given error as well (e.g. 'dateRange' or 'passwordMismatch').
 *
 * Example (template):
 *   <input matInput [matDatepicker]="endPicker" formControlName="endsAtUtc"
 *          [errorStateMatcher]="dateRangeMatcher" />
 */
export class CrossFieldErrorStateMatcher implements ErrorStateMatcher {
  constructor(private readonly groupErrorKey: string) {}

  isErrorState(control: AbstractControl | null, form: FormGroupDirective | NgForm | null): boolean {
    if (!control) {
      return false;
    }
    const shown = control.touched || !!form?.submitted;
    const groupError = !!control.parent?.hasError(this.groupErrorKey);
    return shown && (control.invalid || groupError);
  }
}

function isEmpty(value: unknown): boolean {
  return value === null || value === undefined || (typeof value === 'string' && value.trim() === '');
}

function isAbsoluteHttpUrl(text: string): boolean {
  try {
    const url = new URL(text.trim());
    return url.protocol === 'http:' || url.protocol === 'https:';
  } catch {
    return false;
  }
}
