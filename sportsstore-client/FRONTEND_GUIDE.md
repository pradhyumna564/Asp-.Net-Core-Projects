# SportsStore frontend: how it works, file by file

This guide covers the Angular client (`sportsstore-client`). Read it top to bottom once. After that, use it as a reference.

---

## 0. The big picture in 60 seconds

```
Browser (localhost:4200)                                API (localhost:7036)
─────────────────────────                               ─────────────────────
Template (.html)  ── click ──▶ Component (.ts)
                                   │ calls
                                   ▼
                               Service (.ts)  ── HttpClient.get/post ──▶ authInterceptor
                                                                         (adds "Authorization: Bearer <jwt>")
                                                                              │ HTTPS
                                                                              ▼
                                                                    ProductsController / BasketController / AccountController
                                                                              │ JSON
                               Service ◀──────────── Observable emits ────────┘
                                   │ .set() on a signal
                                   ▼
Template re-renders automatically (it reads the signal)
```

There are 4 kinds of file:

| Kind | Folder | Job | .NET equivalent |
|---|---|---|---|
| **Component** | `features/...` | One screen or part of a screen: a `.ts` class plus a `.html` template plus `.scss` styles | A Razor page or view plus its code-behind |
| **Service** | `core/services` | Talks to the API and holds shared state. One instance for the whole app. | A singleton service registered in DI |
| **Interceptor** | `core/interceptors` | Runs on every HTTP request | Middleware, but on the client side |
| **Model** | `shared/models` | TypeScript interfaces that describe JSON shapes | DTO classes |

---

## 1. Startup: what happens when you open http://localhost:4200

### `src/index.html`
```html
<base href="/">          <!-- all relative URLs (routes, assets) start from the site root -->
<app-root></app-root>    <!-- an empty tag; Angular fills it with the App component -->
```
The browser downloads `index.html`, plus `main.js` and `styles.css`, which `ng serve` builds.

