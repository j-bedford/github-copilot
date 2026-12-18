# BenchmarkSuite1\BenchmarkSuite1.csproj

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
- **Lines of Code**: 242
- **Estimated LOC to modify**: 2+ (at least 0,8% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Projects\GC\j-bedford\github-copilot\section-10\start\OrderManager\OrderManager.API\OrderManager.API.csproj](../projects/OrderManager.API.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["BenchmarkSuite1.csproj"]
        MAIN["<b>📦&nbsp;BenchmarkSuite1.csproj</b><br/><small>net10.0</small>"]
        click MAIN "../projects/BenchmarkSuite1.md"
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
| ✅ Compatible | 1068 |  |
| ***Total APIs Analyzed*** | ***1070*** |  |

