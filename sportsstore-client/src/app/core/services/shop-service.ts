import { Injectable, inject, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Product, ProductType } from '../../shared/models/product';
import { Pagination } from '../../shared/models/pagination';
import { Brand } from '../../shared/models/brand';
import { ShopParams, defaultShopParams } from '../../shared/models/shop-params';

@Injectable({ providedIn: 'root' })
export class ShopService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl;

  // Lives in the service (one instance for the whole app), not in the Shop component,
  // so the chosen filters/page survive when you open a product and come back.
  shopParams = signal<ShopParams>({ ...defaultShopParams });

  getProducts(params: ShopParams) {
    // HttpParams is immutable: .set() returns a NEW object, so we must reassign.
    let httpParams = new HttpParams()
      .set('pageIndex', params.pageIndex)
      .set('pageSize', params.pageSize)
      .set('sort', params.sort);

    if (params.brandId > 0) httpParams = httpParams.set('brandId', params.brandId);
    if (params.typeId > 0) httpParams = httpParams.set('typeId', params.typeId);
    if (params.search) httpParams = httpParams.set('search', params.search);

    return this.http.get<Pagination<Product>>(this.baseUrl + 'products', { params: httpParams });
  }

  getProduct(id: number) {
    return this.http.get<Product>(this.baseUrl + 'products/' + id);
  }

  getBrands() {
    return this.http.get<Brand[]>(this.baseUrl + 'products/brands');
  }

  getTypes() {
    return this.http.get<ProductType[]>(this.baseUrl + 'products/types');
  }
}
