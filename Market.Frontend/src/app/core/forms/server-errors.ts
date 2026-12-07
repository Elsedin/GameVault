import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup } from '@angular/forms';
import { getErrorMessage } from '../interceptors/error-logging-interceptor.service';
import { ErrorDto } from '../models/error-dto';

/**
 * Shows a backend error in a reactive form.
 *
 * 1) For each item in ErrorDto.errors, sets the error { server: message } on the control
 *    whose path matches the field (camelCase, e.g. "name" or "items[0].quantity").
 *    Fields that are not in the form are skipped – their message is already in ErrorDto.message.
 * 2) Returns the general message (ErrorDto.message) for the component to show on the form.
 *
 * The "server" error disappears as soon as the user changes the control's value
 * (Angular then runs the validators again).
 *
 * Example (component):
 *   error: (err) => this.stopLoading(applyServerErrors(this.form, err))
 *
 * Example (template, next to mat-error):
 *   @if (form.get('name')?.hasError('server')) {
 *     <mat-error>{{ form.get('name')?.getError('server') }}</mat-error>
 *   }
 */
export function applyServerErrors(form: FormGroup, error: HttpErrorResponse): string {
  const fieldErrors = (error.error as Partial<ErrorDto> | null)?.errors;

  if (Array.isArray(fieldErrors)) {
    // if the backend returns several messages for the same field, we show them together
    const messagesByPath = new Map<string, string[]>();

    for (const fieldError of fieldErrors) {
      if (!fieldError?.field || !fieldError.message) {
        continue;
      }
      const path = toControlPath(fieldError.field);
      messagesByPath.set(path, [...(messagesByPath.get(path) ?? []), fieldError.message]);
    }

    messagesByPath.forEach((messages, path) => {
      const control = form.get(path);
      if (!control) {
        return; // the field does not exist on the form
      }
      control.setErrors({ ...(control.errors ?? {}), server: messages.join(' ') });
      control.markAsTouched(); // so mat-error shows immediately
    });
  }

  return getErrorMessage(error);
}

/**
 * "items[0].quantity" → "items.0.quantity" (the format FormGroup.get() understands).
 */
function toControlPath(field: string): string {
  return field.replace(/\[(\d+)\]/g, '.$1');
}
