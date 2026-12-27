# Product Inventory System

A full-stack **Product Inventory Management System** built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, and **SQL Server**, following a clean **3-Tier (N-Tier) Architecture** with a strongly-typed **Repository Pattern** and **Dependency Injection**.

---

## Features

### Core CRUD Operations
- **List Products** with responsive Bootstrap UI
- **Create Product** with client-side and server-side validation
- **Edit Product** with pre-filled form data and uniqueness checks
- **Product Details** card displaying full product metadata
- **Soft Delete** (`IsActive = false`) — records are preserved in the database and filtered out from active queries

### Inventory & UX Enhancements
- **Search & Category Filter** — case-insensitive search by `Name` or `SKU`, plus filtering by `ProductCategory`
- **Server-Side Pagination** — preserves active search and category filters across pages
- **Low Stock Alerts** — dedicated `/Products/LowStock` view showing items where `StockQuantity < 5`, plus visual warning badges across the app
- **Restock Workflow** — dedicated `/Products/Restock/{id}` page enforcing positive quantity increments (`> 0`)
- **Automatic Database Migration & Seeding** — applies EF Core migrations and seeds 12 sample products (including low-stock items across all categories) on first startup

---

## Tech Stack

| Layer / Area | Technology |
| --- | --- |
| Framework | ASP.NET Core MVC (`.NET 10.0`) |
| Language | C# |
| ORM | Entity Framework Core `10.0.0-preview.3.25171.6` |
| Database | SQL Server (LocalDB by default) |
| Frontend | Razor Views, Bootstrap, jQuery, jQuery Validation Unobtrusive |
| Architecture | 3-Tier (DAL, BLL, PL), Dedicated Repository Pattern, Manual Mapping, DI |

---

## Solution Architecture

The solution is separated into three independent layers following the **Separation of Concerns (SoC)** principle:

```text
ProductInventorySystem/
├── ProductInventorySystem.slnx
├── .gitignore
├── README.md
│
├── ProductInventorySystem.DAL/              # Data Access Layer
│   ├── Data/
│   │   ├── AppDbContext.cs                  # EF Core DbContext
│   │   ├── DbInitializer.cs                 # Auto migration & sample data seeding
│   │   └── Configurations/
│   │       └── ProductConfiguration.cs      # Fluent API entity rules
│   ├── Entities/
│   │   ├── Product.cs                       # Product entity model
│   │   └── ProductCategory.cs               # Enum: Electronics, Grocery, Clothing, Stationery, Other
│   ├── Migrations/                          # EF Core migrations & model snapshot
│   └── Repositories/
│       ├── IProductRepository.cs            # Product repository contract
│       └── ProductRepository.cs             # EF Core implementation (AsNoTracking for reads)
│
├── ProductInventorySystem.BLL/              # Business Logic Layer
│   ├── Mapping/
│   │   └── ProductMapper.cs                 # Manual Entity <-> ViewModel mapping
│   ├── Services/
│   │   ├── IProductService.cs               # Business service contract
│   │   └── ProductService.cs                # Validation, business rules & orchestration
│   └── ViewModels/
│       ├── ProductViewModel.cs              # Create / Edit form model with DataAnnotations
│       ├── ProductDisplayViewModel.cs       # Read-only display & Low Stock model
│       ├── ProductListViewModel.cs          # Paginated list with search/filter state
│       └── RestockViewModel.cs              # Stock replenishment model
│
└── Product Inventory System/                # Presentation Layer (ASP.NET Core MVC)
    ├── Controllers/
    │   ├── HomeController.cs
    │   └── ProductsController.cs            # Depends ONLY on IProductService
    ├── Properties/
    │   └── launchSettings.json              # Local HTTP/HTTPS profiles
    ├── Views/
    │   ├── Home/
    │   ├── Products/                        # Index, Create, Edit, Details, Delete, LowStock, Restock
    │   └── Shared/                          # _Layout, Error, _ValidationScriptsPartial
    ├── wwwroot/                             # Static assets (CSS, JS, Bootstrap, jQuery)
    ├── appsettings.json                     # Connection string & logging config
    └── Program.cs                           # DI registration, seeding & middleware pipeline
```

### Layer Isolation & Dependency Injection
Registered in [`Program.cs`](Product%20Inventory%20System/Program.cs):
- `AppDbContext` → SQL Server (`DefaultConnection`)
- `IProductRepository` → `ProductRepository` (Scoped)
- `IProductService` → `ProductService` (Scoped)

