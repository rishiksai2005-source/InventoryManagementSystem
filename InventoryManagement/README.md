# Inventory Management System

A full-stack web application built with **C#**, **ASP.NET Core MVC**, **MS SQL Server**, and **ADO.NET**.

---

## Tech Stack

| Layer      | Technology                          |
|------------|-------------------------------------|
| Language   | C# (.NET 8)                         |
| Framework  | ASP.NET Core MVC                    |
| Database   | MS SQL Server                       |
| Data Access| ADO.NET (SqlConnection, SqlCommand) |
| Frontend   | Razor Views, HTML5, CSS3, JavaScript|
| API        | ASP.NET Core Web API (REST)         |

---

## Features

- **Dashboard** – KPI cards (total products, suppliers, low-stock count, inventory value, stock in/out), low-stock alerts, recent transactions
- **Product Management** – CRUD, search by name/SKU, filter by category, low-stock highlighting
- **Supplier Management** – CRUD, search, product count per supplier
- **Stock Transactions** – Record stock IN / OUT with atomic DB transaction, filter by product/type
- **REST API** – Full CRUD endpoints for Products, Suppliers, and Stock Transactions
- **Authentication** – Session-based login

---

## Project Structure

```
InventoryManagement/
├── Controllers/
│   ├── AccountController.cs
│   ├── DashboardController.cs
│   ├── ProductController.cs
│   ├── SupplierController.cs
│   ├── StockController.cs
│   └── Api/
│       ├── ProductsApiController.cs
│       ├── SuppliersApiController.cs
│       └── StockApiController.cs
├── Data/                          ← ADO.NET repositories
│   ├── ProductRepository.cs
│   ├── SupplierRepository.cs
│   ├── StockTransactionRepository.cs
│   ├── UserRepository.cs
│   └── DashboardRepository.cs
├── Models/
│   ├── Product.cs
│   ├── Supplier.cs
│   ├── StockTransaction.cs
│   ├── User.cs
│   └── DashboardViewModel.cs
├── Views/
│   ├── Account/Login.cshtml
│   ├── Dashboard/Index.cshtml
│   ├── Product/  (Index, Create, Edit, Details)
│   ├── Supplier/ (Index, Create, Edit, Details)
│   ├── Stock/    (Index, Create, Details)
│   └── Shared/   (_Layout, _ValidationScriptsPartial)
├── wwwroot/
│   ├── css/site.css
│   └── js/site.js
├── SQL/schema.sql                 ← DB schema + seed data
├── appsettings.json
└── Program.cs
```

---

## Setup Instructions

### 1. Database

Open **SQL Server Management Studio** (or Azure Data Studio) and run:

```sql
-- Run the full script
SQL/schema.sql
```

This creates the `InventoryDB` database, all tables, and seed data.

### 2. Connection String

Edit `appsettings.json` if your SQL Server instance name differs:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=InventoryDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Use `Server=localhost` or `Server=YOUR_INSTANCE_NAME` as needed.

### 3. Run the Application

```bash
cd InventoryManagement
dotnet restore
dotnet run
```

Navigate to `https://localhost:5001` (or the port shown in the console).

### 4. Login

| Username | Password  | Role  |
|----------|-----------|-------|
| admin    | Admin@123 | Admin |

---

## REST API Endpoints

### Products
| Method | Endpoint              | Description        |
|--------|-----------------------|--------------------|
| GET    | /api/products         | List all products  |
| GET    | /api/products/{id}    | Get product by ID  |
| POST   | /api/products         | Create product     |
| PUT    | /api/products/{id}    | Update product     |
| DELETE | /api/products/{id}    | Delete product     |

### Suppliers
| Method | Endpoint              | Description         |
|--------|-----------------------|---------------------|
| GET    | /api/suppliers        | List all suppliers  |
| GET    | /api/suppliers/{id}   | Get supplier by ID  |
| POST   | /api/suppliers        | Create supplier     |
| PUT    | /api/suppliers/{id}   | Update supplier     |
| DELETE | /api/suppliers/{id}   | Delete supplier     |

### Stock Transactions
| Method | Endpoint        | Description              |
|--------|-----------------|--------------------------|
| GET    | /api/stock      | List transactions        |
| GET    | /api/stock/{id} | Get transaction by ID    |
| POST   | /api/stock      | Record new transaction   |

---

## Key Design Decisions

- **ADO.NET only** – no ORM (Entity Framework). All DB access uses `SqlConnection`, `SqlCommand`, `SqlDataReader`, and `SqlTransaction`.
- **Soft deletes** – Products and Suppliers are marked `IsActive = 0` rather than physically deleted.
- **Atomic stock updates** – `StockTransactionRepository.AddTransaction` wraps the insert + stock update in a `SqlTransaction` to prevent partial updates.
- **Session-based auth** – Simple username/role stored in `ISession`. Production systems should use ASP.NET Core Identity with proper password hashing.
