# Varibill Product Catalog Management Portal

A full-stack, enterprise-grade Product Catalog Management system built for the Varibill technical assessment. This application enables administrators to define product categories (Product Types) and manage billing catalog products with automatic pricing validation and category stats.

* **Live Cloud Deployment URL**: [https://varibillapp-alecander-cmamaqehe2dxbkdu.southafricanorth-01.azurewebsites.net/](https://varibillapp-alecander-cmamaqehe2dxbkdu.southafricanorth-01.azurewebsites.net/)
* **Live API Swagger Documentation**: [https://varibillapp-alecander-cmamaqehe2dxbkdu.southafricanorth-01.azurewebsites.net/swagger/index.html](https://varibillapp-alecander-cmamaqehe2dxbkdu.southafricanorth-01.azurewebsites.net/swagger/index.html)

---

## 🏗️ Architecture & Technology Stack

The application is structured as a single, cohesive Visual Studio Solution containing three cleanly separated projects:

1. **Database Tier (`varibill.sqlproj`)**:
   * A declarative **SQL Server Database Project** that tracks database schemas as code.
   * Features strict relational rules, including Primary Keys, Foreign Keys, Referential Integrity, and domain-level Constraints.
   * Target Platform: **Microsoft Azure SQL Database**.

2. **Backend & Frontend Host (`VaribillApp.API`)**:
   * **API**: Built using **ASP.NET Core Web API** and **Entity Framework Core**.
   * **Data Access**: Scaffolded database models (Database-First reverse engineering) using EF Core.
   * **Frontend UI**: A premium, responsive Single Page Application (SPA) dashboard styled with modern HTML5, CSS3, and JavaScript, hosted inside `wwwroot` and served natively by the API.

3. **Testing Tier (`VaribillApp.Tests`)**:
   * An **xUnit Test Project** verifying business rules and API endpoints.
   * **Unit Tests**: Employs **Moq** to mock the `VaribillDbContext` and mock query responses.
   * **Integration Tests**: Employs `WebApplicationFactory` to spin up an in-memory test server and verify complete HTTP CRUD operations using an EF Core `UseInMemoryDatabase` provider.

---

## 🗄️ Database Design

The database consists of two tables designed using standard relational normalization principles:

### `ProductType` (Categories)
* `Id` (`INT IDENTITY(1,1)`): Primary Key.
* `Name` (`NVARCHAR(100)`): Unique, non-nullable category name.
* `Description` (`NVARCHAR(500)`): Nullable category description.

### `Product`
* `Id` (`INT IDENTITY(1,1)`): Primary Key.
* `ProductTypeId` (`INT`): Foreign Key referencing `ProductType(Id)` with `ON DELETE NO ACTION` referential integrity.
* `Name` (`NVARCHAR(150)`): Non-nullable product name.
* `Price` (`DECIMAL(18,2)`): Non-nullable pricing decimal. Enforced with a `CHECK (Price >= 0.00)` domain constraint to prevent negative pricing.
* `Description` (`NVARCHAR(1000)`): Nullable product description.

---

## 🚀 Getting Started (Local Run)

### Prerequisites
* **Visual Studio 2022** with the following workloads:
  * *ASP.NET and web development*
  * *Data storage and processing* (SQL Server Express LocalDB)
* **SQL Server Management Studio (SSMS)** (optional, for DB verification)

### Setup & Run
1. **Clone the repository** and open the solution `VaribillAssesment.slnx` (or `VaribillAssesment.sln`) in Visual Studio 2022.
2. **Deploy the Database**:
   * Right-click the `varibill` database project and click **Build**.
   * Right-click the project and click **Publish...**
   * Target connection: `(localdb)\MSSQLLocalDB` (Windows Authentication).
   * Database Name: `VaribillLocalDb`.
   * Click **Publish**.
3. **Configure the Web API**:
   * Ensure `appsettings.json` in `VaribillApp.API` has the connection string pointing to your local database:
     `"Server=(localdb)\\mssqllocaldb;Database=VaribillLocalDb;Trusted_Connection=True;TrustServerCertificate=True;"`
4. **Run the Application**:
   * Right-click the `VaribillApp.API` project and click **Set as Startup Project**.
   * Press **F5** to run the app.
   * Access the dashboard at `https://localhost:<port>/` (or `/index.html`).
   * Access Swagger documentation at `https://localhost:<port>/swagger/index.html`.

---

## 🧪 Running the Test Suite

All unit and integration tests can be run directly inside Visual Studio or via the CLI.

### Via Visual Studio
1. Open the **Test Explorer** (Test $\rightarrow$ Test Explorer).
2. Click **Run All Tests** (double play icon).

### Via .NET CLI
Run the following command in your terminal from the solution directory:
```bash
dotnet test
```

---

## 💎 Bonus Implementation Details

### 1. EF Core Eager Loading Optimization
To prevent SQL N+1 query performance issues, the API controller utilizes **Eager Loading** via EF Core `.Include()` to fetch the related `ProductType` entity details in a single query:
```csharp
[HttpGet]
public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
{
    return await _context.Products
        .Include(p => p.ProductType)
        .ToListAsync();
}
```
