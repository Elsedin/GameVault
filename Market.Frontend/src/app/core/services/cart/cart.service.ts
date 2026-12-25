import { HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { TranslateService } from '@ngx-translate/core';
import { catchError, concatMap, finalize, forkJoin, from, map, Observable, of } from 'rxjs';
import { CartItemsApiService } from '../../../api-services/cart-items/cart-items-api.service';
import { ListCartItemsQueryDto } from '../../../api-services/cart-items/cart-items-api.models';
import { getErrorMessage } from '../../interceptors/error-logging-interceptor.service';
import { AuthFacadeService } from '../auth/auth-facade.service';
import { ToasterService } from '../toaster.service';
import { CART_MAX_QUANTITY, CartItem, CartProduct } from './cart.models';

/**
 * Customer cart.
 *
 * Guest: signal + localStorage.
 * Signed-in: GET/POST/PUT/DELETE /CartItems, including save for later.
 * After login or register, leftover guest items are merged into the server cart.
 *
 * Components read the signals (items(), itemCount(), total()) and change the cart only through
 * this service's methods.
 */
@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly STORAGE_KEY = 'market_cart_v1';

  private api = inject(CartItemsApiService);
  private auth = inject(AuthFacadeService);
  private toaster = inject(ToasterService);
  private translate = inject(TranslateService);

  private readonly _items = signal<CartItem[]>([]);
  private readonly _savedItems = signal<CartItem[]>([]);
  private readonly _isLoading = signal(false);

  readonly items = this._items.asReadonly();
  readonly savedItems = this._savedItems.asReadonly();
  readonly isLoading = this._isLoading.asReadonly();

  readonly itemCount = computed(() => this._items().length);

  readonly totalQuantity = computed(() =>
    this._items().reduce((sum, item) => sum + item.quantity, 0)
  );

  readonly total = computed(() =>
    this._items().reduce((sum, item) => sum + item.price * item.quantity, 0)
  );

  readonly isEmpty = computed(() => this._items().length === 0);

  constructor() {
    toObservable(this.auth.isAuthenticated).subscribe((signedIn) => {
      if (signedIn) {
        this.mergeGuestCartThenLoad();
      } else {
        this._isLoading.set(false);
        this._savedItems.set([]);
        this._items.set(this.readStorage());
      }
    });
  }

  add(product: CartProduct, quantity = 1): void {
    if (this.auth.isAuthenticated()) {
      this.api.add({ productId: product.id, quantity: clampQuantity(quantity) }).subscribe({
        next: () => this.loadFromServer(),
        error: (err) => this.showError(err)
      });
      return;
    }

    const existing = this._items().find((i) => i.productId === product.id);

    if (existing) {
      this.setQuantity(product.id, existing.quantity + quantity);
      return;
    }

    this.updateLocal([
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

  setQuantity(productId: number, quantity: number): void {
    const nextQuantity = clampQuantity(quantity);

    if (this.auth.isAuthenticated()) {
      const item = this._items().find((i) => i.productId === productId);
      if (!item?.id) {
        return;
      }

      this.api.update(item.id, { quantity: nextQuantity }).subscribe({
        next: () => this.loadFromServer(),
        error: (err) => this.showError(err)
      });
      return;
    }

    this.updateLocal(
      this._items().map((item) =>
        item.productId === productId ? { ...item, quantity: nextQuantity } : item
      )
    );
  }

  remove(productId: number): void {
    if (this.auth.isAuthenticated()) {
      const item = this._items().find((i) => i.productId === productId);
      if (!item?.id) {
        return;
      }

      this.api.delete(item.id).subscribe({
        next: () => this.loadFromServer(),
        error: (err) => this.showError(err)
      });
      return;
    }

    this.updateLocal(this._items().filter((item) => item.productId !== productId));
  }

  saveForLater(productId: number): void {
    if (!this.auth.isAuthenticated()) {
      return;
    }

    const item = this._items().find((i) => i.productId === productId);
    if (!item?.id) {
      return;
    }

    this.api.saveForLater(item.id).subscribe({
      next: () => this.loadFromServer(),
      error: (err) => this.showError(err)
    });
  }

  moveSavedToCart(productId: number): void {
    if (!this.auth.isAuthenticated()) {
      return;
    }

    const item = this._savedItems().find((i) => i.productId === productId);
    if (!item?.id) {
      return;
    }

    this.api.moveToCart(item.id).subscribe({
      next: () => this.loadFromServer(),
      error: (err) => this.showError(err)
    });
  }

  removeSaved(productId: number): void {
    if (!this.auth.isAuthenticated()) {
      return;
    }

    const item = this._savedItems().find((i) => i.productId === productId);
    if (!item?.id) {
      return;
    }

    this.api.delete(item.id).subscribe({
      next: () => this.loadFromServer(),
      error: (err) => this.showError(err)
    });
  }

  clear(): void {
    if (this.auth.isAuthenticated()) {
      const ids = this._items()
        .map((item) => item.id)
        .filter((id): id is number => id != null);

      if (ids.length === 0) {
        this._items.set([]);
        return;
      }

      forkJoin(ids.map((id) => this.api.delete(id))).subscribe({
        next: () => this._items.set([]),
        error: (err) => this.showError(err)
      });
      return;
    }

    this.updateLocal([]);
  }

  private mergeGuestCartThenLoad(): void {
    const guestItems = this.readStorage();
    if (guestItems.length === 0) {
      this.loadFromServer(true);
      return;
    }

    this._isLoading.set(true);
    this.api.list().subscribe({
      next: (serverRows) => this.mergeGuestItems(guestItems, serverRows),
      error: (err) => {
        this._isLoading.set(false);
        this.showError(err);
      }
    });
  }

  private mergeGuestItems(guestItems: CartItem[], serverRows: ListCartItemsQueryDto[]): void {
    from(guestItems)
      .pipe(
        concatMap((guest) =>
          this.mergeOneGuestItem(guest, serverRows).pipe(
            map(() => {
              this.dropGuestProduct(guest.productId);
              return true;
            }),
            catchError((err) => {
              this.showError(err);
              return of(false);
            })
          )
        ),
        finalize(() => this.loadFromServer(true))
      )
      .subscribe();
  }

  private mergeOneGuestItem(
    guest: CartItem,
    serverRows: ListCartItemsQueryDto[]
  ): Observable<void> {
    const existing = serverRows.find((row) => row.productId === guest.productId);
    if (existing) {
      return this.api.update(existing.id, {
        quantity: clampQuantity(existing.quantity + guest.quantity)
      });
    }

    return this.api
      .add({
        productId: guest.productId,
        quantity: clampQuantity(guest.quantity)
      })
      .pipe(map(() => undefined));
  }

  private dropGuestProduct(productId: number): void {
    this.writeStorage(this.readStorage().filter((item) => item.productId !== productId));
  }

  private loadFromServer(showLoading = false): void {
    if (showLoading) {
      this._isLoading.set(true);
    }

    forkJoin({
      cart: this.api.list(),
      saved: this.api.listSaved()
    }).subscribe({
      next: ({ cart, saved }) => {
        this._items.set(cart.map(mapServerItem));
        this._savedItems.set(saved.map(mapServerItem));
        this._isLoading.set(false);
      },
      error: (err) => {
        this._isLoading.set(false);
        if (showLoading) {
          this._items.set([]);
          this._savedItems.set([]);
        }
        this.showError(err);
      }
    });
  }

  private updateLocal(items: CartItem[]): void {
    this._items.set(items);
    this.writeStorage(items);
  }

  private writeStorage(items: CartItem[]): void {
    try {
      localStorage.setItem(this.STORAGE_KEY, JSON.stringify(items));
    } catch {
      // localStorage is unavailable or full → the cart works until the page is refreshed
    }
  }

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

  private showError(error: unknown): void {
    const message =
      error instanceof HttpErrorResponse
        ? getErrorMessage(error)
        : this.translate.instant('CART.UPDATE_ERROR');
    this.toaster.error(message);
  }
}

function mapServerItem(row: ListCartItemsQueryDto): CartItem {
  return {
    id: row.id,
    productId: row.productId,
    name: row.name,
    price: row.price,
    quantity: row.quantity,
    imageUrl: row.imageUrl
  };
}

function clampQuantity(quantity: number): number {
  const whole = Math.trunc(Number(quantity));
  return Number.isFinite(whole) ? Math.min(Math.max(whole, 1), CART_MAX_QUANTITY) : 1;
}