### `src/main.ts`
```ts
bootstrapApplication(App, appConfig)
```
This is the equivalent of `Program.cs`. It says: "start Angular, use `App` as the root component, and use the providers in `appConfig`." Angular finds `<app-root>` (App's `selector`) in index.html and draws App's template there.

### `src/app/app.config.ts`: the DI registrations (like `builder.Services.Add...`)
```ts
provideBrowserGlobalErrorListeners(),                 // send uncaught errors to the console
provideHttpClient(withInterceptors([authInterceptor])), // register HttpClient; every request goes through authInterceptor
provideRouter(routes,
  withComponentInputBinding(),                        // URL pieces (:id, ?returnUrl) become component inputs
  withInMemoryScrolling({ scrollPositionRestoration: 'top' }))  // each navigation scrolls to the top
```

### `src/environments/environment.ts`
```ts
export const environment = { apiUrl: 'https://localhost:7036/api/' };
```
This is the only place the API address is written. Every service builds its URLs from it. When we deploy, a production copy will point at Azure.

### `src/app/app.routes.ts`: URL → component table
```ts
{ path: '', component: Shop },                    // http://localhost:4200/
{ path: 'shop/:id', component: ProductDetails },  // /shop/4  (:id is a placeholder)
{ path: 'basket', component: Basket },
{ path: 'account/login', component: Login },
{ path: 'account/register', component: Register },
{ path: '**', redirectTo: '' }                    // anything else → shop. Must be LAST (checked top-down)
```
The router reads the address bar, finds the first matching path, and draws that component inside `<router-outlet />`. **No page reload happens.** Angular swaps the component in place. That's why it's called a Single Page Application (SPA).

---

## 2. The shell: `app.ts` + `app.html` (on every page)

### `app.ts`
```ts
imports: [RouterOutlet, RouterLink],   // standalone component: list what the TEMPLATE uses
protected accountService = inject(AccountService);  // inject() = constructor injection in C#
protected basketService  = inject(BasketService);   // protected → the template can use it, outside code can't
protected toastService   = inject(ToastService);
protected readonly year = new Date().getFullYear(); // for the footer ©

ngOnInit() {                          // runs once when App is created (= app start)
  this.accountService.loadCurrentUser();   // token saved? → GET api/account → fill currentUser
  this.basketService.loadBasket();         // basket id saved? → GET api/basket/{id} → fill basket
}

logout() { accountService.logout(); toast "logged out"; router.navigateByUrl('/'); }
```

### `app.html`
```html
<a routerLink="/basket">                        <!-- routerLink = in-app navigation (no reload), unlike href -->
  @if (basketService.itemCount() > 0) {          <!-- @if = show this block only when true -->
    <span class="badge">{{ basketService.itemCount() }}</span>   <!-- {{ }} = print a value -->
  }
</a>

@if (accountService.currentUser(); as user) {   <!-- logged in: keep the value as "user" -->
  Hi, {{ user.displayName }}  <button (click)="logout()">Logout</button>   <!-- (click) = event binding -->
} @else {
  <a routerLink="/account/login">Login</a> ...
}

<main><router-outlet /></main>                  <!-- THE CURRENT PAGE APPEARS HERE -->

@for (toast of toastService.toasts(); track toast.id) {   <!-- @for = loop; track = unique key, like React's key -->
  <div [class]="'toast show text-bg-' + toast.type">...</div>  <!-- [prop]="expr" = property binding -->
}
```
**Why the badge updates by itself:** `itemCount` is a `computed` signal. When `basket` changes, Angular knows that this template read `itemCount()`, so it re-renders that bit. No manual refresh is needed.

---

## 3. Signals: the one concept that drives everything

```ts
count = signal(0);              // a box that holds a value
count();                        // READ  → 0   (call it like a function)
count.set(5);                   // WRITE → replace the value
count.update(c => c + 1);       // WRITE → based on the old value
double = computed(() => count() * 2);   // DERIVED: recalculates when count changes
```
When a template reads a signal and you later `.set()` it, Angular redraws only the places that read it.

**Rule:** never change an object or array inside a signal in place. Always create a new one: `{ ...old, x: 1 }` or `[...old, item]`. That's why the basket code uses `map`, `filter` and spread.

---

## 4. Shop page: `features/shop/shop.ts` + `shop.html`

### The request flow for "show products"
1. The URL is `/`, so the router creates `Shop`, and `ngOnInit()` runs.
2. `loadBrandsAndTypes()` → `shopService.getBrands()` → **GET https://localhost:7036/api/products/brands** → `ProductsController.GetBrands()`.
   The same happens for **GET api/products/types**.
3. `loadProducts()` → `shopService.getProducts(this.params())` →
   **GET https://localhost:7036/api/products?pageIndex=1&pageSize=6&sort=name** (+ `&brandId=2&typeId=1&search=bat` if set) → `ProductsController.GetProducts([FromQuery] ProductSpecParams)`.
4. The API returns `{ pageIndex, pageSize, count, data: [...] }`, so `next:` runs: `products.set(response.data)` and `totalCount.set(response.count)`.
5. The template's `@for (product of products())` redraws the cards.

### `shop.ts` line by line
```ts
@Component({
  selector: 'app-shop',                 // tag name (not used here; the router places it)
  imports: [CurrencyPipe, RouterLink],  // the template uses | currency and [routerLink]
  templateUrl: './shop.html', styleUrl: './shop.scss'
})
export class Shop implements OnInit {
  private shopService = inject(ShopService);
  private basketService = inject(BasketService);

  products   = signal<Product[]>([]);   // the cards on screen
  brands     = signal<Brand[]>([]);     // sidebar list
  types      = signal<ProductType[]>([]);
  totalCount = signal(0);               // the total across ALL pages (from the API's "count")
  params     = this.shopService.shopParams;  // NOT a new signal: the service's signal.
                                             // The service lives as long as the app, so the filters
                                             // are still there when you come back from a product page.
  loading = signal(false);
  error   = signal<string | null>(null);

  sortOptions = [...]                   // value must match the API's switch: name | priceAsc | priceDesc

  totalPages  = computed(() => Math.ceil(totalCount / pageSize));    // 30 / 6 = 5
  pages       = computed(() => [1..totalPages]);                       // for the pagination buttons
  showingFrom = computed(() => (pageIndex-1)*pageSize + 1);            // "Showing 7–12 of 30"
  showingTo   = computed(() => Math.min(pageIndex*pageSize, totalCount));
```
```ts
  loadProducts() {
    this.loading.set(true); this.error.set(null);
    this.shopService.getProducts(this.params()).subscribe({   // .subscribe() actually SENDS the request
      next:  response => { products.set(...); totalCount.set(...); loading.set(false); },
      error: err      => { error.set('Could not load products...'); loading.set(false); }
    });
  }
```
> **Important:** `http.get()` returns an *Observable*, which is a plan for a request. Nothing goes over the network until something calls `.subscribe()`. It's similar to a C# `Task` that hasn't been awaited, except an Observable doesn't start at all until it's subscribed.

```ts
  private updateParams(changes: Partial<ShopParams>) {     // Partial = "some of the fields"
    this.params.update(current => ({ ...current, ...changes }));  // copy the old one, overwrite what changed
    this.loadProducts();
  }
  onBrandSelected(brandId) { updateParams({ brandId, pageIndex: 1 }) }  // a new filter → back to page 1
  onSearch(search)         { updateParams({ search: search.trim(), pageIndex: 1 }) }
  onReset(searchInput)     { searchInput.value=''; params.set({...defaultShopParams}); loadProducts(); }
  goToPage(page)           { guard; updateParams({ pageIndex: page }); window.scrollTo(top) }
  addToBasket(product)     { basketService.addItem(product) }   // → POST api/basket (see §7)
```

### `shop.html`: the important bindings
```html
<select #sortSelect (change)="onSortSelected(sortSelect.value)">
<!-- #sortSelect = a template reference variable: a name for this <select> element -->

<button [class.active]="params().brandId === brand.id" (click)="onBrandSelected(brand.id)">
<!-- [class.active]="bool" adds or removes the CSS class "active" -->

<input #searchInput [value]="params().search" (keyup.enter)="onSearch(searchInput.value)">
<!-- [value] puts the remembered search back in the box; (keyup.enter) fires only on Enter -->

<a [routerLink]="['/shop', product.id]" class="stretched-link">{{ product.name }}</a>
<!-- builds /shop/4. Bootstrap's stretched-link makes the WHOLE card clickable -->

<button class="position-relative z-2" (click)="addToBasket(product)">
<!-- z-2 lifts the cart button above the stretched link, so clicking it adds to the basket
     instead of opening the product -->

{{ product.price | currency: 'INR' }}       <!-- pipe: 4599 → ₹4,599.00 -->
<div [class.opacity-50]="loading()">        <!-- fade the old cards while new ones load -->
```

### `shop.service.ts` (the HTTP part)
```ts
let httpParams = new HttpParams().set('pageIndex', ...).set('pageSize', ...).set('sort', ...);
if (params.brandId > 0) httpParams = httpParams.set('brandId', params.brandId);
// HttpParams is IMMUTABLE: .set() returns a new object, so you MUST reassign. Forgetting this is a classic bug.
return this.http.get<Pagination<Product>>(this.baseUrl + 'products', { params: httpParams });
// <Pagination<Product>> tells TypeScript the JSON shape. It's not checked at runtime; it's a promise you make.
```

---

## 5. Product details: `features/product-details/*`

URL `/shop/4` → the router matches `shop/:id` → creates `ProductDetails`.

```ts
id = input.required<string>();
// withComponentInputBinding() copies the :id from the URL into this input. It's ALWAYS a string ("4").

ngOnInit() {
  const productId = Number(this.id());               // "4" → 4
  shopService.getProduct(productId).subscribe(...)   // GET https://localhost:7036/api/products/4
  // error.status === 404 → "Product not found." (the API's ApiResponse(404))
}
increment() { quantity.update(q => Math.min(q + 1, 10)) }   // clamp to 1..10
addToBasket() { basketService.addItem(product, quantity()); quantity.set(1); }
```
```html
@if (product(); as p) { ... }   <!-- render only once the product has arrived; "p" is the non-null value -->
[disabled]="quantity() === 1"   <!-- can't go below 1 -->
```

---

## 6. Login / Register: `features/account/*` + `account-service.ts` + `auth-interceptor.ts`

### Reactive forms (`login.ts`)
```ts
imports: [ReactiveFormsModule, RouterLink]
form = inject(FormBuilder).nonNullable.group({
  email:    ['', [Validators.required, Validators.email]],   // [startValue, rules]
  password: ['', Validators.required]
});
showError(field) { return control.invalid && control.touched; }  // don't shout before the user has typed
onSubmit() {
  if (form.invalid) { form.markAllAsTouched(); return; }   // reveal every error, send nothing
  accountService.login(form.getRawValue()).subscribe({
    next:  user => { toast "Welcome back"; router.navigateByUrl(returnUrl() || '/'); },
    error: err  => error.set(err.status === 401 ? 'Invalid email or password.' : '...')
  });
}
```
```html
<form [formGroup]="form" (ngSubmit)="onSubmit()" novalidate>   <!-- novalidate: Angular validates, not the browser -->
  <input formControlName="email" [class.is-invalid]="showError('email')">   <!-- binds to form.controls.email -->
  <div class="invalid-feedback">...</div>    <!-- Bootstrap shows this only when the input has .is-invalid -->
```
`register.ts` is the same, with a `displayName` field and a password pattern that copies ASP.NET Identity's default rules (6+ characters, upper, lower, digit), so most errors are caught before the request is sent. If the API still rejects it, the code shows `err.error?.message` from your `ApiResponse`.

### The full login flow
```
1. User submits the form
2. Login.onSubmit → AccountService.login({email,password})
3. POST https://localhost:7036/api/account/login   body: {"email":"...","password":"..."}
4. AccountController.Login → SignInManager.CheckPasswordSignInAsync → TokenService.CreateToken
5. Response 200: {"displayName":"...","email":"...","token":"eyJhbGciOi..."}
6. tap(user => setUser(user)):
     localStorage.setItem('sportsstore-token', token)   ← survives refresh
     currentUser.set(user)                              ← navbar switches to "Hi, name"
7. Login component: toast + navigate to '/'
```
`tap()` is an RxJS operator: "when a value passes through, also do this, and pass the value on unchanged." The service saves the token, and the component still receives the user.

### After a page refresh (`loadCurrentUser`, called from App.ngOnInit)
```
token in localStorage? no → do nothing (logged out)
                       yes → GET api/account  (the interceptor adds the Bearer header)
                             200 → currentUser.set(user)
                             401 (expired/tampered) → logout() clears the token
```
Signals live in memory and are wiped on refresh. localStorage stays on disk. That's why we keep the token there and rebuild the user from it.

### `auth-interceptor.ts`, the client-side "middleware"
```ts
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = inject(AccountService).getToken();
  if (token && req.url.startsWith(environment.apiUrl)) {       // only OUR API, never leak the token to other sites
    req = req.clone({ setHeaders: { Authorization: `Bearer ${token}` } });  // requests are immutable → clone
  }
  return next(req);                                            // like `await next(context)` in middleware
};
```
On the server, `UseAuthentication()` + JwtBearer reads that header, validates the signature, issuer and expiry, and fills `User.Claims`. That's how `[Authorize]` on `GET api/account` knows who you are.

### Logout
`localStorage.removeItem(token)` + `currentUser.set(null)`. That's all: JWTs are stateless, so the server has nothing to "log out". The token is simply no longer sent.

---

## 7. Basket: `basket-service.ts` + `features/basket/*`

### Your API's contract
| Call | What it does |
|---|---|
| `GET api/basket/{id}` | Returns the saved basket, or an empty one with that id |
| `POST api/basket` body = the WHOLE basket | Overwrites it in the distributed cache (30-day sliding expiry) and returns it |
| `DELETE api/basket/{id}` | Removes it (not used yet; the checkout will use it) |

The basket is **anonymous**. It's keyed by a random id that the browser invents, so you don't need to log in to shop (like Amazon or Flipkart).

### `basket-service.ts` line by line
```ts
basket = signal<CustomerBasket | null>(null);
itemCount = computed(() => basket()?.items.reduce((sum, i) => sum + i.quantity, 0) ?? 0);
// ?. → if basket is null, stop and give undefined; ?? 0 → then use 0
subtotal  = computed(() => ... sum + i.price * i.quantity ...);

loadBasket() {                                       // at app start
  const id = localStorage.getItem('sportsstore-basket-id');
  if (!id) return;                                   // never shopped → nothing to load
  http.get(`${baseUrl}/${id}`) → basket.set(...)    // GET https://localhost:7036/api/basket/3005efb6-...
}

addItem(product, quantity = 1) {
  const basket = this.basket() ?? this.createBasket();      // first item ever → new id → saved in localStorage
  const existing = basket.items.find(i => i.id === product.id);
  const items = existing
    ? basket.items.map(i => i.id === product.id ? { ...i, quantity: min(i.quantity + quantity, 10) } : i)
    : [...basket.items, this.toBasketItem(product, quantity)];   // NEW array → the signal sees the change
  this.save({ ...basket, items }, `Added ${product.name} to your basket`);
}

setQuantity(id, q) { q < 1 ? removeItem(id) : save(basket with that item's quantity = q) }
removeItem(id)     { save(basket with items.filter(i => i.id !== id)) }

private save(basket, msg?) {
  http.post(baseUrl, basket)           // POST https://localhost:7036/api/basket   body: {"id":"...","items":[...]}
    .subscribe({ next: saved => { this.basket.set(saved); toast(msg) },
                 error: () => toast('Could not update your basket', 'danger') });
}

createBasket()  { id: crypto.randomUUID() (a built-in browser function) → localStorage.setItem(...) }
toBasketItem(p) { Product (productBrand/productType) → BasketItem (brand/type) }  // map between two shapes, like your ToDto()
```
**Design note (good for interviews):** the UI updates only *after* the server confirms (`basket.set(saved)`). This is a *pessimistic* update. It's simpler and never shows wrong data. An *optimistic* update would change the UI first and roll back on error. That feels faster but takes more code.

### `basket.ts` / `basket.html`
```ts
protected basketService = inject(BasketService);   // the component holds no state of its own: it just shows the service's signals
```
```html
@if (basketService.itemCount() === 0) { empty state } @else {
  @for (item of basketService.basket()!.items; track item.id) {   <!-- ! = "I know it's not null here" -->
    (click)="basketService.setQuantity(item.id, item.quantity - 1)"   <!-- going to 0 removes the item -->
    {{ item.price * item.quantity | currency: 'INR' }}                <!-- line total -->
    (click)="basketService.removeItem(item.id)"
  }
  Total: {{ basketService.subtotal() | currency: 'INR' }}
}
```

---

## 8. Toasts: `toast-service.ts`
```ts
toasts = signal<Toast[]>([]);
show(message, type = 'success') {
  const id = ++this.nextId;
  this.toasts.update(list => [...list, { id, message, type }]);   // add one → app.html's @for draws it
  setTimeout(() => this.dismiss(id), 3000);                       // remove after 3 seconds
}
dismiss(id) { toasts.update(list => list.filter(t => t.id !== id)); }
```
Any service or component can call `toast.show(...)`. App draws them, because App is always on screen.

---

## 9. Models (`shared/models`): JSON shapes
ASP.NET serializes C# `PascalCase` to JSON `camelCase` by default, so `ProductName` → `productName` and `PictureUrl` → `pictureUrl`.
| File | Matches API type |
|---|---|
| `product.ts` → `Product`, `ProductType` | `ProductToReturnDto`, `ProductType` |
| `brand.ts` | `ProductBrand` |
| `pagination.ts` → `Pagination<T>` | `Pagination<T>` DTO |
| `shop-params.ts` → `ShopParams` + `defaultShopParams` | `ProductSpecParams` (query string) |
| `user.ts` → `User`, `LoginValues`, `RegisterValues` | `UserDTO`, `LoginDTO`, `RegisterDTO` |
| `basket.ts` → `BasketItem`, `CustomerBasket` | Core entities `BasketItem`, `CustomerBasket` |

Interfaces exist only while compiling. They give you autocomplete and compile errors, and then disappear from the JavaScript.

---

## 10. Every HTTP call the app makes

| When | Method + URL | Server side | Auth header? |
|---|---|---|---|
| Shop opens / filter / page | `GET /api/products?pageIndex&pageSize&sort[&brandId&typeId&search]` | ProductsController.GetProducts | if logged in (ignored) |
| Shop opens | `GET /api/products/brands`, `GET /api/products/types` | GetBrands / GetTypes | " |
| Product page | `GET /api/products/{id}` | GetProduct | " |
| Image on any card | `GET /images/products/x.png` (an `<img>`, not HttpClient) | `UseStaticFiles` → wwwroot | no |
| App start (basket id saved) | `GET /api/basket/{id}` | BasketController.GetBasket | " |
| Add / change / remove item | `POST /api/basket` | UpdateBasket | " |
| Login | `POST /api/account/login` | AccountController.Login | no token yet |
| Register | `POST /api/account/register` | Register | no token yet |
| App start (token saved) | `GET /api/account` | GetCurrentUser **[Authorize]** | **yes, required** |

**CORS:** the page is on `localhost:4200` and the API is on `localhost:7036`. Those are different origins, so the browser first asks the API whether 4200 is allowed. `UseCors(... WithOrigins("http://localhost:4200"))` in Program.cs says yes. Without it, every call above would fail with a CORS error in the console.

**See it yourself:** press F12 → **Network** tab → filter **Fetch/XHR** → click around. Each row is one line of the table above. Click a row → *Headers* (URL, `Authorization`) and *Response* (the JSON).

---

## 11. Interview one-liners
- **Signal vs Observable:** a signal holds a *current value* (state). An Observable is a *stream of values over time* (HTTP responses, events). HttpClient returns Observables, and we store their results in signals.
- **Why services?** Components are created and destroyed on every navigation. Services (`providedIn: 'root'`) are singletons, so shared state (user, basket, filters) and API calls live there.
- **Interceptor:** a function in the HttpClient pipeline that can change every request or response. We use it to attach the JWT. You could also use one for global error handling or a loading spinner.
- **Where is the JWT stored, and is that safe?** In localStorage: simple, and it survives a refresh, but JavaScript on the page can read it, so it's exposed to XSS. The safer alternative is an httpOnly cookie, which needs server changes and CSRF protection.
- **Route guard:** decides whether a route may be opened (for example, checkout only when logged in). We'll add one with the checkout.
