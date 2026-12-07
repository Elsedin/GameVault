import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslateService } from '@ngx-translate/core';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { GetMeQueryDto } from '../../../api-services/auth/auth-api.model';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { CreateOrderCommand } from '../../../api-services/orders/orders-api.models';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { CartService } from '../../../core/services/cart/cart.service';
import { CurrencyService } from '../../../core/services/currency/currency.service';
import { ToasterService } from '../../../core/services/toaster.service';

/** Second-step form (typed: form.controls.note.value is a string). */
interface CheckoutDetailsForm {
  note: FormControl<string>;
  confirmed: FormControl<boolean>;
}

/**
 * EXAMPLE: Material stepper (mat-stepper) — an order in three steps.
 *
 *   1. Cart       — review and change quantities (CartItemsComponent); the step is done when the cart is not empty
 *   2. Note       — detailsForm; [stepControl] does not allow going on until the form is valid
 *   3. Confirm    — delivery address from the profile (GET /api/auth/me, display only),
 *                   POST /Orders → /client/orders/{id}
 *
 * The stepper is "linear": a step cannot be skipped until the previous one is finished.
 * The /checkout route requires sign-in (myAuthGuard in public-routing-module.ts) — a signed-out customer
 * goes to login and returns here after signing in (returnUrl).
 *
 * An order has no address of its own: with the order, the backend returns the address and city from the customer profile. That is why
 * the address is only displayed here, and it is changed on the "Moj profil" page (/client/profile).
 */
@Component({
  selector: 'app-checkout',
  standalone: false,
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.scss'
})
export class CheckoutComponent extends BaseComponent implements OnInit {
  protected cart = inject(CartService);
  protected currency = inject(CurrencyService);
  private ordersApi = inject(OrdersApiService);
  private authApi = inject(AuthApiService);
  private destroyRef = inject(DestroyRef);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  readonly noteMaxLength = 500;

  readonly detailsForm = new FormGroup<CheckoutDetailsForm>({
    note: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(this.noteMaxLength)]
    }),
    // checkbox "Potvrđujem narudžbu" — requiredTrue: it must be checked
    confirmed: new FormControl(false, { nonNullable: true, validators: [Validators.requiredTrue] })
  });

  /** customer profile (delivery address); null while it loads or if loading failed */
  profile: GetMeQueryDto | null = null;
  profileError: string | null = null;

  /** the address is complete when both fields are filled in */
  get hasDeliveryAddress(): boolean {
    return !!this.profile?.address && !!this.profile?.city;
  }

  ngOnInit(): void {
    this.authApi
      .getMe()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (profile) => (this.profile = profile),
        // the address is only information — the order can be sent without it
        error: (err) => (this.profileError = getErrorMessage(err))
      });
  }

  submit(): void {
    if (this.cart.isEmpty() || this.isLoading) {
      return;
    }
    if (this.detailsForm.invalid) {
      this.detailsForm.markAllAsTouched();
      return;
    }

    this.startLoading();

    const payload: CreateOrderCommand = {
      note: this.detailsForm.controls.note.value.trim() || null,
      // we send only the product and the quantity — the server calculates prices and discounts
      items: this.cart.items().map((item) => ({
        productId: item.productId,
        quantity: item.quantity
      }))
    };

    // Deliberately without takeUntilDestroyed: even if the user leaves the page, the order is
    // created on the server, so the cart still needs to be cleared.
    this.ordersApi.create(payload).subscribe({
      next: ({ id }) => {
        // isLoading stays true until we leave for the details (otherwise an empty cart would flash)
        this.cart.clear();
        this.toaster.success(this.translate.instant('CHECKOUT.SUCCESS'));
        this.router.navigate(['/client/orders', id]);
      },
      error: (err) => {
        // a "note" field error goes under the field; the rest (e.g. not enough stock) goes in the banner
        this.stopLoading(applyServerErrors(this.detailsForm, err));
      }
    });
  }
}
