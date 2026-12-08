import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { CurrentUserService } from '../../../../core/services/auth/current-user.service';
import { CartService } from '../../../../core/services/cart/cart.service';

/**
 * Store header: logo, nav, search, cart, auth.
 * Used by PublicLayoutComponent and ClientLayoutComponent.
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
  private router = inject(Router);

  searchTerm = '';

  /** Games: /search without deals. Deals: /search?deals=… */
  isGamesActive(): boolean {
    const tree = this.router.parseUrl(this.router.url);
    return (
      tree.root.children['primary']?.segments[0]?.path === 'search' &&
      tree.queryParams['deals'] == null
    );
  }

  isDealsActive(): boolean {
    const tree = this.router.parseUrl(this.router.url);
    return (
      tree.root.children['primary']?.segments[0]?.path === 'search' &&
      tree.queryParams['deals'] != null
    );
  }

  submitSearch(): void {
    const q = this.searchTerm.trim();
    void this.router.navigate(['/search'], {
      queryParams: q ? { search: q } : {}
    });
  }
}
