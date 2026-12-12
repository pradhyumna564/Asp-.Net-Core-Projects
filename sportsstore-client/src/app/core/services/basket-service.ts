import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { BasketItem, CustomerBasket } from '../../shared/models/basket';
import { Product } from '../../shared/models/product';
import { ToastService } from './toast-service';

const MAX_QUANTITY = 10;

@Injectable({ providedIn: 'root' })
export class BasketService {
  private http = inject(HttpClient);
  private toast = inject(ToastService);
  private baseUrl = environment.apiUrl + 'basket';
  private readonly basketIdKey = 'sportsstore-basket-id';

  basket = signal<CustomerBasket | null>(null);

  // Derived values: update automatically whenever basket changes.
  itemCount = computed(() =>
    this.basket()?.items.reduce((sum, item) => sum + item.quantity, 0) ?? 0);
  subtotal = computed(() =>
    this.basket()?.items.reduce((sum, item) => sum + item.price * item.quantity, 0) ?? 0);

  // Called once when the app starts: reload the basket saved under this browser's basket id.
  loadBasket() {
    const basketId = localStorage.getItem(this.basketIdKey);
    if (!basketId) return;
    this.http.get<CustomerBasket>(`${this.baseUrl}/${basketId}`).subscribe({
      next: basket => this.basket.set(basket),
      error: err => console.error(err)
    });
  }

  addItem(product: Product, quantity = 1) {
    const basket = this.basket() ?? this.createBasket();
    const existing = basket.items.find(i => i.id === product.id);

    // Build a NEW items array (never edit the old one in place) so signals see the change.
    const items: BasketItem[] = existing
      ? basket.items.map(i => i.id === product.id
          ? { ...i, quantity: Math.min(i.quantity + quantity, MAX_QUANTITY) }
          : i)
      : [...basket.items, this.toBasketItem(product, quantity)];

    this.save({ ...basket, items }, `Added ${product.name} to your basket`);
  }

  setQuantity(productId: number, quantity: number) {
    const basket = this.basket();
    if (!basket) return;
    if (quantity < 1) {
      this.removeItem(productId);
      return;
    }
    const items = basket.items.map(i =>
      i.id === productId ? { ...i, quantity: Math.min(quantity, MAX_QUANTITY) } : i);
    this.save({ ...basket, items });
  }

  removeItem(productId: number) {
    const basket = this.basket();
    if (!basket) return;
    const items = basket.items.filter(i => i.id !== productId);
    this.save({ ...basket, items }, 'Item removed from your basket', 'info');
  }

  // The API stores the WHOLE basket each time (POST api/basket), and returns what it saved.
  private save(basket: CustomerBasket, successMessage?: string, type: 'success' | 'info' = 'success') {
    this.http.post<CustomerBasket>(this.baseUrl, basket).subscribe({
      next: saved => {
        this.basket.set(saved);
        if (successMessage) this.toast.show(successMessage, type);
      },
      error: () => this.toast.show('Could not update your basket. Please try again.', 'danger')
    });
  }

  // First item ever: invent a random id and remember it in this browser.
  private createBasket(): CustomerBasket {
    const basket: CustomerBasket = { id: crypto.randomUUID(), items: [] };
    localStorage.setItem(this.basketIdKey, basket.id);
    return basket;
  }

  // Product (what the shop shows) → BasketItem (what the basket stores).
  private toBasketItem(product: Product, quantity: number): BasketItem {
    return {
      id: product.id,
      productName: product.name,
      price: product.price,
      quantity: Math.min(quantity, MAX_QUANTITY),
      pictureUrl: product.pictureUrl,
      brand: product.productBrand,
      type: product.productType
    };
  }
}
