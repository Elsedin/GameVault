/**
 * Cart item (stored in localStorage).
 *
 * name/price/imageUrl are a copy from the moment it was added – for display only. The order sends only
 * productId and quantity, and the server calculates the price (and discounts) from the product's current price.
 */
export interface CartItem {
  productId: number;
  name: string;
  /** price in KM at the time of adding */
  price: number;
  quantity: number;
  imageUrl: string | null;
}

/** What is needed to add a product to the cart (matches the product DTOs). */
export interface CartProduct {
  id: number;
  name: string;
  price: number;
  imageUrl?: string | null;
}

export const CART_MAX_QUANTITY = 999;
