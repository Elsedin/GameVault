import { Component, inject } from '@angular/core';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { CartService } from '../../../../core/services/cart/cart.service';
import { CART_MAX_QUANTITY, CartItem } from '../../../../core/services/cart/cart.models';

/**
 * Cart line list with quantity changes and removal.
 * Used by the cart page (/cart) and the first checkout step (/checkout).
 * State lives in CartService (a signal), so both pages always show the same cart.
 */
@Component({
  selector: 'app-cart-items',
  standalone: false,
  templateUrl: './cart-items.component.html',
  styleUrl: './cart-items.component.scss'
})
export class CartItemsComponent {
  protected cart = inject(CartService);
  protected auth = inject(AuthFacadeService);
  protected readonly maxQuantity = CART_MAX_QUANTITY;

  increment(item: CartItem): void {
    this.cart.setQuantity(item.productId, item.quantity + 1);
  }

  decrement(item: CartItem): void {
    this.cart.setQuantity(item.productId, item.quantity - 1);
  }

  /** Typed quantity; the service limits it to 1..999. */
  onQuantityChange(item: CartItem, input: HTMLInputElement): void {
    const quantity = input.valueAsNumber; // NaN for an empty field
    if (Number.isFinite(quantity)) {
      this.cart.setQuantity(item.productId, quantity);
    }
    // invalid input (empty, 0, 5000) → the field shows the real quantity from the cart.
    // Done manually, because [value] does not refresh when the cart quantity stayed the same as before.
    const current = this.cart.items().find((i) => i.productId === item.productId);
    input.value = String(current?.quantity ?? item.quantity);
  }

  remove(item: CartItem): void {
    this.cart.remove(item.productId);
  }

  saveForLater(item: CartItem): void {
    this.cart.saveForLater(item.productId);
  }
}
