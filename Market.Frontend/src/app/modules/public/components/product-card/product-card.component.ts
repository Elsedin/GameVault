import { Component, inject, Input } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { CartService } from '../../../../core/services/cart/cart.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/**
 * Data for a product card — matches both a product from /Catalog/home and from /Products.
 */
export interface ProductCardItem {
  id: number;
  name: string;
  description?: string | null;
  /** price in KM */
  price: number;
  categoryName: string;
  imageUrl: string | null;
  /** unknown (undefined) → the "Dodaj u korpu" button is always enabled */
  stockQuantity?: number;
}

/**
 * Product card (home page, search): image, name, price in the selected currency,
 * add to cart.
 */
@Component({
  selector: 'app-product-card',
  standalone: false,
  templateUrl: './product-card.component.html',
  styleUrl: './product-card.component.scss'
})
export class ProductCardComponent {
  @Input({ required: true }) product!: ProductCardItem;

  private cart = inject(CartService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  get outOfStock(): boolean {
    return this.product.stockQuantity !== undefined && this.product.stockQuantity <= 0;
  }

  addToCart(): void {
    this.cart.add(this.product);
    this.toaster.success(
      this.translate.instant('CART.ADDED', { name: this.product.name }),
      2000
    );
  }
}
