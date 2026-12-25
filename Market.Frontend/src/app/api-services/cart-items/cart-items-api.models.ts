export interface ListCartItemsQueryDto {
  id: number;
  productId: number;
  name: string;
  price: number;
  quantity: number;
  imageUrl: string | null;
  lineTotal: number;
  addedAtUtc: string;
}

export interface AddCartItemCommand {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemCommand {
  quantity: number;
}
