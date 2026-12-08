# SportsStore — E-commerce API (ASP.NET Core 8) + Angular client

A full-stack e-commerce app: a **REST API in ASP.NET Core 8** with a clean three-layer architecture, **EF Core + SQL Server**, **ASP.NET Core Identity with JWT authentication**, and an **Angular** storefront.

> Status: in active development. See the [roadmap](#roadmap) for what's done and what's next.

---

## Tech stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core 8 Web API, Swagger / OpenAPI |
| Data | Entity Framework Core 8, SQL Server (LocalDB in development), code-first migrations |
| Auth | ASP.NET Core Identity, JWT bearer tokens (HMAC-SHA512), role-based access (Admin / Customer) |
| Client | Angular 22 (standalone components, signals, HttpClient) — in [`../sportsstore-client`](../sportsstore-client) |
| Planned | Stripe payments, GitHub Actions CI/CD, Azure App Service + Azure SQL + Key Vault |

## Architecture

```
ECommerce/
├── SportsStore.API              → Controllers, DTOs, middleware, DI setup (Program.cs)
├── SportsStore.Core             → Entities, interfaces (no dependencies on EF or ASP.NET)
└── SportsStore.Infrastructure   → EF Core DbContext, migrations, repositories, seeding, token service
```

- **Core** holds the domain model and contracts (`IProductRepository`, `IBasketRepository`, `ITokenServices`).
- **Infrastructure** implements them (EF Core, Identity stores, JWT creation).
- **API** depends on the interfaces only; implementations are wired up through dependency injection.

Key design decisions:
- **DTOs at the API boundary** — entities are never bound from or returned to the client (prevents over-posting and leaking fields like `PasswordHash`).
- **Global exception middleware** returns a consistent `ApiResponse` error shape.
- **Secrets are never in source control** — the JWT signing key and seed admin credentials come from .NET User Secrets locally (Azure Key Vault planned for production).
- **Idempotent seeding at startup** — migrations, product data, roles and an admin user.

## Features

- Product catalog with **paging, filtering by brand/type, sorting and search**
- Shopping **basket** API
- **Register / login** returning a signed JWT; `GET api/account` returns the current user from the token
- Roles: new users are **Customer**; an **Admin** user is seeded from configuration
- Swagger UI with an **Authorize** button for testing protected endpoints

## API endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| GET | `/api/products` | – | Paged product list (`pageIndex`, `pageSize`, `brandId`, `typeId`, `sort`, `search`) |
| GET | `/api/products/{id}` | – | Single product |
| GET | `/api/products/brands` | – | All brands |
| GET | `/api/products/types` | – | All product types |
| GET | `/api/basket/{basketId}` | – | Get a basket |
| POST | `/api/basket` | – | Create / update a basket |
| DELETE | `/api/basket/{basketId}` | – | Delete a basket |
| POST | `/api/account/register` | – | Register → returns user + JWT |
| POST | `/api/account/login` | – | Login → returns user + JWT |
| GET | `/api/account` | Bearer JWT | Current user (from token claims) |

## Run it locally

**Prerequisites:** .NET 8 SDK, SQL Server LocalDB (comes with Visual Studio), Node.js + Angular CLI.

### 1. Configure secrets (one time)
From `ECommerce/SportsStore.API`:

```powershell
dotnet user-secrets set "Token:Key" "<a long random string, at least 64 characters>"
dotnet user-secrets set "AdminUser:Email" "admin@example.com"
dotnet user-secrets set "AdminUser:Password" "<an admin password>"
```

### 2. Run the API
```powershell
dotnet run --project SportsStore.API --launch-profile https
```
The database is created and seeded automatically on startup. Swagger: `https://localhost:7036/swagger`.

### 3. Run the Angular client
```powershell
cd ../sportsstore-client
npm install
ng serve
```
Open `http://localhost:4200`.

### Try the auth flow in Swagger
1. `POST /api/account/register` (or `login`) → copy the `token`.
2. Click **Authorize**, paste the token.
3. `GET /api/account` → 200 with your details. Without a token → 401.

## Roadmap

- [x] Solution skeleton, entities, EF Core migrations and seed data
- [x] Product repository, paging / filtering / sorting / search
- [x] Global error handling
- [x] Basket API
- [x] Angular client: paged product list
- [x] Identity + JWT: register, login, current user, roles
- [ ] Angular: login / register, JWT interceptor, basket UI
- [ ] Orders
- [ ] Stripe payments + checkout
- [ ] Admin endpoints and UI
- [ ] CI/CD with GitHub Actions
- [ ] Deploy to Azure (App Service, Azure SQL, Key Vault with Managed Identity)
