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

## Repository
https://github.com/Aiza584/Lab8_Products_Razor_Repository

## Lab Manual
The full lab manual for Labs 6–10, with the code walkthrough, screenshots and UML diagrams, is in [docs/Labs_6_to_10_Lab_Manual.docx](docs/Labs_6_to_10_Lab_Manual.docx).

| Lab | Repository |
|---|---|
| Lab 6 | https://github.com/Aiza584/Lab6_GridView_WebForms |
| Lab 7 | https://github.com/Aiza584/Lab7_Books_RazorPages |
| Lab 8 | https://github.com/Aiza584/Lab8_Products_Razor_Repository |
| Lab 9 | https://github.com/Aiza584/Lab9_Products_MVC |
| Lab 10 | https://github.com/Aiza584/Lab10_Products_REST_API |

## UML Diagrams

### Use Case Diagram
![Use Case Diagram](docs/diagrams/lab8_usecase.png)

### Class Diagram
![Class Diagram](docs/diagrams/lab8_class.png)

### Sequence Diagram
![Sequence Diagram](docs/diagrams/lab8_sequence.png)
