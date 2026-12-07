import { ValidationErrors } from '@angular/forms';

/**
 * Validation error message:
 *  - key/params → translation key (public/i18n/*.json) and parameters for TranslatePipe
 *  - text       → ready-made text (message from the backend, see core/forms/server-errors.ts)
 */
export interface ValidationMessage {
  key?: string;
  params?: Record<string, unknown>;
  text?: string;
}

type MessageFactory = (error: any) => ValidationMessage;

/**
 * Error key (Angular / AppValidators / Material) → message.
 * A new validator = a new line here + a key in bs.json and en.json.
 */
const DEFAULT_MESSAGES: Record<string, MessageFactory> = {
  required: () => ({ key: 'VALIDATION.REQUIRED' }),
  email: () => ({ key: 'VALIDATION.EMAIL' }),
  minlength: (e) => ({ key: 'VALIDATION.MIN_LENGTH', params: { min: e.requiredLength } }),
  maxlength: (e) => ({ key: 'VALIDATION.MAX_LENGTH', params: { max: e.requiredLength } }),
  min: (e) => ({ key: 'VALIDATION.MIN_VALUE', params: { min: e.min } }),
  max: (e) => ({ key: 'VALIDATION.MAX_VALUE', params: { max: e.max } }),
  pattern: () => ({ key: 'VALIDATION.PATTERN' }),
  // AppValidators (core/forms/validators.ts)
  integer: () => ({ key: 'VALIDATION.INTEGER' }),
  url: () => ({ key: 'VALIDATION.URL' }),
  urlOrPath: () => ({ key: 'VALIDATION.URL_OR_PATH' }),
  maxDecimals: (e) => ({ key: 'VALIDATION.MAX_DECIMALS', params: { max: e.max } }),
  dateRange: () => ({ key: 'VALIDATION.DATE_RANGE' }),
  password: (e) => ({ key: 'VALIDATION.PASSWORD', params: { min: e.minLength } }),
  passwordMismatch: () => ({ key: 'VALIDATION.PASSWORD_MATCH' }),
  // mat-datepicker: the text in the field is not a date
  matDatepickerParse: () => ({ key: 'VALIDATION.DATE' }),
};

/**
 * Returns the message for the FIRST error on the control (or null if there are no errors).
 *
 * @param errors   control.errors
 * @param custom   form-specific messages: error key → translation key,
 *                 e.g. { nameTaken: 'PRODUCTS.FORM.NAME_TAKEN' } (they take priority over the defaults)
 *
 * Not called directly in the template – use <app-fit-field-error [control]="...">.
 */
export function getValidationMessage(
  errors: ValidationErrors | null | undefined,
  custom: Record<string, string> = {}
): ValidationMessage | null {
  if (!errors) {
    return null;
  }

  // an error from the backend takes priority: that is what the server rejected
  if (typeof errors['server'] === 'string') {
    return { text: errors['server'] };
  }

  const errorKey = Object.keys(errors)[0];
  if (!errorKey) {
    return null;
  }

  if (custom[errorKey]) {
    return { key: custom[errorKey] };
  }

  const factory = DEFAULT_MESSAGES[errorKey];
  return factory ? factory(errors[errorKey]) : { key: 'VALIDATION.CUSTOM' };
}
