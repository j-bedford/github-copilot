# 02.01-test-dependencies: Verify xUnit replacement and provider removal

# Test dependency research
NuGet lists xunit.v3 4.0.4 stable. https://xunit.net/docs/getting-started/v3/migration requires Exe. Preserve VSTest adapter, SDK and coverage; no built-in equivalent for xUnit discovery.
Only the test csproj mentions EF InMemory; no consumers. SQLite is already provided by the API. Remove the unused provider rather than upgrade it.
Confirm migration and discovery requirements and whether EF InMemory has consumers.

**Done when**: Package decisions documented against guidance and local usage.
