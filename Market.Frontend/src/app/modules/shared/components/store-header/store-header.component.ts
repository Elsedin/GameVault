import { Component, inject } from '@angular/core';
import { CurrentUserService } from '../../../../core/services/auth/current-user.service';
import { CartService } from '../../../../core/services/cart/cart.service';

/**
 * Store header: logo, search, converter, cart (badge), currency, account.
 * Used by PublicLayoutComponent (/, /search, /cart, ...) and ClientLayoutComponent (/client/...).
 */
@Component({
  selector: 'app-store-header',
  standalone: false,
  templateUrl: './store-header.component.html',
  styleUrl: './store-header.component.scss'
})
export class StoreHeaderComponent {
  protected currentUser = inject(CurrentUserService);
  protected cart = inject(CartService);
}
