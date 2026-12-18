# .NET Version Upgrade
## Preferences
- **Flow Mode**: Automatic
- **Execution**: Continue through validation and commit, resolve all errors and warnings, and stop only for blockers requiring user input.
- **Scope**: solution section-10/start/OrderManager/OrderManager.sln, all projects
- **Target Framework**: net11.0
- **Packages**: Scan and update all direct and transitive NuGet packages to latest stable compatible versions. Remove verified unnecessary references. Report constraints and validate resolved graph, build and tests.
## Source Control
- **Source Branch**: feature/mychanges-during-course
- **Working Branch**: upgrade-dotnet-11
- **Commit Strategy**: Single Commit at End
- **Branch Sync**: Auto (Merge)

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Package Management: Per-Project (defer CPM to post-migration)

### Compatibility
- Unsupported Packages: Resolve Inline (1 incompatible package)
- Unsupported API Handling: Fix Inline

## Strategy
**Selected**: All-at-Once
**Rationale**: Both consumers reference the API directly and all three projects target net10.0.

### Execution Constraints
- Verify SDK selection before retargeting.
- Retarget all three projects together and update dependencies before restore.
- Resolve compatibility issues inline and validate the entire solution without warnings.
- Run existing tests and check the resolved package graph before the single final commit.

## Build Tool Decisions
- OrderManager.API, BenchmarkSuite1, OrderManager.API.UnitTests: Visual Studio build or dotnet build (SDK-style, modern .NET).
