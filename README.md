# Todo CQRS CURD API

A modern, robust, and clean C# ASP.NET Core Web API demonstrating the implementation of **Clean Architecture**, **CQRS (Command Query Responsibility Segregation)** pattern using **MediatR**, and **Global Exception Handling** with custom exceptions.

---

## 🏗️ Clean Architecture

The solution is divided into four distinct layers following Clean Architecture principles to enforce separation of concerns, testability, and independence from external frameworks/databases.

```mermaid
graph TD
    API[Presentation / API] --> Application
    API --> Infrastructure
    Infrastructure --> Application
    Application --> Domain
```

### 1. Domain (Core Layer)
- Contains enterprise-level domain models, entities, and business rules.
- **No external dependencies** (does not depend on EF Core or other libraries).
- Key components: `Todo` entity.

### 2. Application (Core Layer)
- Defines the business use cases, DTOs, interfaces, and validation logic.
- Implements the CQRS pattern with commands, queries, and handlers.
- Contains MediatR pipeline behaviors (e.g., Validation Behavior).
- Defines the `IAppDbContext` interface to abstract database operations.
- Key components: `Commands`, `Queries`, `ValidationBehavior`, `NotFoundException`.

### 3. Infrastructure (External Layer)
- Implements the interfaces defined in the Application layer.
- Handles data persistence, database migrations, and external integrations.
- Configured with Entity Framework Core and SQL Server.
- Key components: `AppDbContext`, EF Configurations, and Database Migrations.

### 4. Presentation (API Layer)
- The entry point of the application (ASP.NET Core Web API).
- Defines controllers, routes, and coordinates requests using MediatR.
- Configured with Global Exception Handling to return standardized Problem Details response formats.
- Key components: `TodosController`, `GlobalExceptionHandler`, `Program.cs`.

---

## ⚡ CQRS & MediatR Pattern

The application splits read and write operations to optimize performance, maintainability, and scalability.

* **Commands (Write operations)**:
  - `CreateTodoCommand` / `CreateTodoCommandHandler`
  - `UpdateTodoCommand` / `UpdateTodoCommandHandler`
  - `DeleteTodoCommand` / `DeleteTodoCommandHandler`
* **Queries (Read operations)**:
  - `GetTodoQuery` / `GetTodoHandler` (Fetch all todos)
  - `GetTodoQueryById` / `GetTodoHandlerById` (Fetch single todo)

### Pipeline Behaviors
We use **MediatR Pipeline Behaviors** to automatically execute cross-cutting concerns:
- **Validation Pipeline**: FluentValidation checks incoming requests against predefined rules (e.g., `CreateTodoCommandValidator`) before they reach the handlers. If validation fails, it throws a `ValidationException`.

---

## 🛡️ Exception Handling & Custom Exceptions

Rather than using traditional try-catch blocks everywhere, this project utilizes a centralized global error-handling mechanism.

### Custom Exception
- **`NotFoundException`**: Thrown in application handlers when a requested resource (e.g., a Todo entity) does not exist in the database.

### Global Exception Handler
We register a custom `IExceptionHandler` in the Presentation layer:
- **`GlobalExceptionHandler`**: Intercepts unhandled exceptions across the application and outputs standard **RFC 7807 Problem Details** JSON.
  - Returns `400 Bad Request` for validation failures.
  - Returns `404 Not Found` for `NotFoundException`.
  - Returns `500 Internal Server Error` for all other unhandled server errors.

---

## 🚀 Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server (LocalDB or Express)

### Database Configuration
1. Open the [appsettings.json](API/appsettings.json) file.
2. Update the connection string under `ConnectionStrings:DefaultConnection` to match your SQL Server instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=YOUR_SERVER_NAME;Integrated Security=True;..."
   }
   ```

### Running the Migrations
To create and configure your database schema, run:
```bash
# Using Dotnet CLI
dotnet ef database update --project Infrastructure --startup-project API
```

### Run the API
```bash
dotnet run --project API
```
