import { Component, OnInit, inject, input, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { ShopService } from '../../core/services/shop-service';
import { BasketService } from '../../core/services/basket-service';
import { Product } from '../../shared/models/product';

@Component({
  selector: 'app-product-details',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './product-details.html',
  styleUrl: './product-details.scss'
})
export class ProductDetails implements OnInit {
  private shopService = inject(ShopService);
  private basketService = inject(BasketService);

  id = input.required<string>();        // filled automatically from the :id in the URL

  product = signal<Product | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);
  quantity = signal(1);

  ngOnInit() {
    const productId = Number(this.id());   // route params are always strings
    this.shopService.getProduct(productId).subscribe({
      next: product => {
        this.product.set(product);
        this.loading.set(false);
      },
      error: (err: HttpErrorResponse) => {
        this.error.set(err.status === 404
          ? 'Product not found.'
          : 'Could not load this product. Is the API running?');
        this.loading.set(false);
      }
    });
  }

  increment() {
    this.quantity.update(q => Math.min(q + 1, 10));
  }

  decrement() {
    this.quantity.update(q => Math.max(q - 1, 1));
  }

  addToBasket() {
    const product = this.product();
    if (!product) return;
    this.basketService.addItem(product, this.quantity());
    this.quantity.set(1);
  }
}
