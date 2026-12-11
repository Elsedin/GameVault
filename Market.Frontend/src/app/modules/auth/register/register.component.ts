import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { RegisterCommand } from '../../../api-services/auth/auth-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import {
  AppValidators,
  CrossFieldErrorStateMatcher,
  PASSWORD_MIN_LENGTH
} from '../../../core/forms/validators';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { isSafeReturnUrl } from '../../../core/services/auth/return-url';
import { USER_CONSTRAINTS } from '../../account/user-constraints';

/** Typed registration form. Control names match the API field names (for applyServerErrors). */
interface RegisterForm {
  firstname: FormControl<string>;
  lastname: FormControl<string>;
  email: FormControl<string>;
  password: FormControl<string>;
  /** frontend only — not sent to the API */
  confirmPassword: FormControl<string>;
  address: FormControl<string>;
  city: FormControl<string>;
}

/**
 * Customer registration (/auth/register).
 *
 * - password rule matching the backend (AppValidators.password) + a hint under the field
 * - CROSS-FIELD validator "lozinke se ne podudaraju" (AppValidators.passwordsMatch on the group);
 *   the error is shown under the confirmation field (CrossFieldErrorStateMatcher)
 * - per-field server errors (backend validator, 400) → applyServerErrors
 * - a taken email is checked by a handler on the backend (it needs the database): 409 and the message
 *   "Email je već registrovan." in the banner above the form (applyServerErrors returns ErrorDto.message)
 * - the backend returns tokens immediately: they are stored as on login, so the redirect works like login
 *   (?returnUrl if it is safe, otherwise the user's home page)
 */
@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
})
export class RegisterComponent extends BaseComponent {
  private auth = inject(AuthFacadeService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private currentUser = inject(CurrentUserService);

  private readonly limits = USER_CONSTRAINTS;
  protected readonly passwordMinLength = PASSWORD_MIN_LENGTH;
  /** the "Ponovite lozinku" field is in error when the group has the 'passwordMismatch' error too */
  protected readonly passwordMatcher = new CrossFieldErrorStateMatcher('passwordMismatch');

  readonly form = new FormGroup<RegisterForm>(
    {
      firstname: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.limits.firstnameMaxLength)]
      }),
      lastname: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.limits.lastnameMaxLength)]
      }),
      email: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.email,
          Validators.maxLength(this.limits.emailMaxLength)
        ]
      }),
      password: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, AppValidators.password]
      }),
      confirmPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required]
      }),
      address: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.limits.addressMaxLength)]
      }),
      city: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.limits.cityMaxLength)]
      })
    },
    // CROSS-FIELD: validator on the GROUP, because it compares two fields
    { validators: AppValidators.passwordsMatch('password', 'confirmPassword') }
  );

  onSubmit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    const value = this.form.getRawValue();
    const payload: RegisterCommand = {
      firstname: value.firstname.trim(),
      lastname: value.lastname.trim(),
      email: value.email.trim(),
      password: value.password,
      // empty field → null (address and city are optional)
      address: value.address.trim() || null,
      city: value.city.trim() || null
    };

    this.startLoading();
    this.auth.register(payload).subscribe({
      next: () => {
        this.stopLoading();
        // same as login: ?returnUrl only if the path is inside the app
        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        if (isSafeReturnUrl(returnUrl)) {
          this.router.navigateByUrl(returnUrl);
        } else {
          this.router.navigate([this.currentUser.getDefaultRoute()]);
        }
      },
      // "email" → error under the Email field; the general message goes in the banner above the form
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
