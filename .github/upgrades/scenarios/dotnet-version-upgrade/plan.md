# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade `section-10/start/OrderManager/OrderManager.sln` from `net10.0` to `net11.0` and refresh the full NuGet graph.
**Scope**: 3 SDK-style projects, 3,185 lines of code: OrderManager.API, OrderManager.API.UnitTests and BenchmarkSuite1.

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: All three target .NET 10. The tests and benchmarks both depend directly on the API.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Avoid mixed framework targets across API consumers. |
| Package Management | Per-Project (defer CPM to post-migration) | Direct references differ across the three projects. |
| Unsupported Packages | Resolve Inline | The assessment flags one incompatible package. |
| Unsupported API Handling | Fix Inline | Nine source and binary findings center on OpenAPI and dependency injection. |

## Tasks

### 01-sdk-readiness: Verify the .NET 11 toolchain

Confirm that Visual Studio and the CLI can target .NET 11 for all projects. Check SDK selection from the solution directory, including any applicable global.json pin. Avoid changing SDK selection for unrelated course solutions.

**Done when**: SDK selection and MSBuild support net11.0, and any applicable SDK constraints are resolved or reported as blockers.

---

### 02-upgrade-ordermanager: Upgrade all projects and dependencies together

Retarget the API, tests and benchmarks together. Review all 78 assessed packages and the resulting graph, not just the seven flagged entries. Target the latest stable compatible versions for direct and transitive dependencies, preferring parent upgrades. Address the AutoMapper 16.1.1 advisory, replace deprecated xunit while preserving discovery, and align EF Core providers and tooling. Remove only verified redundant references, accounting for design-time, coverage, benchmark and runtime assets.

Resolve OpenAPI transformer, options and DI compatibility issues inline, preserving built-in OpenAPI, SQLite and API contracts. Review the UseExceptionHandler behavioral notice in [the assessment](assessment.md); change behavior only if impact is confirmed.

**Done when**: All three projects target net11.0, restore without conflicts, and the solution builds with zero warnings or errors. All existing tests are discovered and pass. Report removed references, audit the resolved direct and transitive graph for outdated, vulnerable and deprecated packages, and document every constrained version with its dependency path and reason. No known vulnerabilities or unresolved compatibility issues remain. Record deferred central package management (CPM) recommendation: Once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction.
