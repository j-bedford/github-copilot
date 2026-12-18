# Upgrade results
Three projects retargeted together. See [implementation details](../02.02-net11/progress-details.md) for package changes, removed EF InMemory, VSTest migration, benchmark entry point, discount tests and dependency exceptions. Build clean, 3 tests passed, no known vulnerable or deprecated packages. BenchmarkDotNet 0.15.8 pins Perfolizer 0.6.1; its Pragmastat dependency fails initialization above 10.0.6. No benchmark timings collected.

Deferred recommendation: Once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction.

## Behavioral API review
No custom TryHandleAsync trigger. Verified OpenAPI generation and production ProblemDetails response using isolated SQLite; no exception middleware changes needed.

Review: scoped diff and dependency checks passed. No suppressed diagnostics or weakened tests. Benchmark isolation changed; see implementation details.
