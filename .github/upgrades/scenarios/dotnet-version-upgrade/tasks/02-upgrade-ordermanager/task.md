# 02-upgrade-ordermanager: Upgrade all projects and dependencies together

## Scope Inventory
All three SDK projects define net10.0 and versions locally. No stubs. Upgrade together; both consumers directly reference OrderManager.API. Eight source findings point into generated OpenAPI XML comment files (4 API, 2 per consumer); regenerate via OpenAPI 11.0.1 rather than edit obj.
- API (12 findings): align EF Design, Tools and SQLite 10.0.5 to 11.0.1, preserve migration tooling. AutoMapper 16.1.1 advisory: upgrade to 17.0.0 and check Program.cs AddAutoMapper binary compatibility.
- BenchmarkSuite1 (3): BenchmarkDotNet 0.15.8, VS diagnosers 18.13.37903.2 required by CPUUsageDiagnoser.
- UnitTests (5): no existing tests. Research replacement of deprecated xunit 2.9.3 and removal of unused EF InMemory (no UseInMemoryDatabase, suggested 11.0.1 if retained). Update runner 4.0.2, Test SDK 18.13.0, collector 10.1.1. Verify discovery with meaningful DiscountService coverage.

## Behavioral API review
[Microsoft guidance](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0) describes suppression when TryHandleAsync returns true. Program.cs uses AddProblemDetails and non-development UseExceptionHandler with no custom handler. This trigger is absent; no middleware change indicated. Verify production error response in isolation.

Retarget the API, tests and benchmarks together. Review all 78 assessed packages and the resulting graph, not just the seven flagged entries. Target the latest stable compatible versions for direct and transitive dependencies, preferring parent upgrades. Address the AutoMapper 16.1.1 advisory, replace deprecated xunit while preserving discovery, and align EF Core providers and tooling. Remove only verified redundant references, accounting for design-time, coverage, benchmark and runtime assets.

Resolve OpenAPI transformer, options and DI compatibility issues inline, preserving built-in OpenAPI, SQLite and API contracts. Review the UseExceptionHandler behavioral notice in [the assessment](assessment.md); change behavior only if impact is confirmed.

**Done when**: All three projects target net11.0, restore without conflicts, and the solution builds with zero warnings or errors. All existing tests are discovered and pass. Report removed references, audit the resolved direct and transitive graph for outdated, vulnerable and deprecated packages, and document every constrained version with its dependency path and reason. No known vulnerabilities or unresolved compatibility issues remain. Record deferred central package management (CPM) recommendation: Once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction.
