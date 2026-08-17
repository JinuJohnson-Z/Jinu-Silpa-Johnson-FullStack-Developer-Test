export interface Product {
  id: number;
  name: string;
  price: number;
  quantity: number;
}

export interface ProductRequest {
  name: string;
  price: number;
  quantity: number;
}