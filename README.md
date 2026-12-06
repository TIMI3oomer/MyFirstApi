# 🏢 MyFirstApi — Departments & Employees

My first **ASP.NET Core Web API**: a clean REST service for departments and their employees, built with **Entity Framework Core** and **SQL Server**, with Swagger docs out of the box.

![.NET](https://img.shields.io/badge/.NET_10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?logo=swagger&logoColor=black)

## ✨ Features

- CRUD endpoints for **Departments** and **Employees**
- One-to-many relationship (a department has many employees)
- DTOs so the API never exposes EF entities directly
- EF Core code-first **migrations**
- Swagger UI in development

## 🔌 Endpoints

| Method | Route                   | Description            |
|--------|-------------------------|------------------------|
| GET    | `/api/Department`       | List departments       |
| GET    | `/api/Department/{id}`  | Get one department     |
| POST   | `/api/Department`       | Create a department    |
| PUT    | `/api/Department/{id}`  | Update a department    |
| DELETE | `/api/Department/{id}`  | Delete a department    |
| GET    | `/api/Employee`         | List employees (with department name) |
| GET    | `/api/Employee/{id}`    | Get one employee       |
| POST   | `/api/Employee`         | Create an employee     |
| PUT    | `/api/Employee/{id}`    | Update an employee     |
| DELETE | `/api/Employee/{id}`    | Delete an employee     |

## 🚀 Run it locally

**Requirements:** .NET 10 SDK, SQL Server LocalDB (ships with Visual Studio).

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef database update                # creates MyFirstApiDb
dotnet run
```

Then open `https://localhost:<port>/swagger`.

The connection string lives in `appsettings.json` → `ConnectionStrings:DefaultConnection`.

## 🗂️ Structure

```
Controllers/   DepartmentsController, EmployeesController
DTOs/          request/response shapes
Models/        Department, Employee (EF entities)
Data/          AppDbContext
Migrations/    EF Core migrations
```

## 🛣️ Next steps

- [ ] Async EF queries (`ToListAsync`) and projecting in SQL instead of after `ToList()`
- [ ] Validation + `ProblemDetails` error responses
- [ ] Pagination on list endpoints
- [ ] Integration tests with `WebApplicationFactory`