`ProductsController` communicates **strictly** with `IProductService` and has no direct reference to `AppDbContext` or `IProductRepository`.  
A **dedicated repository** (`IProductRepository`) is used instead of a generic repository.

---

## Database Schema & Configuration

All database constraints are configured using EF Core **Fluent API** in [`ProductConfiguration.cs`](ProductInventorySystem.DAL/Data/Configurations/ProductConfiguration.cs):

| Property | Type | Rules / Constraints |
| --- | --- | --- |
| `Id` | `int` | Primary key |
| `Name` | `string` | Required, max length `100` |
| `SKU` | `string` | Required, max length `20`, **Unique Index** |
| `Description` | `string?` | Optional, max length `500` |
| `Price` | `decimal` | Precision `(18, 2)` |
| `StockQuantity` | `int` | Non-negative integer |
| `Category` | `ProductCategory` | Stored as `string` (max length `50`) |
| `IsActive` | `bool` | Default `true` (used for soft delete) |
| `CreatedAt` | `DateTime` | Default SQL `GETUTCDATE()` |
| `ExpiryDate` | `DateTime?` | Nullable; required for `Grocery` category |

---

## Validation & Business Rules

### Client-Side Validation (Data Annotations)
Defined on [`ProductViewModel.cs`](ProductInventorySystem.BLL/ViewModels/ProductViewModel.cs):
- `Name`: `[Required]`, `[StringLength(100)]`
- `SKU`: `[Required]`, `[StringLength(20)]`
- `Description`: `[StringLength(500)]`
- `Price`: `[Range(0.01, double.MaxValue)]`
- `StockQuantity`: `[Range(0, int.MaxValue)]`

### Server-Side Business Rules
Enforced in [`ProductService.cs`](ProductInventorySystem.BLL/Services/ProductService.cs) before saving:
1. **Grocery Expiry Rule:** Products in `ProductCategory.Grocery` **must** have an `ExpiryDate`.
2. **Future Expiry Date:** `ExpiryDate` cannot be in the past (`< DateTime.Today`).
3. **Unique SKU:** Verified against the database (`SKUExistsAsync`), excluding the current product ID during edits.
4. **Positive Restock Quantity:** Restock amount must be strictly greater than `0`.
5. **Invalid ID Handling:** Accessing or modifying a non-existent or soft-deleted product returns `404 Not Found`.

---

## Application Routes

| Route | HTTP | Description |
| --- | --- | --- |
| `/` or `/Products` | `GET` | Paginated product list with search & category filter |
| `/Products/Details/{id}` | `GET` | View detailed product information |
| `/Products/Create` | `GET` / `POST` | Create a new product |
| `/Products/Edit/{id}` | `GET` / `POST` | Update an existing product |
| `/Products/Delete/{id}` | `GET` / `POST` | Confirm and soft-delete a product |
| `/Products/LowStock` | `GET` | List products with `StockQuantity < 5` |
| `/Products/Restock/{id}` | `GET` / `POST` | Replenish stock quantity for a product |

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server / SQL Server LocalDB (included with Visual Studio)
- (Optional) Visual Studio 2022/2026 or VS Code

### 1. Clone the Repository
```bash
git clone https://github.com/<your-username>/ProductInventorySystem.git
cd ProductInventorySystem
```

### 2. Configure the Connection String
Update `ConnectionStrings:DefaultConnection` in [`Product Inventory System/appsettings.json`](Product%20Inventory%20System/appsettings.json) if you are not using SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ProductInventoryDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

### 3. Restore & Run
```bash
dotnet restore
dotnet run --project "Product Inventory System/Product Inventory System.csproj"
```

On startup, `DbInitializer.SeedAsync()` automatically:
1. Applies pending EF Core migrations (`MigrateAsync()`).
2. Seeds **12 sample products** across all categories (including low-stock items) if the `Products` table is empty.

### 4. Open in Browser
- HTTP: `http://localhost:5147`
- HTTPS: `https://localhost:7213`

*(Default route opens directly on `Products/Index`.)*

---

## EF Core Migrations (Optional)

If you modify entities or configurations, you can manage migrations with:

```bash
dotnet ef migrations add <MigrationName> \
  --project ProductInventorySystem.DAL \
  --startup-project "Product Inventory System"

dotnet ef database update \
  --project ProductInventorySystem.DAL \
  --startup-project "Product Inventory System"
```

---

## License

This project is open source and available for learning and portfolio use. Feel free to customize or extend it.
