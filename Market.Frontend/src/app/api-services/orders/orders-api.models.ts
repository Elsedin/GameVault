import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

// === ENUMS ===

/**
 * Order status enum
 * Corresponds to: OrderStatusType.cs
 */
export enum OrderStatusType {
  /** Order is created but not yet confirmed */
  Draft = 1,
  /** Order is confirmed and awaiting payment */
  Confirmed = 2,
  /** Payment received and order is being processed */
  Paid = 3,
  /** Order has been shipped or delivered */
  Completed = 4,
  /** Order has been cancelled */
  Cancelled = 5
}

// === QUERIES (READ) ===

/**
 * Query parameters for GET /Orders
 * Corresponds to: ListOrdersQuery.cs
 */
export class ListOrdersRequest extends BasePagedQuery {
  search?: string | null;
  /**
   * Filter by status. Sent as a number (?status=3) – the API serializes enums as numbers.
   * null/undefined → the parameter is not sent (all orders).
   */
  status?: OrderStatusType | null;
  sortBy?: string | null;
  sortDesc?: boolean | null;
  // Future filters: dateFrom?, dateTo?, userId?
  constructor() {
    super();
  }
}

/**
 * Query parameters for GET /Orders/with-items
 * Corresponds to: ListOrdersWithItemsQuery.cs
 */
export class ListOrdersWithItemsRequest extends BasePagedQuery {
  search?: string | null;
}

/**
 * User info in list response
 */
export interface ListOrdersQueryDtoUser {
  userFirstname: string | null;
  userLastname: string | null;
  /** address from the customer profile (registration / "Moj profil"); null = the customer has not entered it */
  userAddress: string | null;
  /** city from the customer profile; null = the customer has not entered it */
  userCity: string | null;
}

/**
 * Response item for GET /Orders
 * Corresponds to: ListOrdersQueryDto.cs
 */
export interface ListOrdersQueryDto {
  id: number;
  referenceNumber: string | null;
  user: ListOrdersQueryDtoUser;
  orderedAtUtc: string; // ISO date string
  paidAtUtc: string | null; // ISO date string
  status: OrderStatusType;
  /** in the order's payment currency (currencyCode) */
  totalAmount: number;
  currencyCode: string;
  totalAmountBam: number;
  note: string | null;
}

/**
 * Product info in order items
 */
export interface ListOrdersWithItemsQueryDtoItemProduct {
  id: number;
  name: string | null;
  price: number;
}

/**
 * Order item in list with items
 */
export interface ListOrdersWithItemsQueryDtoItem {
  id: number;
  product: ListOrdersWithItemsQueryDtoItemProduct;
  quantity: number;
  unitPrice: number;
  discountPercent: number;
  discountAmount: number;
  subtotal: number;
  total: number;
}

/**
 * User info in list with items response
 */
export interface ListOrdersWithItemsQueryDtoUser {
  userFirstname: string | null;
  userLastname: string | null;
  /** address from the customer profile (registration / "Moj profil"); null = the customer has not entered it */
  userAddress: string | null;
  /** city from the customer profile; null = the customer has not entered it */
  userCity: string | null;
}

/**
 * Response item for GET /Orders/with-items
 * Corresponds to: ListOrdersWithItemsQueryDto.cs
 */
export interface ListOrdersWithItemsQueryDto {
  id: number;
  referenceNumber: string | null;
  user: ListOrdersWithItemsQueryDtoUser;
  orderedAtUtc: string; // ISO date string
  paidAtUtc: string | null; // ISO date string
  status: OrderStatusType;
  /** in the order's payment currency (currencyCode) */
  totalAmount: number;
  currencyCode: string;
  totalAmountBam: number;
  note: string | null;
  items: ListOrdersWithItemsQueryDtoItem[];
}

/**
 * User info in GetById response
 */
export interface GetByIdOrderQueryDtoUser {
  userFirstname: string | null;
  userLastname: string | null;
  /** address from the customer profile (registration / "Moj profil"); null = the customer has not entered it */
  userAddress: string | null;
  /** city from the customer profile; null = the customer has not entered it */
  userCity: string | null;
}

/**
 * Product info in GetById order item
 */
export interface GetByIdOrderQueryDtoItemProduct {
  productId: number;
  productName: string | null;
}

/**
 * Order item in GetById response
 */
export interface GetByIdOrderQueryDtoItem {
  id: number;
  product: GetByIdOrderQueryDtoItemProduct;
  quantity: number;
  /** in KM */
  unitPrice: number;
  /** in KM */
  lineTotal: number;
  /** a fraction, not a percent: 0.05 = 5% (display: {{ x | percent }}); null = no discount */
  discountPercent: number | null;
  discountAmount: number | null;
  subtotal: number;
  total: number;
}

/**
 * Response for GET /Orders/{id}
 * Corresponds to: GetOrderByIdQueryDto.cs
 */
export interface GetOrderByIdQueryDto {
  id: number;
  referenceNumber: string | null;
  user: GetByIdOrderQueryDtoUser;
  orderedAtUtc: string; // ISO date string
  paidAtUtc: string | null; // ISO date string
  status: OrderStatusType;
  /** in the order's payment currency (currencyCode) */
  totalAmount: number;
  currencyCode: string;
  /** KM → payment currency rate applied to the total (1 for BAM) */
  exchangeRateUsed: number;
  totalAmountBam: number;
  note: string | null;
  items: GetByIdOrderQueryDtoItem[];
}

/**
 * Paged response for GET /Orders
 */
export type ListOrdersResponse = PageResult<ListOrdersQueryDto>;

/**
 * Paged response for GET /Orders/with-items
 */
export type ListOrdersWithItemsResponse = PageResult<ListOrdersWithItemsQueryDto>;

// === COMMANDS (WRITE) ===

/** Currencies a customer can pay in. */
export const PAYMENT_CURRENCY_CODES = ['BAM', 'EUR'] as const;

/**
 * Command for POST /Orders — the order is made from the signed-in user's server cart
 * Corresponds to: CreateOrderCommand.cs
 */
export interface CreateOrderCommand {
  note?: string | null;
  /** BAM or EUR; the server converts the total with the current rate */
  currencyCode: string;
}

/**
 * Command for PUT /Orders/{id}/currency — only before payment
 * Corresponds to: ChangeOrderCurrencyCommand.cs
 */
export interface ChangeOrderCurrencyCommand {
  currencyCode: string;
}

/**
 * Order item for update command
 */
export interface UpdateOrderCommandItem {
  /** 0 = new item; > 0 = existing item of this order. Items that are not sent are deleted. */
  id: number;
  productId: number;
  /** integer > 0 */
  quantity: number;
}

/**
 * Command for PUT /Orders/{id}
 * Corresponds to: UpdateOrderCommand.cs
 */
export interface UpdateOrderCommand {
  note?: string | null;
  /** at least one item, without repeating the same product; only an order in Draft status */
  items: UpdateOrderCommandItem[];
}
