# Bled Market — Produits du terroir tunisien

Application web e-commerce full-stack développée avec **ASP.NET Core MVC (.NET 11.0)**, **Entity Framework Core 11.0.1 (Code First)**, **SQL Server** et **ASP.NET Core Identity**.

Projet académique — **ISIMG Gabès · LSIM3 (2026–2027)**  
**Encadrante :** Mme Asma Alakrout

---

## Équipe
| Membre | Modules principaux |
|---|---|
| **Fadi Mrabti** | Initialisation, Modèles EF Core & SQL Server, Seed Data, Commandes transactionnelles (`BM-2026-XXXXXX`) |
| **Adem Mahmoudi** | Layout Bootstrap 5, Thème visuel, Panier persistant 3 jours (DB), Bonus Administration (CRUD & statuts) |
| **Mohamed Aziz Khaldi** | ASP.NET Core Identity (Auth, Profil `+216`, Historique), Double durée de session & Sécurité |
| **Islem Mabrouk** | Page d'accueil, Catalogue produits, Filtres, Pagination, Fiche produit & Offre du jour |

---

## Fonctionnalités principales
- **Accueil & Catalogue :** Top 3 produits vedettes, recherche, filtres cumulables (catégorie, région, prix min/max, en stock), tri (popularité / prix), pagination (6/page) et fiche produit détaillée.
- **Offre du jour « Louage » (-20%) :** Sélection quotidienne déterministe (`DailyOffer.PickId`) appliquée sur tout le parcours d'achat avec compte à rebours.
- **Panier persistant 3 jours :** Cookie `BledMarketCartId` indépendant de la connexion + purge automatique (`CartItem.UpdatedAt`), badge dynamique (`CartBadgeViewComponent`) et bouton maintenir-pour-supprimer.
- **Comptes & Double durée de session :**
  - Connexion Identity avec expiration glissante après **20 minutes d'inactivité**.
  - Panier sauvegardé **3 jours** en base de données.
  - Bouton œil accessible, jauge de force mot de passe, avertissement Verr. Maj, indicatif pays (`+216` par défaut) et historique anti-IDOR.
- **Commandes transactionnelles :** Vérification du stock, transaction SQL atomique (`BeginTransactionAsync`), index unique `IX_Orders_OrderNumber` et numérotation `BM-YYYY-XXXXXX`.
- **Administration (`[Authorize(Roles = "Admin")]`) :** Tableau de bord KPI, alertes stock faible (≤ 5), CRUD produits/catégories, upload d'images sécurisé (≤ 5 Mo, MIME + magic bytes) et gestion des statuts de commande.
- **Sécurité & UX :** Lockout (5 échecs / 10 min), `ImageUrl` filtré, `0 Html.Raw`, Anti-CSRF sur tous les `POST`, pages `404`/`403` personnalisées, thème **« Tapis & Harissa »** responsive et accessible.

---

## Lancer le projet en local

### Prérequis
- [.NET 11 SDK](https://dotnet.microsoft.com/)
- SQL Server (instance `localhost`)

### Étapes
```bash
git clone https://github.com/Devloper666/SiteEcommerceStandard.git
cd SiteEcommerceStandard/SiteEcommerceStandard
dotnet ef database update
dotnet run
```

La base `BledMarketDb`, les 5 catégories, les 6 produits initiaux et le compte administrateur de démonstration sont créés automatiquement au démarrage via `DbInitializer.SeedAsync`.

- **Compte Admin démo :** `admin@bledmarket.tn` / `Admin@1234` *(configurable via `AdminSeed:Email` et `AdminSeed:Password`)*

---

## Structure du dépôt
```text
SiteEcommerceStandard/
├── Controllers/       # Home, Products, Cart, Orders, Account, Admin
├── Data/              # ApplicationDbContext, DbInitializer, DailyOfferQueries
├── Migrations/        # InitialCreate, AddCartItemUpdatedAt, AddOrderNumberUniqueIndex
├── Models/            # ApplicationUser, Category, Product, CartItem, Order, OrderItem, DailyOffer
├── ViewComponents/    # CartBadgeViewComponent, DailyOfferViewComponent
├── ViewModels/        # Catalog, Checkout, Login, Register, Profile, ChangePassword
├── Views/             # Vues Razor + Layout commun
├── wwwroot/           # CSS (theme.css), JS (theme.js), images produits & thème
└── PROJECT_PLAN.md    # Documentation vivante du projet
```
