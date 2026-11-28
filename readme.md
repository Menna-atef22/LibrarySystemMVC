# LibrarySystemMVC

A library management web app built with **ASP.NET Core MVC (.NET 10)** and **Entity Framework Core**, following a 3-tier architecture with the Repository, Unit of Work and Service patterns.

## Architecture

| Project | Responsibility |
|---|---|
| `LibrarySystemMVC.DAL` | Entities, `ApplicationDbContext` (Identity + EF Core), Fluent API configuration |
| `LibrarySystemMVC.BLL` | Generic repository, specific repositories, `UnitOfWork`, services, `Result<T>`, `PaginatedList<T>` |
| `LibrarySystemMVC.PL` | MVC controllers, Razor views, DI setup, error pages, static assets |

## Entities and relationships

```mermaid
erDiagram
    Author ||--o{ Book : writes
    Book ||--o{ Loan : "is borrowed in"
    Borrower ||--o{ Loan : makes
    Author { int Id string Name datetime BirthDate }
    Book { int Id string Title string ISBN int AuthorId }
    Borrower { int Id string Name datetime MembershipDate }
    Loan { int BookId int BorrowerId datetime LoanDate datetime ReturnDate }
```

- **One-to-Many:** `Author` to `Book`. Deleting an author who still has books is restricted.
- **Many-to-Many:** `Book` to `Borrower` through `Loan`, with composite key (`BookId`, `BorrowerId`).

## Features

- Authors management: list with pagination, details, create, edit, delete
- `Result<T>` pattern for service responses
- Custom 404 and 500 pages
- Client and server side validation
- Bootstrap 5 UI

## Project structure

```
LibrarySystemMVC.slnx
LibrarySystemMVC.DAL/   Models, Data (DbContext, Migrations)
LibrarySystemMVC.BLL/   Interfaces, Implementations, Services, Models
LibrarySystemMVC.PL/    Controllers, Views, Extensions, wwwroot
```

## Getting started

**Requirements:** .NET 10 SDK, SQL Server (or LocalDB), `dotnet-ef` tool.

1. Clone the repo.
2. Check the connection string in `LibrarySystemMVC.PL/appsettings.json`:
   ```json
   "DefaultConnection": "Server=.;Database=LibrarySystemMVCDb; Trusted_Connection=true; TrustServerCertificate=true;"
   ```
3. Create the database:
   ```bash
   dotnet ef migrations add InitialCreate -p LibrarySystemMVC.DAL -s LibrarySystemMVC.PL -o Data/Migrations
   dotnet ef database update -p LibrarySystemMVC.DAL -s LibrarySystemMVC.PL
   ```
4. Run the app:
   ```bash
   dotnet run --project LibrarySystemMVC.PL
   ```

## Roadmap

- CRUD screens for Books and Borrowers
- Loan checkout and return flow
- Authentication with ASP.NET Core Identity (`ApplicationUser` is already in place)
