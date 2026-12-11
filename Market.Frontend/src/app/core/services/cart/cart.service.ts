import { computed, Injectable, signal } from '@angular/core';
import { CART_MAX_QUANTITY, CartItem, CartProduct } from './cart.models';

/**
 * Customer cart: state in a signal, a copy in localStorage (survives a refresh).
 *
 * Components read the signals (items(), itemCount(), total()) and change the cart only through
 * this service's methods. State is never mutated in place – a new array is always set,
 * so the signal notifies everyone who reads it (header badge, cart page, checkout).
 */
@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly STORAGE_KEY = 'market_cart_v1';

  private readonly _items = signal<CartItem[]>(this.readStorage());

  /** cart items (readonly) */
  readonly items = this._items.asReadonly();

  /** number of distinct products (header badge) */
  readonly itemCount = computed(() => this._items().length);

  /** total quantity of all items */
  readonly totalQuantity = computed(() =>
    this._items().reduce((sum, item) => sum + item.quantity, 0)
  );

  /** total in KM at cart prices (informational – the server calculates the final amount) */
  readonly total = computed(() =>
    this._items().reduce((sum, item) => sum + item.price * item.quantity, 0)
  );

  readonly isEmpty = computed(() => this._items().length === 0);

  /** Adds a product; if it is already in the cart, increases the quantity. */
  add(product: CartProduct, quantity = 1): void {
    const existing = this._items().find((i) => i.productId === product.id);

    if (existing) {
      this.setQuantity(product.id, existing.quantity + quantity);
      return;
    }

    this.update([
      ...this._items(),
      {
        productId: product.id,
        name: product.name,
        price: product.price,
        quantity: clampQuantity(quantity),
        imageUrl: product.imageUrl ?? null
      }
    ]);
  }

  /** Sets the exact quantity (1..999). */
  setQuantity(productId: number, quantity: number): void {
    this.update(
      this._items().map((item) =>
        item.productId === productId ? { ...item, quantity: clampQuantity(quantity) } : item
      )
    );
  }

  remove(productId: number): void {
    this.update(this._items().filter((item) => item.productId !== productId));
  }

  clear(): void {
    this.update([]);
  }

  private update(items: CartItem[]): void {
    this._items.set(items);
    try {
      localStorage.setItem(this.STORAGE_KEY, JSON.stringify(items));
    } catch {
      // localStorage is unavailable or full → the cart works until the page is refreshed
    }
  }

  /**
   * localStorage can contain anything (an old app version, a manual edit),
   * so we keep only valid items.
   */
  private readStorage(): CartItem[] {
    try {
      const parsed: unknown = JSON.parse(localStorage.getItem(this.STORAGE_KEY) ?? '[]');
      if (!Array.isArray(parsed)) {
        return [];
      }
      return parsed
        .filter(
          (i): i is CartItem =>
            !!i &&
            Number.isInteger(i.productId) &&
            typeof i.name === 'string' &&
            typeof i.price === 'number' &&
            Number.isInteger(i.quantity)
        )
        .map((i) => ({ ...i, quantity: clampQuantity(i.quantity), imageUrl: i.imageUrl ?? null }));
    } catch {
      return [];
    }
  }
}

function clampQuantity(quantity: number): number {
  const whole = Math.trunc(Number(quantity));
  return Number.isFinite(whole) ? Math.min(Math.max(whole, 1), CART_MAX_QUANTITY) : 1;
}
