# Copilot Instructions

## Project Conventions
- This is an ASP.NET Core Minimal API project using .NET 11
- Use file-scoped namespaces in all C# files
- Use the repository pattern for data access
- Never call DbContext directly from handlers — always go through a repository
- Use AutoMapper for mapping between entities and DTOs
- Follow the existing handler pattern: static handler classes with static async methods
- Handler methods accept dependencies via method injection (not constructor injection)
- Register all services in Program.cs using dependency injection
- Use typed results (e.g., Results<NotFound, Ok<T>>) as return types for handler methods
- Endpoints are registered in EndpointRouteBuilderExtensions using MapGroup and Map* methods
- Use EF Core with SQLite as the database provider
- Use ProblemDetails for error responses
- Use the built-in .NET 11 OpenAPI support (AddOpenApi / MapOpenApi) — do not use Swashbuckle
- When creating an HTTP file in a Visual Studio solution, ensure it appears as a Solution Item rather than only creating it on disk. Register HTTP files under Solution Items using solution folder type {2150E333-8FDC-42A3-9474-1A3956D46DE8} and verify the saved solution entry.

## Naming Conventions
- Repository interfaces: IEntityNameRepository (e.g., IOrderRepository)
- Repository implementations: EntityNameRepository (e.g., OrderRepository)
- DTOs: EntityNameDto for read, EntityNameForCreationDto for create
- Handler classes: EntityNameHandlers (e.g., OrdersHandlers)
- Service interfaces: IServiceName (e.g., IDiscountService)
- Service implementations: ServiceName (e.g., DiscountService)
- AutoMapper profiles: EntityNameProfile (e.g., OrderProfile)
- Extension methods for endpoint registration: Register{EntityName}Endpoints
- When adding a repository implementation and interface, immediately register the repository in Program.cs with AddScoped in the same change unless explicitly instructed otherwise
