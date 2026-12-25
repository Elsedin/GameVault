/**
 * Cart item shown in the UI.
 *
 * Guest items live in localStorage. Signed-in items come from GET /CartItems and include the cart row id.
 * name/price/imageUrl are for display. Checkout still sends productId and quantity until the next issue.
 */
export interface CartItem {
  /** Server cart row id. Missing for a guest cart. */
  id?: number;
  productId: number;
  name: string;
  /** price in KM */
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
