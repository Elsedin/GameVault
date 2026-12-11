import { Component, Input } from '@angular/core';
import { AbstractControl } from '@angular/forms';
import {
  getValidationMessage,
  ValidationMessage
} from '../../../../core/forms/validation-messages';

/**
 * Translated message for the FIRST error of a form control (required, maxlength, min, server, ...).
 *
 * Inside mat-form-field (mat-error shows itself when the field is invalid and touched):
 *   <mat-error><app-fit-field-error [control]="form.controls.name" /></mat-error>
 *
 * A message specific to the form (error key → translation key):
 *   <app-fit-field-error [control]="form.controls.name"
 *                        [messages]="{ nameTaken: 'PRODUCTS.FORM.NAME_TAKEN' }" />
 *
 * Messages and translation keys are in core/forms/validation-messages.ts.
 */
@Component({
  selector: 'app-fit-field-error',
  standalone: false,
  templateUrl: './fit-field-error.component.html'
})
export class FitFieldErrorComponent {
  @Input({ required: true }) control!: AbstractControl | null;
  @Input() messages: Record<string, string> = {};

  get message(): ValidationMessage | null {
    return getValidationMessage(this.control?.errors, this.messages);
  }
}
