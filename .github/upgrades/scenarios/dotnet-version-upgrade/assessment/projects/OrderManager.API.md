# OrderManager.API\OrderManager.API.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 0
- **Dependants**: 2
- **Number of Files**: 45
- **Number of Files with Incidents**: 3
- **Lines of Code**: 2932
- **Estimated LOC to modify**: 6+ (at least 0,2% of the project)

## Related Projects

**Depended on by (2)** — projects that reference this one:

- [C:\Projects\GC\j-bedford\github-copilot\section-10\start\OrderManager\BenchmarkSuite1\BenchmarkSuite1.csproj](../projects/BenchmarkSuite1.md)
- [C:\Projects\GC\j-bedford\github-copilot\section-10\start\OrderManager\OrderManager.API.UnitTests\OrderManager.API.UnitTests.csproj](../projects/OrderManager.API.UnitTests.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P2["<b>📦&nbsp;BenchmarkSuite1.csproj</b><br/><small>net10.0</small>"]
        P3["<b>📦&nbsp;OrderManager.API.UnitTests.csproj</b><br/><small>net10.0</small>"]
        click P2 "../projects/BenchmarkSuite1.md"
        click P3 "../projects/OrderManager.API.UnitTests.md"
    end
    subgraph current["OrderManager.API.csproj"]
        MAIN["<b>📦&nbsp;OrderManager.API.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/OrderManager.API.md"
    end
    P2 --> MAIN
    P3 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 1 | High - Require code changes |
| 🟡 Source Incompatible | 4 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 4120 |  |
| ***Total APIs Analyzed*** | ***4126*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| AutoMapper | 16.1.1 | 17.0.0 | 🔵 Optional | NuGet package contains security vulnerability |
| Microsoft.AspNetCore.OpenApi | 10.0.5 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Design | 10.0.5 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.5 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Tools | 10.0.5 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

