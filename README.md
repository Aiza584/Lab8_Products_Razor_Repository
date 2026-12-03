# Lab 8 — ASP.NET Core Razor Pages CRUD with Repository Pattern & Image Upload

Implemented per the Lab 8 tutorial (`https://youtu.be/Mzmxhs-Ud7Q`).

## Features
- `ProductRepository`: Async ADO.NET CRUD (`GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`) with `Microsoft.Data.SqlClient`
- `ProductImageService`: Image validation (`.jpg`, `.jpeg`, `.png`, `.webp`, `<= 5 MB`), GUID upload to `wwwroot/images/products/`, and path-traversal-guarded deletion
- Razor Pages: `/Products/Index`, `/Products/Details/{id}`, `/Products/Create`, `/Products/Edit/{id}`, `/Products/Delete/{id}`
- Schema fix: `status` column is `VARCHAR(50)` so `"Available"` and `"Not-Available"` store cleanly without truncation

## Database Setup
Run `setup_db.sql` against `(LocalDB)\MSSQLLocalDB` to create `PMS_Lab8_Db` and `dbo.products`.

## Running
```powershell
dotnet restore
dotnet run
```
