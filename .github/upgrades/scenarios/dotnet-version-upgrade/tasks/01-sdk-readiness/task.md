# 01-sdk-readiness: Verify the .NET 11 toolchain

Confirm that Visual Studio and the CLI can target .NET 11 for all projects. Check SDK selection from the solution directory, including any applicable global.json pin. Avoid changing SDK selection for unrelated course solutions.

**Done when**: SDK selection and MSBuild support net11.0, and any applicable SDK constraints are resolved or reported as blockers.

## Scope Inventory
OrderManager.API, OrderManager.API.UnitTests and BenchmarkSuite1 are SDK-style net10.0 projects. The SDK validator found compatible tooling and Visual Studio MSBuild; no global.json applies.
No project edits are required for SDK selection. Confirm the CLI selection and baseline build/test results before retargeting.
