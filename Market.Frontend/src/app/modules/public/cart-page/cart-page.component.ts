import { Component, inject } from '@angular/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { CartItem } from '../../../core/services/cart/cart.models';
import { CartService } from '../../../core/services/cart/cart.service';
import { CurrencyService } from '../../../core/services/currency/currency.service';

/**
 * Cart (/cart, anonymous). The order is placed on /checkout, which requires sign-in:
 * a signed-out user goes to login and returns to checkout (myAuthGuard + returnUrl).
 */
@Component({
  selector: 'app-cart-page',
  standalone: false,
  templateUrl: './cart-page.component.html',
  styleUrl: './cart-page.component.scss'
})
export class CartPageComponent {
  protected cart = inject(CartService);
  protected currency = inject(CurrencyService);
  protected auth = inject(AuthFacadeService);

  moveToCart(item: CartItem): void {
    this.cart.moveSavedToCart(item.productId);
  }

  removeSaved(item: CartItem): void {
    this.cart.removeSaved(item.productId);
  }
}
