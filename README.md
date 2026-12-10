# TaskFlow

A task management API for teams. Users work in projects, projects contain tasks, and tasks have comments and labels.
Built with ASP.NET Core Web API (.NET 10), EF Core and SQL Server.

> Status: Week 1 backend complete. Planned next: JWT authentication and roles, Angular front end, Docker, CI/CD and Azure deployment.

## Features
- Projects, tasks, comments and labels (CRUD)
- Task labels with a many-to-many relationship
- Paging and filtering on the task list
- Soft delete with global query filters
- Optimistic concurrency with `rowversion` (returns 409 on conflict)
- Merge two projects in a single transaction (with a retry-safe execution strategy)
- Global exception handling with ProblemDetails
- API versioning (`/api/v1`, with a v2 example for the project list)
- Options pattern for settings (pagination limits)
- Dapper-based report endpoint
- A minimal API endpoint example next to the controllers
- Swagger / OpenAPI, Postman collection and xUnit tests

## Tech stack
ASP.NET Core Web API (.NET 10) | EF Core (code-first, Fluent API) | SQL Server | Dapper | Asp.Versioning | xUnit | Swagger / OpenAPI | Postman

## Architecture
Controllers (HTTP) -> Services (business logic) -> `AppDbContext` / EF Core -> SQL Server
- DTOs separate the API contract from the entities
- One `IEntityTypeConfiguration` class per entity (Fluent API)
- Services registered by interface and injected through dependency injection

## Project structure
```
TaskFlow.Api/
  Controllers/    HTTP endpoints
  DTOs/           request and response models
  Entities/       database entities
  Services/       business logic
  Data/           AppDbContext and Configurations/
  Migrations/
TaskFlow.Tests/   xUnit tests
postman/          Postman collection and environment
docs/             API design notes
```

## Getting started
Prerequisites: .NET 10 SDK, SQL Server (LocalDB is fine), Visual Studio or VS Code.

1. Clone the repository.
2. Check the connection string in `TaskFlow.Api/appsettings.json`.
3. Create the database: `dotnet ef database update --project TaskFlow.Api` (or `Update-Database` in the Package Manager Console).
4. Run the API: `dotnet run --project TaskFlow.Api`.
5. Open Swagger at `https://localhost:<port>/swagger`.

## API overview (v1)
| Area | Endpoints |
|---|---|
| Projects | `GET /api/v1/projects`, `GET /{id}`, `GET /summary`, `GET /{id}/details`, `POST`, `PUT /{id}`, `DELETE /{id}`, `POST /{sourceId}/merge/{targetId}` |
| Tasks | `GET /api/v1/tasks`, `GET /projects/{projectId}/tasks?page=&pageSize=&status=`, `GET /tasks/{id}`, `POST /projects/{projectId}/tasks`, `PUT /tasks/{id}`, `PATCH /tasks/{id}/status`, `PATCH /projects/{projectId}/tasks/complete`, `DELETE /tasks/{id}` |
| Labels | `POST /api/v1/tasks/{taskId}/labels`, `GET /api/v1/tasks/{taskId}/labels` |
| Comments | `GET` and `POST /api/v1/tasks/{taskId}/comments`, `PATCH /api/v1/comments/{id}/status` |
| v2 | `GET /api/v2/projects` (returns project summaries) |

Full request and response examples are in Swagger and in the Postman collection (`postman/`).

## Design decisions
- **Soft delete** for tasks and comments, using global query filters
- **Optimistic concurrency** with a `rowversion` column on tasks
- **Indexes:** composite index on `(ProjectId, Status)` for the task list
- **Validation** with DataAnnotations on DTOs; database limits are the second line of defence
- **Dapper** for read-heavy reporting; EF Core for everything else

## Testing
Run all tests with `dotnet test`. The tests use an in-memory SQLite database. SQLite has no `rowversion`, so the concurrency (409) behaviour is verified manually through the API.

## Roadmap
JWT authentication and roles | Angular front end | Docker | GitHub Actions CI/CD | Azure deployment | messaging and caching