export interface ShopParams {
  brandId: number;   // 0 = all brands
  typeId: number;    // 0 = all types
  sort: string;      // 'name' | 'priceAsc' | 'priceDesc' (must match the API's switch)
  search: string;
  pageIndex: number;
  pageSize: number;
}

export const defaultShopParams: ShopParams = {
  brandId: 0,
  typeId: 0,
  sort: 'name',
  search: '',
  pageIndex: 1,
  pageSize: 6
};