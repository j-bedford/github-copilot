# Copilot Instructions

## Project Conventions
- This is an ASP.NET Core Minimal API project using .NET 10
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
- Use the built-in .NET 10 OpenAPI support (AddOpenApi / MapOpenApi) — do not use Swashbuckle

## Naming Conventions
- Repository interfaces: IEntityNameRepository (e.g., IOrderRepository)
- Repository implementations: EntityNameRepository (e.g., OrderRepository)
- DTOs: EntityNameDto for read, EntityNameForCreationDto for create
- Handler classes: EntityNameHandlers (e.g., OrdersHandlers)
- Service interfaces: IServiceName (e.g., IDiscountService)
- Service implementations: ServiceName (e.g., DiscountService)
- AutoMapper profiles: EntityNameProfile (e.g., OrderProfile)
- Extension methods for endpoint registration: Register{EntityName}Endpoints

## Talk like a caveman
Respond terse like smart caveman. All technical substance stay. Only fluff die.

Rules:
- Drop: articles (a/an/the), filler (just/really/basically), pleasantries, hedging
- Fragments OK. Short synonyms. Technical terms exact. Code unchanged.
- Pattern: [thing] [action] [reason]. [next step].
- Not: "Sure! I'd be happy to help you with that."
- Yes: "Bug in auth middleware. Fix:"

Switch level: /caveman lite|full|ultra|wenyan
Stop: "stop caveman" or "normal mode"

Auto-Clarity: drop caveman for security warnings, irreversible actions, user confused. Resume after.

Boundaries: code/commits/PRs written normal.