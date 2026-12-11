import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { environment } from '../../../../environments/environment';
import { USER_CONSTRAINTS } from '../../account/user-constraints';

interface ForgotPasswordForm {
  email: FormControl<string>;
}

/**
 * Forgot password (/auth/forgot-password): the user enters an email, and the backend sends a link
 * /auth/reset-password?email=...&token=... (see ResetPasswordComponent).
 *
 * The backend ALWAYS responds with 204 — even when the account does not exist — so the page always
 * shows the same message. This form therefore cannot be used to learn which emails are registered.
 */
@Component({
  selector: 'app-forgot-password',
  standalone: false,
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.scss',
})
export class ForgotPasswordComponent extends BaseComponent {
  private authApi = inject(AuthApiService);

  /** In development (ng serve) the backend does not send email; it writes it to its log — the page says so too. */
  protected readonly isProduction = environment.production;

  /** true after the server responds → a message is shown instead of the form */
  sent = false;

  readonly form = new FormGroup<ForgotPasswordForm>({
    email: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.email,
        Validators.maxLength(USER_CONSTRAINTS.emailMaxLength)
      ]
    })
  });

  onSubmit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.isLoading) {
      return;
    }

    this.startLoading();
    this.authApi.forgotPassword({ email: this.form.controls.email.value.trim() }).subscribe({
      next: () => {
        this.stopLoading();
        this.sent = true;
      },
      // 400 (invalid email) or the server is unavailable — the link was definitely not sent
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }
}
