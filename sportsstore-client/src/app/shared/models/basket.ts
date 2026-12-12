// Mirrors the API's BasketItem / CustomerBasket entities (JSON is camelCase).
export interface BasketItem {
  id: number;            // the product id
  productName: string;
  price: number;
  quantity: number;
  pictureUrl: string;
  brand: string;
  type: string;
}

export interface CustomerBasket {
  id: string;            // a random id generated in the browser
  items: BasketItem[];
}
