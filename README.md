<div align="center">

# 🧥 ClothShop Management API

**A production-ready REST API for managing a cloth shop business**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/apps/aspnet)
[![SQL Server](https://img.shields.io/badge/SQL_Server-2019+-CC2927?style=for-the-badge&logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![JWT](https://img.shields.io/badge/JWT-Auth-000000?style=for-the-badge&logo=jsonwebtokens)](https://jwt.io/)
[![Swagger](https://img.shields.io/badge/Swagger-UI-85EA2D?style=for-the-badge&logo=swagger)](https://swagger.io/)

*Handles products, categories, customers, and orders with role-based JWT authentication, BCrypt password hashing, and dual-format order submission (JSON & multipart/form-data).*

</div>

---

## ✨ Features

- 🔐 **JWT Authentication** with role-based access control (Admin / User)
- 🔑 **BCrypt password hashing** — no plain-text passwords ever stored
- 🛒 **Smart order system** — accepts both `multipart/form-data` and `application/json`
- 🖼️ **Image upload** — product and customer images stored on server
- 📦 **Stored procedure** — `sp_SaveOrder` handles stock validation, customer upsert, and order totals atomically
- 🔒 **CORS protection** — restricted to configured allowed origins
- 📄 **Swagger UI** — fully documented, try-it-out enabled in development

---

## 🛠️ Tech Stack

| Concern | Technology |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Database | SQL Server / LocalDB |
| Authentication | JWT Bearer (HMAC SHA-256) |
| Password Security | BCrypt.Net-Next 4.0 |
| API Documentation | Swagger / OpenAPI 3.0 |

---

## 📁 Project Structure

```
ClothShopManagement_API/
│
├── Controllers/
│   ├── AuthController.cs               # POST /api/auth/login
│   ├── ProductsController.cs           # CRUD + image upload
│   ├── ProductCategoriesController.cs  # Category management
│   ├── CustomersController.cs          # Customer management
│   ├── OrdersController.cs             # Orders (form-data & JSON)
│   └── UsersController.cs              # User management (Admin only)
│
├── Models/                             # EF Core entity models
├── ViewModels/                         # Request / response DTOs
├── DTO/                                # Data transfer objects
├── Helpers/
│   └── JwtHelper.cs                    # Token generation
│
├── Data/
│   ├── ApplicationDbContext.cs         # EF Core DB context
│   └── SQLQuerySP.sql                  # sp_SaveOrder stored procedure
│
├── appsettings.json                    # App configuration
└── Program.cs                          # Middleware & DI setup
```

---

## 🚀 Getting Started

### Prerequisites

| Tool | Version |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8) | 8.0+ |
| [Visual Studio](https://visualstudio.microsoft.com/) | 2022 (v17+) |
| [SQL Server](https://www.microsoft.com/sql-server) | 2019+ or LocalDB |
| [SSMS](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms) | Any recent version |

---

### Step 1 — Clone

```bash
git clone https://github.com/your-username/ClothShopManagement_API.git
cd ClothShopManagement_API
```

---

### Step 2 — Configure `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClothShopManagementDB;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Key": "YourSecretKeyHereMinimum32Characters!",
    "Issuer": "ClothShopManagement_API",
    "Audience": "ClothShopClient"
  },
  "AllowedOrigins": [
    "http://localhost:3000",
    "http://localhost:4200"
  ]
}
```

> ⚠️ **JWT Key must be at least 32 characters.** For production, move it to environment variables or `dotnet user-secrets`.

---

### Step 3 — Apply Migrations

Open **Package Manager Console** → run:

```powershell
Update-Database
```

---

### Step 4 — Run the Stored Procedure

In **SSMS** or **SQL Server Object Explorer → New Query**, paste the full contents of `Data/SQLQuerySP.sql` and execute.

> This creates `sp_SaveOrder` which handles stock validation, customer upsert, and order total calculation in a single atomic transaction.

---

### Step 5 — Seed the First Admin User

```sql
INSERT INTO Users (UserName, Password, UserRole, IsActive)
VALUES (
  'admin',
  '$2b$11$yqOvLEXvAjbyrXVH2.iXz.Kji.DeLsj/NZ1ts9DSX8LmqBvLG54Wa',
  'Admin',
  1
);
```

> Default credentials → **username:** `admin` **password:** `Admin@123`  
> The hash is BCrypt-encrypted — the plain password is never stored.

---

### Step 6 — Run

Press **▶ https** in Visual Studio. Swagger opens at:

```
https://localhost:7000/swagger
```

---

## 🔐 Authentication Flow

```
POST /api/auth/login
        │
        ▼
  { "token": "eyJhbG..." }
        │
        ▼
Authorization: Bearer <token>
        │
        ▼
  Protected endpoints unlocked
```

**In Swagger** → Click **Authorize 🔓** → enter `Bearer <your_token>`

**In Postman** → Authorization tab → Type: **Bearer Token** → paste token

---

## 📌 API Reference

### 🔑 Authentication

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/login` | ❌ | Get JWT token |

**Request:**
```json
{
  "userName": "admin",
  "password": "Admin@123"
}
```

---

### 📦 Product Categories

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/productcategories` | ✅ | List all categories |
| `GET` | `/api/productcategories/{id}` | ✅ | Get by ID |
| `POST` | `/api/productcategories` | ✅ Admin | Create category |
| `PUT` | `/api/productcategories/{id}` | ✅ Admin | Update category |
| `DELETE` | `/api/productcategories/{id}` | ✅ Admin | Delete category |

**Create / Update body:**
```json
{
  "categoryName": "Shirts",
  "categoryDescription": "All types of shirts"
}
```

---

### 👕 Products

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/products` | ✅ | List all products |
| `GET` | `/api/products/{id}` | ✅ | Get by ID |
| `GET` | `/api/products/category/{id}` | ✅ | Get by category |
| `POST` | `/api/products` | ✅ Admin | Create product |
| `PUT` | `/api/products/{id}` | ✅ Admin | Update product |
| `DELETE` | `/api/products/{id}` | ✅ Admin | Delete product |

**Create / Update** — `multipart/form-data`:

| Field | Type | Required |
|---|---|---|
| ProductName | text | ✅ |
| ProductCategoryId | number | ✅ |
| UnitPrice | number | ✅ |
| AvailableQuantity | number | ✅ |
| Size | text | ❌ |
| Color | text | ❌ |
| ProductDescription | text | ❌ |
| ProductImage | file | ❌ |

---

### 👤 Customers

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `GET` | `/api/customers` | ✅ | List all customers |
| `GET` | `/api/customers/{id}` | ✅ | Get by ID |
| `DELETE` | `/api/customers/{id}` | ✅ Admin | Delete customer |

> Customers are created automatically when an order is placed.

---

### 🛒 Orders

| Method | Endpoint | Body | Description |
|---|---|---|---|
| `GET` | `/api/orders` | — | List all orders |
| `GET` | `/api/orders/{id}` | — | Get order by ID |
| `POST` | `/api/orders` | form-data | Create order |
| `POST` | `/api/orders/json` | JSON | Create order |
| `PUT` | `/api/orders/{id}` | form-data | Update order |
| `PUT` | `/api/orders/json/{id}` | JSON | Update order |
| `DELETE` | `/api/orders/{id}` | — | Delete order |

**Form-data fields:**

| Field | Required | Notes |
|---|---|---|
| CustomerName | ✅ | — |
| ContactNumber | ✅ | — |
| ContactAddress | ✅ | — |
| OrderItems | ✅ | `{"ProductId":1,"Quantity":2}` — brackets optional |
| OrderDate | ❌ | Defaults to now |
| AcceptTerms | ❌ | Defaults to false |
| CustomerImage | ❌ | — |

**JSON body:**
```json
{
  "customerName": "Rahim Uddin",
  "contactNumber": "01711223344",
  "contactAddress": "Chattogram, Bangladesh",
  "orderItems": [
    { "productId": 1, "quantity": 2 },
    { "productId": 3, "quantity": 1 }
  ]
}
```

---

### 👥 Users *(Admin only)*

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/users` | List all users |
| `GET` | `/api/users/{id}` | Get by ID |
| `POST` | `/api/users` | Create user |
| `PUT` | `/api/users/{id}` | Update user |
| `DELETE` | `/api/users/{id}` | Delete user |

**Create body:**
```json
{
  "userName": "staff1",
  "password": "Staff@123",
  "userRole": "User",
  "isActive": true
}
```

---

## 🧪 Recommended Test Order

```
1. POST /api/auth/login          → copy token
2. POST /api/productcategories   → note CategoryId
3. POST /api/products            → note ProductId
4. POST /api/orders/json         → place order using ProductId
5. GET  /api/orders              → verify order created
6. PUT  /api/orders/json/{id}    → update the order
7. DELETE /api/orders/{id}       → delete the order
```

---

## 🔒 Security

| Concern | Implementation |
|---|---|
| Passwords | BCrypt hashed (cost factor 11) — never stored plain |
| Tokens | HMAC SHA-256 signed JWT, 1-hour expiry |
| Authorization | Role-based (`Admin` / `User`) per endpoint |
| CORS | Restricted to `AllowedOrigins` in config |
| FK Constraint Errors | Pre-checked with friendly 400 responses |
| Cascade Deletes | Explicitly configured — no accidental data loss |

---

## 👨‍💻 Author

**Moin Uddin**  

---

<div align="center">
<sub>Built with ASP.NET Core 8 · Entity Framework Core · SQL Server · JWT · BCrypt</sub>
</div>
