# Implementation results
All three csproj files now target net11.0. Updated direct dependencies and raised transitive floors per project, including Microsoft.Bcl.Cryptography 11.0.1 for NU1903 via AutoMapper 17 → IdentityModel. Removed unused EF InMemory, replaced xunit 2 with xunit.v3.mtp-off for VSTest after the default MTP runner failed. Added three discount cases to DiscountServiceTests.cs. OpenAPI regenerated without editing obj.

Restore clean. CLI warnings-as-errors and Visual Studio builds succeeded; 0 warnings/errors. Solution tests 3 passed, 0 skipped/failed (baseline 0). NuGet including transitives: no vulnerabilities or deprecated packages. Only outdated paths:
- BenchmarkSuite1 → BenchmarkDotNet 0.15.8 → Perfolizer [0.6.1], excludes 0.7.5.
- Same path → Pragmastat 10.0.6; versions 11 through 14.0.1 failed startup (MeasurementUnit constructor missing). 10.0.6 reached validation.

BenchmarkSuite1/Program.cs uses in-process emit because external SDK validation throws NotRecognized. Debug startup reached the optimization guard, no timings collected. In-process runs lack process isolation; use Release for measurements.

## Behavioral API review
No custom exception handler trigger. Development OpenAPI GET /orders operation verified. Production GET /orders against intentionally empty isolated SQLite returned 500 application/problem+json as expected. No production data accessed.

Review: passed quality and integrity checks. Five scoped files, real resolved packages, no stubs, skipped tests or suppressed warnings. Benchmark isolation limitation noted above.
