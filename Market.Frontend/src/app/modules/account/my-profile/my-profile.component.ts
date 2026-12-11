import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, FormGroupDirective, Validators } from '@angular/forms';
import { TranslateService } from '@ngx-translate/core';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { GetMeQueryDto, UpdateMeCommand } from '../../../api-services/auth/auth-api.model';
import { BaseFormComponent } from '../../../core/components/base-classes/base-form-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import {
  AppValidators,
  CrossFieldErrorStateMatcher,
  PASSWORD_MIN_LENGTH
} from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../core/services/toaster.service';
import { USER_CONSTRAINTS } from '../user-constraints';

/** Form (a): personal details. Control names match the API field names (PUT /api/auth/me). */
interface ProfileForm {
  firstname: FormControl<string>;
  lastname: FormControl<string>;
  address: FormControl<string>;
  city: FormControl<string>;
}

/** Form (b): password change (POST /api/auth/change-password). */
interface ChangePasswordForm {
  currentPassword: FormControl<string>;
  newPassword: FormControl<string>;
  /** frontend only — not sent to the API */
  confirmPassword: FormControl<string>;
}

/**
 * "Moj profil" — the same page for an admin (/admin/profile) and a customer (/client/profile).
 * Declared in AccountModule (see account-module.ts).
 *
 * EXAMPLE: two independent forms on one page.
 * (a) profile — BaseFormComponent: this.form, loadData() = GET /api/auth/me, save() = PUT /api/auth/me
 *     (email is display-only; the order uses the address and city)
 * (b) password — its own form, state (isChangingPassword, passwordError), and submit.
 *     The server returns NEW tokens and signs out the other devices; AuthFacadeService stores
 *     the tokens (as it does on refresh), so this user stays signed in.
 */
@Component({
  selector: 'app-my-profile',
  standalone: false,
  templateUrl: './my-profile.component.html',
  styleUrl: './my-profile.component.scss'
})
export class MyProfileComponent
  extends BaseFormComponent<GetMeQueryDto, FormGroup<ProfileForm>>
  implements OnInit
{
  private authApi = inject(AuthApiService);
  private auth = inject(AuthFacadeService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);
  private destroyRef = inject(DestroyRef);

  private readonly limits = USER_CONSTRAINTS;
  protected readonly passwordMinLength = PASSWORD_MIN_LENGTH;
  /** the "Ponovite lozinku" field is in error when the group has the 'passwordMismatch' error too */
  protected readonly passwordMatcher = new CrossFieldErrorStateMatcher('passwordMismatch');

  // === (b) password change ===
  isChangingPassword = false;
  passwordError: string | null = null;

  readonly passwordForm = new FormGroup<ChangePasswordForm>(
    {
      currentPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required]
      }),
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
    this.form = this.createProfileForm();
    this.initForm(true); // the profile always exists → "edit" → loadData()
  }

  // === (a) profile ===

  protected loadData(): void {
    this.startLoading();

    this.authApi
      .getMe()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (me) => {
          this.model = me;
          // reset (rather than setValue): after loading, the form is "clean" (pristine)
          this.form.reset({
            firstname: me.firstname,
            lastname: me.lastname,
            address: me.address ?? '',
            city: me.city ?? ''
          });
          this.stopLoading();
        },
        error: (err) => this.stopLoading(getErrorMessage(err))
      });
  }

  retry(): void {
    this.loadData();
  }

  protected save(): void {
    if (this.isLoading) {
      return;
    }

    const value = this.form.getRawValue();
    const command: UpdateMeCommand = {
      firstname: value.firstname.trim(),
      lastname: value.lastname.trim(),
      // empty field → null (address and city are optional)
      address: value.address.trim() || null,
      city: value.city.trim() || null
    };

    this.startLoading();
    this.authApi.updateMe(command).subscribe({
      next: () => {
        this.stopLoading();
        // saved → the form is "clean" again, the "Sačuvaj" button stays disabled until the next edit
        this.form.markAsPristine();
        this.toaster.success(this.translate.instant('ACCOUNT.PROFILE.SAVED'));
      },
      error: (err) => this.stopLoading(applyServerErrors(this.form, err))
    });
  }

  // === (b) password change ===

  /**
   * formDirective = <form #passwordFormDirective="ngForm"> from the template. After success we call
   * formDirective.resetForm(), not only passwordForm.reset(): resetForm() also clears "submitted",
   * so empty required fields do not turn red immediately after a successful change.
   */
  changePassword(formDirective: FormGroupDirective): void {
    this.passwordForm.markAllAsTouched();
    if (this.passwordForm.invalid || this.isChangingPassword) {
      return;
    }

    const value = this.passwordForm.getRawValue();
    this.isChangingPassword = true;
    this.passwordError = null;

    this.auth
      .changePassword({ currentPassword: value.currentPassword, newPassword: value.newPassword })
      .subscribe({
        next: () => {
          this.isChangingPassword = false;
          formDirective.resetForm();
          this.toaster.success(this.translate.instant('ACCOUNT.CHANGE_PASSWORD.SUCCESS'), 5000);
        },
        error: (err) => {
          this.isChangingPassword = false;
          // wrong current password → 400 on "currentPassword" → message under that field
          this.passwordError = applyServerErrors(this.passwordForm, err);
        }
      });
  }

  private createProfileForm(): FormGroup<ProfileForm> {
    return new FormGroup<ProfileForm>({
      firstname: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.limits.firstnameMaxLength)]
      }),
      lastname: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required, Validators.maxLength(this.limits.lastnameMaxLength)]
      }),
      address: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.limits.addressMaxLength)]
      }),
      city: new FormControl('', {
        nonNullable: true,
        validators: [Validators.maxLength(this.limits.cityMaxLength)]
      })
    });
  }
}
