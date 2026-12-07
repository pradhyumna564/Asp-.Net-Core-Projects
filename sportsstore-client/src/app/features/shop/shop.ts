import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ShopService } from '../../core/services/shop-service';
import { Product } from '../../shared/models/product';

@Component({
  selector: 'app-shop',
  imports: [CurrencyPipe],
  templateUrl: './shop.html',
  styleUrl: './shop.scss'
})
export class Shop implements OnInit {
  private shopService = inject(ShopService);

  products = signal<Product[]>([]);
  totalCount = signal(0);
  pageIndex = signal(1);
  pageSize = 6;

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.shopService.getProducts(this.pageIndex(), this.pageSize).subscribe({
      next: response => {
        this.products.set(response.data);
        this.totalCount.set(response.count);
      },
      error: err => console.error(err)
    });
  }

  nextPage() {
    if (this.pageIndex() * this.pageSize < this.totalCount()) {
      this.pageIndex.update(p => p + 1);
      this.loadProducts();
    }
  }

  previousPage() {
    if (this.pageIndex() > 1) {
      this.pageIndex.update(p => p - 1);
      this.loadProducts();
    }
  }
}