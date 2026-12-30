# Bled Market — Project Plan & Living Reference

> **Role of this file:** Single source of truth for the **Bled Market** project (`SiteEcommerceStandard`). Every implemented feature, custom requirement, database model, and upcoming phase is tracked here and kept up to date as the project evolves.

---

## 1. Project Overview & Stack
- **Project Name:** Bled Market (Site e-commerce de vente en ligne des produits du terroir tunisien)
- **Institution:** ISIMG Gabès — LSIM3 (2026–2027)
- **Supervisor:** Mme Asma Alakrout
- **Framework:** ASP.NET Core MVC (`.NET 11.0`)
- **Database:** SQL Server (`BledMarketDb` on `localhost`) via Entity Framework Core (Code First)
- **Authentication:** ASP.NET Core Identity (`ApplicationUser`)
- **UI:** Razor Views + Bootstrap 5 + Bootstrap Icons (`wwwroot/css/site.css`, `wwwroot/js/site.js`)
- **Currency:** TND (Dinars Tunisiens)

---

## 2. Team & Task Allocation (Cahier des Charges)
| Member | Assigned Modules |
|---|---|
| **Fadi Mrabti** | Project setup, SQL Server & EF Core Models/DbContext/Seed Data, Checkout & Order module (`BM-2026-XXXXXX`) |
| **Adem Mahmoudi** | Bootstrap 5 Layout & Theme, Shopping Cart (3-day DB persistence), Admin Bonus (CRUD Products/Categories) |
| **Mohamed Aziz Khaldi** | ASP.NET Core Identity (Register, Login, Logout), User Profile & Order History, Double Session & Security |
| **Islem Mabrouk** | Home & Product Catalog, Pagination, Filters (Category, Price, Popularity, Region), Product Details & Daily Offer |

---

## 3. Database Models (`Models/`)
1. **`ApplicationUser` (extends `IdentityUser`):** `FirstName`, `LastName`, `Address`, `City`, `CreatedAt`, `Orders`
2. **`Category`:** `Id`, `Name`, `Description`, `Products`
3. **`Product`:** `Id`, `Name`, `Description`, `Price` (`decimal(18,2)`), `Region`, `Stock`, `ImageUrl`, `Popularity`, `CreatedAt`, `CategoryId`, `Category`
4. **`CartItem`:** `Id`, `CartId`, `ProductId`, `Product`, `Quantity` *(Planned for Phase 5: add `UpdatedAt` for 3-day DB expiration)*
5. **`Order`:** `Id`, `OrderNumber` (`BM-2026-XXXXXX`), `OrderDate`, `Status`, `TotalAmount`, `FullName`, `ShippingAddress`, `City`, `PostalCode`, `PhoneNumber`, `UserId`, `User`, `OrderItems`
6. **`OrderItem`:** `Id`, `OrderId`, `Order`, `ProductId`, `Product`, `Quantity`, `UnitPrice`

### Seeded Data (`Data/DbInitializer.cs`)
- **5 Categories:** Huiles & Olives, Dattes & Fruits secs, Épices & Harissa, Miel & Confitures, Artisanat & Poterie
- **6 Products (with `.jpg` images in `wwwroot/images/`):**
  - `huile-olive.jpg` (Sfax — 32.50 TND)
  - `dattes.jpg` (Tozeur — 18.00 TND)
  - `harissa.jpg` (Cap Bon — 9.50 TND)
  - `miel.jpg` (Jendouba — 45.00 TND)
  - `epices.jpg` (Gabès — 14.00 TND)
  - `poterie.jpg` (Nabeul — 28.00 TND)

---

## 4. Progress & Implemented Features

### ✅ Phase 1 — Database & Setup (**Fadi Mrabti**)
- Created ASP.NET Core MVC project + EF Core + Identity packages (`11.0.0`).
- Created all 6 models, `ApplicationDbContext`, `InitialCreate` migration, and `BledMarketDb` in SQL Server.
- Added `DbInitializer.Seed(app)` and verified seeded data in SSMS 22.

