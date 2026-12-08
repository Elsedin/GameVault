import { Component, inject, Input } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { CartService } from '../../../../core/services/cart/cart.service';
import { ToasterService } from '../../../../core/services/toaster.service';

/**
 * Data for a product card — matches a product from /Catalog/home (mapped) or /Products.
 */
export interface ProductCardItem {
  id: number;
  name: string;
  description?: string | null;
  /** price in KM */
  price: number;
  /** optional genre / tag line under the title */
  categoryName?: string;
  imageUrl: string | null;
  /** unknown (undefined) → the "Add to cart" button is always enabled */
  stockQuantity?: number;
  /** optional display-only discount percent for store styling (e.g. 20) */
  discountPercent?: number;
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

  get salePrice(): number {
    const pct = this.product.discountPercent;
    if (!pct || pct <= 0) {
      return this.product.price;
    }
    return Math.round(this.product.price * (1 - pct / 100) * 100) / 100;
  }

  get hasDiscount(): boolean {
    return !!this.product.discountPercent && this.product.discountPercent > 0;
  }

  addToCart(): void {
    this.cart.add({
      ...this.product,
      price: this.salePrice
    });
    this.toaster.success(
      this.translate.instant('CART.ADDED', { name: this.product.name }),
      2000
    );
  }
}
