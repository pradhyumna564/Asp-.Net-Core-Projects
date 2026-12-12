import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ShopService } from '../../core/services/shop-service';
import { BasketService } from '../../core/services/basket-service';
import { Product, ProductType } from '../../shared/models/product';
import { Brand } from '../../shared/models/brand';
import { ShopParams, defaultShopParams } from '../../shared/models/shop-params';

@Component({
  selector: 'app-shop',
  imports: [CurrencyPipe, RouterLink],
  templateUrl: './shop.html',
  styleUrl: './shop.scss'
})
export class Shop implements OnInit {
  private shopService = inject(ShopService);
  private basketService = inject(BasketService);

  products = signal<Product[]>([]);
  brands = signal<Brand[]>([]);
  types = signal<ProductType[]>([]);
  totalCount = signal(0);
  params = this.shopService.shopParams;   // the SAME signal the service holds → filters are remembered
  loading = signal(false);
  error = signal<string | null>(null);

  sortOptions = [
    { value: 'name', label: 'Alphabetical' },
    { value: 'priceAsc', label: 'Price: low to high' },
    { value: 'priceDesc', label: 'Price: high to low' }
  ];

  totalPages = computed(() => Math.ceil(this.totalCount() / this.params().pageSize));
  pages = computed(() => Array.from({ length: this.totalPages() }, (_, i) => i + 1));
  showingFrom = computed(() =>
    this.totalCount() === 0 ? 0 : (this.params().pageIndex - 1) * this.params().pageSize + 1);
  showingTo = computed(() =>
    Math.min(this.params().pageIndex * this.params().pageSize, this.totalCount()));

  ngOnInit() {
    this.loadBrandsAndTypes();
    this.loadProducts();
  }

  loadBrandsAndTypes() {
    this.shopService.getBrands().subscribe({
      next: brands => this.brands.set(brands),
      error: err => console.error(err)
    });
    this.shopService.getTypes().subscribe({
      next: types => this.types.set(types),
      error: err => console.error(err)
    });
  }

  loadProducts() {
    this.loading.set(true);
    this.error.set(null);
    this.shopService.getProducts(this.params()).subscribe({
      next: response => {
        this.products.set(response.data);
        this.totalCount.set(response.count);
        this.loading.set(false);
      },
      error: err => {
        console.error(err);
        this.error.set('Could not load products. Is the API running?');
        this.loading.set(false);
      }
    });
  }

  addToBasket(product: Product) {
    this.basketService.addItem(product);
  }

  // One place to change params + reload. Copies the old object and overwrites only what changed.
  private updateParams(changes: Partial<ShopParams>) {
    this.params.update(current => ({ ...current, ...changes }));
    this.loadProducts();
  }

  onBrandSelected(brandId: number) {
    this.updateParams({ brandId, pageIndex: 1 });
  }

  onTypeSelected(typeId: number) {
    this.updateParams({ typeId, pageIndex: 1 });
  }

  onSortSelected(sort: string) {
    this.updateParams({ sort, pageIndex: 1 });
  }

  onSearch(search: string) {
    this.updateParams({ search: search.trim(), pageIndex: 1 });
  }

  onReset(searchInput: HTMLInputElement) {
    searchInput.value = '';
    this.params.set({ ...defaultShopParams });
    this.loadProducts();
  }

  goToPage(page: number) {
    if (page < 1 || page > this.totalPages() || page === this.params().pageIndex) return;
    this.updateParams({ pageIndex: page });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  nextPage() {
    this.goToPage(this.params().pageIndex + 1);
  }

  previousPage() {
    this.goToPage(this.params().pageIndex - 1);
  }
}
