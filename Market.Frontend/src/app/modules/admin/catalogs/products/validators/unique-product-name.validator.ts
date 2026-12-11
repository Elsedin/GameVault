import { AbstractControl, AsyncValidatorFn, ValidationErrors } from '@angular/forms';
import { catchError, map, Observable, of, switchMap, timer } from 'rxjs';
import { ProductsApiService } from '../../../../../api-services/products/products-api.service';

/**
 * EXAMPLE: ASYNC VALIDATOR — the product name must be unique (asks the server).
 *
 *   name: new FormControl('', {
 *     validators: [Validators.required, ...],
 *     asyncValidators: [uniqueProductNameValidator(api, product?.id)]
 *   })
 *
 * How it works:
 * - Angular runs the async validator only after ALL sync validators pass (an empty field does not go to the server).
 * - While it waits for the response, the control (and the form) are PENDING → the template shows "Provjera naziva…",
 *   and the save button is disabled (form.pending).
 * - When the value changes, Angular CANCELS the previous validator call. That is why timer(400)
 *   before the HTTP call works as a debounce: while the user is typing, the request is not even sent.
 * - Error: { nameTaken: true } → message PRODUCTS.FORM.NAME_TAKEN.
 *
 * The server is still the source of truth: create/update check the name again (400 on the "name" field),
 * because someone else can take the name between the check and the save.
 *
 * @param excludeId on edit: id of the product being edited (it is not a duplicate of itself)
 */
export function uniqueProductNameValidator(
  api: ProductsApiService,
  excludeId?: number | null
): AsyncValidatorFn {
  return (control: AbstractControl): Observable<ValidationErrors | null> => {
    const name = String(control.value ?? '').trim();

    // unchanged name (e.g. right after opening the edit form) → no call
    if (!name || control.pristine) {
      return of(null);
    }

    return timer(400).pipe(
      switchMap(() => api.checkNameAvailable({ name, excludeId: excludeId ?? null })),
      map((response) => (response.available ? null : { nameTaken: true })),
      // the check failed (network, server) → do not block the form; the server checks on save
      catchError(() => of(null))
    );
  };
}