### ✅ Phase 2 — Layout & Theme (**Adem Mahmoudi**)
- Updated `Views/Shared/_Layout.cshtml` with French language, Bled Market branding, Bootstrap Icons, Navbar links (`Accueil`, `Catalogue`, `Panier`, `Connexion/Inscription/Profil`), and Footer.
- Styled `wwwroot/css/site.css` with Bled Market palette (`--bm-primary: #2d6a4f`, `--bm-accent: #d4a373`, `--bm-bg-light: #faf9f6`) and `.product-card` hover effects.
- Added all 6 product `.jpg` images into `wwwroot/images/`.

### ✅ Phase 3 — Authentication & Profile (**Mohamed Aziz Khaldi**)
- Created `ViewModels`: `RegisterViewModel`, `LoginViewModel`, `ProfileViewModel`, `ChangePasswordViewModel`.
- Created `AccountController` (`Register`, `Login`, `Logout`, `Profile` GET/POST, `ChangePassword` GET/POST, `OrderDetails`).
- Created `Views/Account/Register.cshtml`, `Login.cshtml`, `Profile.cshtml`, `ChangePassword.cshtml`, `OrderDetails.cshtml`.
- **Custom Enhancements:**
  - **Password Eye Toggle:** `togglePassword()` in `wwwroot/js/site.js` on `Login.cshtml`, `Register.cshtml`, and `ChangePassword.cshtml`.
  - **Phone Country Code & Length Limit:** `CountryCode` dropdown (`+216`, `+33`, `+213`, `+212`, `+218`, `+1`) + `PhoneNumber` validated for 8–12 digits (`^\d{8,12}$`) in `ProfileViewModel`, `AccountController`, and `Profile.cshtml`.
  - **Login Inactivity Timeout (20 min):** Configured in `Program.cs` via `ConfigureApplicationCookie` (`ExpireTimeSpan = TimeSpan.FromMinutes(20)`, `SlidingExpiration = true`, redirects to `/Account/Login?expired=true` with warning banner).
  - **Order Details (`OrderDetails`):** Added `AccountController.OrderDetails(int id)` + `Views/Account/OrderDetails.cshtml` linked from the Profile order history table (with OrderDate column fix).

---

## 5. Remaining Phases & Requirements

### ✅ Phase 4 — Product Catalog, Filters, Pagination & Details (**Islem Mabrouk** — *merged via PR #3/#4 with Mohamed Aziz Khaldi*)
- Created `ViewModels/CatalogViewModel.cs` and `Controllers/ProductsController.cs`:
  - `Index`: List products with **Pagination** (6 items/page), **Search** by keyword, **Filters** by `CategoryId`, `Region`, `minPrice` / `maxPrice`, and **Sort** by `Popularity` or `Price`.
  - `Details(int id)`: Full product details (image, description, region, price in TND, stock availability, "Ajouter au panier" button).
