import { inject } from '@angular/core';
import { CanDeactivateFn } from '@angular/router';
import { map } from 'rxjs';
import { DialogButton } from '../models/dialog-config.model';
import { DialogHelperService } from '../services/dialog-helper.service';

/**
 * A component that knows whether it has unsaved changes (most often: form.dirty && !saving).
 */
export interface HasUnsavedChanges {
  hasUnsavedChanges(): boolean;
}

/**
 * CanDeactivate guard: before leaving a page with unsaved changes, asks the user
 * (fit-confirm-dialog via DialogHelperService). "Da" → leaves the page, "Ne" → stays.
 *
 * Route:
 *   { path: 'orders/:id/edit', component: OrderEditComponent, canDeactivate: [unsavedChangesGuard] }
 *
 * The guard covers navigation INSIDE the app (a link, the browser back button). Closing the tab
 * or refreshing is handled by the component via 'window:beforeunload' (see OrderEditComponent).
 */
export const unsavedChangesGuard: CanDeactivateFn<HasUnsavedChanges> = (component) => {
  if (!component.hasUnsavedChanges()) {
    return true;
  }

  return inject(DialogHelperService)
    .confirmUnsavedChanges()
    .pipe(map((result) => result?.button === DialogButton.YES));
};
