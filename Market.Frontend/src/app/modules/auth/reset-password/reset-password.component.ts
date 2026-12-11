import { Component, inject, OnInit } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import {
  AppValidators,
  CrossFieldErrorStateMatcher,
  PASSWORD_MIN_LENGTH
} from '../../../core/forms/validators';
import { ErrorDto } from '../../../core/models/error-dto';
import { ToasterService } from '../../../core/services/toaster.service';

/** Control names match the API field names (a server error on "newPassword" goes under the field). */
interface ResetPasswordForm {
  newPassword: FormControl<string>;
  /** frontend only — not sent to the API */
  confirmPassword: FormControl<string>;
}

/**
 * New password (/auth/reset-password?email=...&token=...) — the page the email link opens
 * (see ForgotPasswordComponent).
 *
 * The link is invalid if the address has no email or token, or if the server rejects the token
 * (400 with an error on the "token" field: expired, already used, or wrong). In both cases the page
 * shows the same error state, with a link to request a new one, instead of the form.
 */
@Component({
  selector: 'app-reset-password',
  standalone: false,
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.scss',
})
export class ResetPasswordComponent extends BaseComponent implements OnInit {
  private authApi = inject(AuthApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  protected readonly passwordMinLength = PASSWORD_MIN_LENGTH;
  /** the "Ponovite lozinku" field is in error when the group has the 'passwordMismatch' error too */
  protected readonly passwordMatcher = new CrossFieldErrorStateMatcher('passwordMismatch');

  email = '';
  private token = '';
  /** the address has no email/token, or the server rejected them */
  linkInvalid = false;

  readonly form = new FormGroup<ResetPasswordForm>(
    {
      newPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, AppValidators.password]
      }),
      confirmPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required]
      })
    },
    { validators: AppValidators.passwordsMatch('newPassword', 'confirmPassword') }
  );

  ngOnInit(): void {
    // queryParamMap returns already decoded values (the link in the email is URL-encoded)
    const params = this.route.snapshot.queryParamMap;
    this.email = params.get('email')?.trim() ?? '';
    this.token = params.get('token')?.trim() ?? '';
    this.linkInvalid = !this.email || !this.token;
  }

  onSubmit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading || this.linkInvalid) {
      return;
    }

    this.startLoading();
    this.authApi
      .resetPassword({
        email: this.email,
        token: this.token,
        newPassword: this.form.controls.newPassword.value
      })
      .subscribe({
        next: () => {
          this.stopLoading();
          // the server signed out all of the user's sessions → sign in with the new password
          this.toaster.success(this.translate.instant('AUTH.RESET_PASSWORD.SUCCESS'));
          this.router.navigate(['/auth/login']);
        },
        error: (err: HttpErrorResponse) => {
          if (hasTokenError(err)) {
            // the form does not help here — a new link is needed
            this.linkInvalid = true;
            this.stopLoading();
            return;
          }
          // e.g. an error on "newPassword" → under the field; the rest in the banner
          this.stopLoading(applyServerErrors(this.form, err));
        }
      });
  }
}

/** 400 with an error on the "token" field = the link has expired, was already used, or is wrong. */
function hasTokenError(err: HttpErrorResponse): boolean {
  const errors = (err.error as Partial<ErrorDto> | null)?.errors;
  return (
    err.status === 400 &&
    Array.isArray(errors) &&
    errors.some((e) => e?.field?.toLowerCase() === 'token')
  );
}