- Created `Views/Shared/_ProductCard.cshtml`, `Views/Products/Index.cshtml`, `Views/Products/Details.cshtml`.
- Updated `Controllers/HomeController.cs` and `Views/Home/Index.cshtml` with Bled Market banner + top 3 featured products.
- *Completed PR #5 merge & polish:* Theme *Tapis & Harissa* + *Offre du jour / Louage* (-20%) + password strength meter & Caps Lock warning merged into `master` with improvements:
  - Stable daily offer selection (`DailyOffer.PickId` deterministic per-day score, immune to unrelated stock changes).
  - Consistent `-20%` offer display on `_ProductCard.cshtml`, `Products/Details.cshtml`, `Cart/Index.cshtml`, `Orders/Checkout.cshtml`, and the Louage widget.
  - Clear ` (maintenir)` hint (no duplicate label) and shake nudge on `[data-hold]` delete buttons.
  - Snappier `[data-progress]` submit animation (`350ms / 500ms` instead of `800ms / 1100ms`).
  - `Administration` link hidden from the `Compte` menu when logged out.
  - Merged duplicate `body` rule in `wwwroot/css/theme.css`.
  - Fixed guest redirect on `/Account/Login` (only shows `?expired=true` if an expired Identity cookie was present).
  - Aligned `Confirmée` status badge to `bg-success` across `/Admin`, `/Admin/Orders`, and `/Account/Profile`.
  - **Streetwear Hoodie Sticker Theme:** Generated 8 photorealistic Tunisian die-cut PNG stickers (`harissa-tin`, `zarbiya`, `khomsa`, `sidi-door`, `deglet-nour`, `olive-oil`, `felfel`, `poterie`) matching `louage.png` (thick white border + bold `#161413` ink outline), built seamless tileable `wwwroot/images/theme/hoodie-bg.jpg`, upgraded Hero collage + navbar brand icon, and fixed bidi order on `+216 · لاباس؟`.

### ✅ Phase 5 — Shopping Cart (**Adem Mahmoudi**)
- Added `UpdatedAt` property to `Models/CartItem.cs` with EF Core migration `20261225214849_AddCartItemUpdatedAt`.
- Removed duplicate `builder.Services.AddSession();` in `Program.cs` (3-day session preserved independently from 20-min login timeout).
- Created `Controllers/CartController.cs` (uses persistent 3-day `BledMarketCartId` cookie, automatic cleanup of expired rows older than 3 days, `Index`, `Add`, `UpdateQuantity`, `Remove`, `Clear`).
- Created `Views/Cart/Index.cshtml`, `ViewComponents/CartBadgeViewComponent.cs`, and `Views/Shared/Components/CartBadge/Default.cshtml` integrated into `_Layout.cshtml`.

### ✅ Phase 6 — Checkout & Order Confirmation (**Fadi Mrabti**)
- Created `ViewModels/CheckoutViewModel.cs`, `Controllers/OrdersController.cs` (`[Authorize]`, reads `BledMarketCartId` cookie, generates unique `BM-2026-XXXXXX` order number, updates `Product.Stock` and `Product.Popularity`, clears `CartItems`), and views `Views/Orders/Checkout.cshtml` & `Confirmation.cshtml`.
- Converted existing Arabic code comments to French in `DbInitializer.cs`, `Program.cs`, `_Layout.cshtml`, and `site.css`.

### ✅ Phase 7 — Order History & Admin Bonus (**Mohamed Aziz Khaldi** & **Adem Mahmoudi**)
- **Mohamed Aziz (✅ Verified end-to-end):** Full flow tested live on `http://localhost:5287` — `Catalogue` → `Details` → `Cart` (qty `2`, survived Login) → `Checkout` → `Confirmation` (`BM-2026-000001`, `65.00 TND`) → `Account/Profile` (`Historique de mes commandes` + `OrderDetails` + profile update + `ChangePassword` page). Verified directly in SQL Server (`Stock: 50 → 48`, `Popularity: 98 → 100`).
- **Adem (Bonus — ✅ Verified):** `Controllers/AdminController.cs` (`[Authorize(Roles = "Admin")]`) and `Views/Admin/` (`Index`, `Products`, `Categories`, `Orders`, `OrderDetails`).

### ✅ Audit, Security & UI Fixes (Post-Phase 7)
- **NuGet Security:** Upgraded all 5 EF Core & ASP.NET Core Identity packages from `11.0.0` to `11.0.1` — `dotnet list package --vulnerable --include-transitive` reports **0 vulnerable packages** (`NU1902` cleared).
- **Admin RBAC & AccessDenied:**
  - `Data/DbInitializer.cs` (`SeedAsync`) idempotently seeds the `"Admin"` role and demo admin account (`admin@bledmarket.tn` / `Admin@1234`, configurable via `AdminSeed:Email` & `AdminSeed:Password`).
  - `AdminController` restricted to `[Authorize(Roles = "Admin")]`; `Administration` link in `_Layout.cshtml` only visible when `User.IsInRole("Admin")`.
  - Added `AccountController.AccessDenied()` + styled `Views/Account/AccessDenied.cshtml` (HTTP 403).
