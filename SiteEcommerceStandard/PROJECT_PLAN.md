# Bled Market — Project Plan & Living Reference

> **Role of this file:** Single source of truth for the **Bled Market** project (`SiteEcommerceStandard`). Every implemented feature, custom requirement, database model, and upcoming phase is tracked here and kept up to date as the project evolves.

---

## 1. Project Overview & Stack
- **Project Name:** Bled Market (Site e-commerce de vente en ligne des produits du terroir tunisien)
- **Institution:** ISIMG Gabès — LSIM3 (2026–2027)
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
| **Mohamed Aziz Khaldi** | ASP.NET Core Identity (Register, Login, Logout), User Profile & Order History |
| **Islem Mabrouk** | Home & Product Catalog, Pagination, Filters (Category, Price, Popularity, Region), Product Details |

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

### 🔄 Phase 3 — Authentication & Profile (**Mohamed Aziz Khaldi**)
- Created `ViewModels`: `RegisterViewModel`, `LoginViewModel`, `ProfileViewModel`.
- Created `AccountController` (`Register`, `Login`, `Logout`, `Profile` GET/POST).
- Created `Views/Account/Register.cshtml`, `Login.cshtml`, `Profile.cshtml`.
- **Custom Enhancements:**
  - **Password Eye Toggle:** `togglePassword()` in `wwwroot/js/site.js` on `Login.cshtml` and `Register.cshtml`.
  - **Phone Country Code & Length Limit:** `CountryCode` dropdown (`+216`, `+33`, `+213`, `+212`, `+218`, `+1`) + `PhoneNumber` validated for 8–12 digits (`^\d{8,12}$`) in `ProfileViewModel`, `AccountController`, and `Profile.cshtml`.
  - **Login Inactivity Timeout (20 min):** Configured in `Program.cs` via `ConfigureApplicationCookie` (`ExpireTimeSpan = TimeSpan.FromMinutes(20)`, `SlidingExpiration = true`, redirects to `/Account/Login?expired=true` with warning banner).
  - **Order Details (`OrderDetails`):** Added `AccountController.OrderDetails(int id)` + `Views/Account/OrderDetails.cshtml` linked from the Profile order history table.

---

## 5. Remaining Phases & Requirements

### ⏳ Phase 4 — Product Catalog, Filters, Pagination & Details (**Islem Mabrouk**)
- `ProductsController`:
  - `Index`: List products with **Pagination** (e.g., 6 items/page), **Search** by keyword, **Filters** by `CategoryId`, `Region`, `minPrice` / `maxPrice`, and **Sort** by `Popularity` or `Price`.
  - `Details(int id)`: Full product details (image, description, region, price in TND, stock availability, "Ajouter au panier" button).
- `HomeController` / `Views/Home/Index.cshtml`: Welcome banner + featured/popular Bled Market products.

### ⏳ Phase 5 — Shopping Cart (**Adem Mahmoudi**)
- **3-Day Cart Persistence Rule (Important!):**
  - Configure `AddSession` in `Program.cs` with `IdleTimeout = TimeSpan.FromDays(3)` and `Cookie.MaxAge = TimeSpan.FromDays(3)`.
  - Store `CartId` in a persistent 3-day cookie (`Expires = DateTimeOffset.UtcNow.AddDays(3)`) so the cart survives browser restarts and 20-minute login timeouts.
  - Add `DateTime UpdatedAt { get; set; } = DateTime.Now;` to `CartItem.cs` (+ new migration `AddCartItemUpdatedAt`) and automatically remove expired `CartItem` rows older than 3 days from SQL Server.
- `CartController` & `Views/Cart/Index.cshtml`:
  - Add product to cart, increment/decrement quantity (`+` / `-`), remove item, display line subtotals and total in TND.
  - Show live item count badge on the `Panier` navbar link.

### ⏳ Phase 6 — Checkout & Order Confirmation (**Fadi Mrabti**)
- `OrdersController` (`[Authorize]`):
  - `Checkout` (GET/POST): Display cart summary + shipping form (`FullName`, `ShippingAddress`, `City`, `PostalCode`, `PhoneNumber`), pre-filled from the logged-in user's `ApplicationUser` profile if available.
  - Generate unique order number in format `BM-2026-XXXXXX` (e.g. `BM-2026-000001`).
  - Save `Order` and `OrderItems`, decrement `Product.Stock`, increment `Product.Popularity`, and clear `CartItems`.
  - `Confirmation(int id)`: Display order confirmation with the generated `OrderNumber`.

### ⏳ Phase 7 — Order History & Admin Bonus (**Mohamed Aziz Khaldi** & **Adem Mahmoudi**)
- **Mohamed Aziz:** Verify full order history list + order details modal/page in `Account/Profile`.
- **Adem (Bonus):** Simple Admin section (`AdminController` / `[Authorize(Roles = "Admin")]` or admin account seed) to Add/Edit/Delete `Products` & `Categories` and view all `Orders`.

### ⏳ Phase 8 — Final Testing & Deliverables (**All Team**)
- End-to-end testing in Google Chrome + SQL Server verification in SSMS 22.
- Deliverables: Class Diagram, Database Schema, Source Code, PowerPoint / Video presentation.
