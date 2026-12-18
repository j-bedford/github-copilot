# OrderManager.API.UnitTests\OrderManager.API.UnitTests.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net10.0
- **Proposed Target Framework:** net11.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 3
- **Number of Files with Incidents**: 2
- **Lines of Code**: 11
- **Estimated LOC to modify**: 2+ (at least 18,2% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Projects\GC\j-bedford\github-copilot\section-10\start\OrderManager\OrderManager.API\OrderManager.API.csproj](../projects/OrderManager.API.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["OrderManager.API.UnitTests.csproj"]
        MAIN["<b>📦&nbsp;OrderManager.API.UnitTests.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/OrderManager.API.UnitTests.md"
    end
    subgraph downstream["Dependencies (1)"]
        P1["<b>📦&nbsp;OrderManager.API.csproj</b><br/><small>net10.0</small>"]
        click P1 "../projects/OrderManager.API.md"
    end
    MAIN --> P1

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 2 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 683 |  |
| ***Total APIs Analyzed*** | ***685*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.EntityFrameworkCore.InMemory | 10.0.5 | 11.0.1 | 🟡 Potential | NuGet package upgrade is recommended |
| xunit | 2.9.3 | — | 🔵 Optional | NuGet package is deprecated |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

