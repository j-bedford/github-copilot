# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;OrderManager.API.csproj</b><br/><small>net10.0</small>"]
    P2["<b>📦&nbsp;BenchmarkSuite1.csproj</b><br/><small>net10.0</small>"]
    P3["<b>📦&nbsp;OrderManager.API.UnitTests.csproj</b><br/><small>net10.0</small>"]
    P2 --> P1
    P3 --> P1
    click P1 "projects/OrderManager.API.md"
    click P2 "projects/BenchmarkSuite1.md"
    click P3 "projects/OrderManager.API.UnitTests.md"

```

