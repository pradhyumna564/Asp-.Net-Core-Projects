import { Service } from '@angular/core';
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import {Product} from '../../shared/models/product';;
import { Pagination } from '../../shared/models/pagination';

@Injectable({ providedIn: 'root' })
export class ShopService {
  private http = inject(HttpClient);
   private baseUrl = 'https://localhost:7036/api/';

   getProducts(pageIndex: number, pageSize: number, brandId?: number, typeId?: number) {
    const params = new HttpParams().set('pageIndex', pageIndex).set('pageSize', pageSize);
    
      return this.http.get<Pagination<Product>>(this.baseUrl + 'products', { params });
    }
}
