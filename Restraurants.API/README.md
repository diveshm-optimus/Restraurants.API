# Restraurants Application

## Overview
A layered .NET 8 solution for managing restaurants and their dishes. Demonstrates clean separation of concerns:
- API (presentation / HTTP endpoints)
- Application (use cases, business services – currently minimal)
- Domain (entities & value objects)
- Persistence (EF Core DbContext, migrations, seeding)
- Infrastructure (cross‑cutting concerns – placeholder)

## Project Structure
- Restraurants.Domain
  - Entities: Restraurant, Dish, Address (owned type)
- Restraurants.Persistence
  - `RestraurantDBContext` (EF Core)
  - Migrations folder
  - Seedings (interfaces + implementation)
  - Extensions (`AddPersistence` DI registration)
- Restraurants.API
  - `Program.cs` bootstraps services and runs seeding at startup

## Domain Model
Restraurant
- Id, Name, Category
- Address (owned type: Street, City, PostalCode, Country)
- Dishes (collection)

Dish
- Id, Name, Description, Price, RestraurantId (FK)

Address (owned)
- No separate key, owned by Restraurant.

## Persistence Layer
`RestraurantDBContext` configures:
- Owned type: Address via `OwnsOne`
- One-to-many: Restraurant -> Dishes (cascade delete)
Registered via `ServiceClassExtensions.AddPersistence` which:
1. Reads connection string `RestraurantDB`
2. Adds DbContext with SQL Server provider
3. Registers seeder service

## Seeding
`IRestraurantSeeder` / `RestraurantSeeder` populate initial restaurants/dishes if database empty. Invoked in `Program.cs` after building the app using a service scope.

## Configuration
`appsettings.json` must contain:
```
"ConnectionStrings": {
  "RestraurantDB": "Server=YOUR_SERVER;Database=RestraurantDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
Adjust server & database names to your environment.

## Migrations
Generate a new migration:
```
dotnet ef migrations add <migration-name> -p Restraurants.Persistence -s Restraurants.API
```
Update database:
```
dotnet ef database update -p Restraurants.Persistence -s Restraurants.API
```
Ensure the EF Core tools are installed:
```
dotnet tool install --global dotnet-ef
```

## Running
1. Set correct connection string.
2. `dotnet restore`
3. Apply migrations (if not applied).
4. `dotnet run --project Restraurants.API`
Seeding runs automatically on first start.

## Dependency Injection Highlights
- `AddPersistence` encapsulates DbContext + seeding registrations.
- Seeding executed manually after `app.Build()` using a created scope.

## Future Enhancements
- Add repositories or CQRS in Application layer
- Add DTOs & mapping (e.g., Mapster / AutoMapper)
- Add validation (FluentValidation)
- Implement auth (Identity / JWT)
- Add integration tests (WebApplicationFactory)

## Troubleshooting
- If `AddDbContext` not recognized: ensure EF Core packages referenced in API project and Persistence project is added as a project reference.
- If seeding not executed: confirm seeder registered and awaited in `Program.cs`.

## Notes
Keep DbSets public for external queries. Avoid hard-coded connection strings inside `OnConfiguring` when using DI.

## Extra Notes
-Interfaces of Repositories should be in the application layer since data access logic should not be known to the domain layer.