- **Auth & Cookie Hardening:**
  - Identity lockout enabled (`MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = 10 min`, `lockoutOnFailure: true` with French lockout error).
  - Cookie explicitly configured (`HttpOnly = true`, `SameSite = Lax`, `SecurePolicy = SameAsRequest`, `AccessDeniedPath = "/Account/AccessDenied"`).
  - `AccountController.Profile` validates `CountryCode` against allow-list and checks `IdentityResult` from `UpdateAsync`.
- **Image Upload & URL Security (`AdminController`):**
  - `IsValidImageUrl()` restricts `ImageUrl` to empty, safe local `/images/...` (no `..` or `\`), or `http://`/`https://` URIs.
  - `SaveImageAsync()` enforces 5 MB limit, `image/*` MIME allow-list, extension allow-list, and magic-byte header verification (JPEG/PNG/GIF/WEBP).
- **Checkout Integrity & DB Uniqueness:**
  - Added unique index `IX_Orders_OrderNumber` in `ApplicationDbContext.OnModelCreating` + migration `20261230185139_AddOrderNumberUniqueIndex`.
  - Wrapped `OrdersController.Checkout` POST in a SQL transaction, re-verifies `Stock >= Quantity` before creating the order, and generates race-free sequential `BM-YYYY-XXXXXX` from the inserted SQL `Order.Id`.
- **Real Zarbiya Theme & UX/Accessibility Polish:**
  - Real Kairouan wool rug frame (`real-zarbiya-body.jpg` + cream tassels), 4 large draggable outer edge stickers with staggered single-sticker wiggle, Sliem bottom-left widget, Louage bottom-right widget, global elastic feedback, and `<select>` double-caret fix.
  - Styled error/404 page via `app.UseStatusCodePagesWithReExecute("/Home/StatusCodePage", "?code={0}")` (`HomeController.StatusCodePage` + `Views/Home/NotFound.cshtml`).
  - Crisp dark pill contrast on `/Cart` and `/Admin` headers/subtitles (`.bm-page-title`, `.bm-page-subtitle`) and cream backing on `Maintenir pour vider` (`.bm-btn-cream`) & back buttons.
  - Consistent order status badges (`Confirmée`/`Livrée` -> `bg-success`, `Expédiée` -> `bg-info text-dark`, `En préparation` -> `bg-warning text-dark`, `Annulée` -> `bg-danger`) across `Admin/Index`, `Admin/Orders`, `Admin/OrderDetails`, `Account/Profile`, and `Account/OrderDetails`.
  - Mobile `390x844` filter buttons (`flex-wrap`, `text-nowrap`), matching `<label for="...">` attributes on `Login`/`Register`, `aria-label`/`title` on all password eye toggle buttons, `_ValidationScriptsPartial` + phone validation hints on `Profile`, and `ImageUrl` validation spans on `CreateProduct`/`EditProduct`.

### ✅ Phase 8 — Final Testing, Security & Deliverables (**All Team**)
- End-to-end verification (`http://localhost:5287`) + SQL Server verification (`BledMarketDb` on `localhost`): `0` build warnings/errors, `0` NuGet vulnerabilities (`11.0.1`), all routes/images/RBAC/404/403/E2E checkout checks passed.
- Deliverables prepared locally (ignored in Git): Architecture diagram, Database schema (`BledMarketDb` ERD), PowerPoint presentation, speaker guide, and `README.md` at repo root.
- Commit `22b13fb` pushed to `origin/master`.
