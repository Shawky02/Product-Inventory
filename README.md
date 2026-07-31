# LuftBorn Code Test — Product Inventory

A full-stack CRUD application built for the LuftBorn .NET code test. It manages a
product inventory and demonstrates a clean, layered, and maintainable architecture,
plus Single Sign-On (SSO) via OpenID Connect.

- **Backend:** ASP.NET Core 8 Web API (C#), Entity Framework Core, SQLite
- **Frontend:** React + TypeScript + SCSS (Vite)
- **Database:** SQLite (created and seeded automatically on first run) — two related
  tables, `Products` and `Categories`, with `Guid` primary keys
- **SSO:** OpenID Connect (Authorization Code + PKCE) via a self-hosted OpenIddict
  identity provider

## Solution layout

```
src/
├── LuftBorn.Domain            → Entities only. No dependencies.
├── LuftBorn.Application        → Business rules: DTOs, service + repository
│                                 interfaces, services, mapping, exceptions.
├── LuftBorn.Infrastructure     → EF Core DbContext, entity configuration,
│                                 repository implementation, seeding.
├── LuftBorn.Api                → Controllers, middleware, JWT auth, DI wiring.
└── LuftBorn.IdentityProvider   → OpenIddict OpenID Connect server (SSO).
frontend/                       → React + TypeScript + SCSS SPA.
```

Dependencies point inward (Clean/Onion architecture). Interfaces live in
`Application`, so the business layer never depends on a concrete database.

Request flow for every product operation:

```
Controller  →  Service (IProductService)  →  Repository (IProductRepository)  →  EF Core / SQLite
```

- **Controllers** only translate HTTP to/from the service. No business logic.
- **Services** hold the use-case logic (including duplicate-name checks) and map
  entities to DTOs.
- **Repositories** are the only place that touches the database.

## Features

- **CRUD** for products (name, category, price, stock).
- **Normalized categories** — categories live in their own `Categories` table and
  are linked to products via a foreign key (`Product.CategoryId`). The add/edit
  form suggests existing categories via a searchable dropdown
  (`GET /api/products/categories`), and you can type a new one. The service does
  **get-or-create**, so category names are unique (case-insensitive) and no
  duplicate categories are ever created (e.g. "Peripherals" and "peripherals"
  resolve to the same row).
- **Duplicate protection** — product names are unique, compared
  case-insensitively and trimmed. A conflicting name returns `409 Conflict`
  (e.g. adding "WirELess MOUse" when "Wireless Mouse" already exists is rejected).
- **Soft delete** — `DELETE` never removes a row. It sets `IsActive = false` and
  stamps `DeletedAtUtc`, so records are retained and auditable (you can tell a
  delete apart from a plain update). EF Core global query filters hide inactive
  rows from every read automatically. Because the uniqueness check only considers
  active rows, a name freed by a delete can be reused.
- **Validation** — request DTOs use data annotations; invalid input returns `400`.
- **Central error handling** — `ExceptionHandlingMiddleware` maps domain
  exceptions to `404` / `409` responses.
- **SSO** — reads are public; creating, updating and deleting require a signed-in
  user (see below).

## Design decisions

- **`Guid` primary keys** — IDs are exposed directly in the API/URLs, so `Guid`s
  are used instead of sequential `int`s to make them non-enumerable (you can't
  walk `/products/1`, `/2`, …) and globally unique. Keys are generated
  application-side by EF Core's built-in **sequential GUID** generator to keep
  index locality reasonable. (On .NET 9 this would be `Guid.CreateVersion7()`;
  on SQL Server, `NEWSEQUENTIALID()`.)
- **Category as its own table** — rather than a free-text string, `Category` is a
  proper entity with a one-to-many relationship to `Product`. This normalizes the
  data, enforces unique category names, and models the domain the way a real
  system would.
- **Soft delete over hard delete** — deleting sets `IsActive`/`DeletedAtUtc`
  instead of removing the row, preserving history and audit trail. Global query
  filters keep the rest of the code oblivious to it (reads never see deleted
  rows). This is the pattern most production systems use for user-facing data.
- **Layered architecture** — see the solution layout above; controllers stay thin,
  services own the business rules, repositories own data access, and interfaces
  keep the dependencies pointing inward.

## Prerequisites

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

## Running tests

Unit tests live in `tests/LuftBorn.Application.Tests` and cover the core
`ProductService` rules (duplicate names, category get-or-create/reactivation,
soft delete, not-found). Fakes are hand-rolled in-memory repositories — no
mocking library.

```bash
dotnet test
```

## Running the app

Three processes run side by side. Start each in its own terminal.

**1. Identity provider (SSO)** — http://localhost:5099

```bash
dotnet run --project src/LuftBorn.IdentityProvider
```

**2. API** — http://localhost:5140 (Swagger at `/swagger`)

```bash
dotnet run --project src/LuftBorn.Api
```

**3. Frontend** — http://localhost:5173

```bash
cd frontend
npm install
npm run dev
```

Open http://localhost:5173. The product list is visible to everyone. Click
**Sign in** to authenticate, then you can add, edit and delete products.

Demo credentials: **`demo` / `Password123!`**

## API endpoints

| Method | Route                     | Auth       | Description               |
| ------ | ------------------------- | ---------- | ------------------------- |
| GET    | `/api/products`           | Anonymous  | List all products         |
| GET    | `/api/products/categories`| Anonymous  | Distinct categories       |
| GET    | `/api/products/{id}`      | Anonymous  | Get a single product      |
| POST   | `/api/products`           | Required   | Create a product          |
| PUT    | `/api/products/{id}`      | Required   | Update a product          |
| DELETE | `/api/products/{id}`      | Required   | Delete a product          |

## How SSO works

The flow is the standard OpenID Connect **Authorization Code + PKCE**:

```
Browser (SPA)          Identity Provider (5099)          API (5140)
     │  1. Sign in ──────────►│                               │
     │                        │  login page → issue code      │
     │  2. code ◄─────────────│                               │
     │  3. code → token ─────►│  (PKCE verified)              │
     │  4. access_token ◄─────│                               │
     │  5. Bearer token ───────────────────────────────────► │  validates JWT
     │                                              201/200 ◄─ │  (Authority + Audience)
```

- **Identity provider** (`LuftBorn.IdentityProvider`) is an OpenIddict server. On
  startup it seeds a public SPA client (`luftborn-spa`, PKCE required) and an API
  scope (`products.access`). The demo user store is in-memory and clearly marked
  as demo-only.
- **API** validates access tokens with JWT bearer authentication. The issuer and
  audience come from configuration (`Authentication` section in
  `appsettings.json`), so nothing is hard-coded.
- **Frontend** uses `oidc-client-ts` to run the code+PKCE flow (writing an OIDC
  client by hand is a security anti-pattern, hence the library). The access token
  is attached to write requests automatically.

### Swapping the identity provider (ADFS / Entra ID / Google)

Because everything is standard OIDC, switching providers is a **configuration
change, not a code change**:

1. In `src/LuftBorn.Api/appsettings.json`, point `Authentication:Authority` and
   `Authentication:Audience` at the new provider.
2. In the frontend, set `VITE_OIDC_AUTHORITY`, `VITE_OIDC_CLIENT_ID` and
   `VITE_OIDC_SCOPE` (e.g. in a `.env` file) to the new provider's values.
3. Register the SPA redirect URI (`http://localhost:5173/callback`) with that
   provider.

This is why ADFS — recommended by the test — is a drop-in replacement: it speaks
the same protocol; only the authority URL and client registration differ.

## Notes

- Databases (`luftborn.db`, `identity.db`) are created and migrated on startup and
  are git-ignored.
- The frontend dev server proxies `/api` to the backend, so no CORS setup is
  needed there during development.
