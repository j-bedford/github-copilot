# 02.02-net11: Retarget, update and validate OrderManager

# Upgrade OrderManager
BenchmarkSuite1/Program.cs runtime check: BenchmarkDotNet 0.15.8's SDK validator throws GetRuntimeVersion(NotRecognized) on .NET 11. Use the supported in-process emit toolchain for this host instead of mislabeling the runtime. Keep the existing benchmark and diagnoser. Perfolizer requires Pragmastat <=10.0.6 in compatibility probes. Use xunit.v3.mtp-off for VSTest and pin Microsoft.Bcl.Cryptography 11.0.1 for NU1903.
## Scope Inventory
Parent project queries and imports verified: OrderManager.API (12 findings) has local TargetFramework, EF/OpenAPI 11.0.1 and AutoMapper 17.0.0 targets. BenchmarkSuite1 (3) uses plural TargetFrameworks; preserve it and upgrade both diagnoser and runner. UnitTests (5) uses singular; move to executable xunit.v3 4.0.4 and drop unused InMemory per 02.01. No stubs. DiscountServiceTests is empty; exercise real percentage logic without database I/O.

## Behavioral API review
See parent review of https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0. No custom TryHandleAsync handler; preserve AddProblemDetails. Regenerate all eight OpenAPI findings and check DI registration at runtime.
Apply the parent inventory and test dependency decisions atomically to all projects.

**Done when**: All net11.0 builds are clean, tests run, resolved graph audited and constraints recorded per parent.
