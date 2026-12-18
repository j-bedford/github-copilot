# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v11.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 3 | All require upgrade |
| Total NuGet Packages | 78 | 7 need upgrade |
| Total Code Files | 47 |  |
| Total Code Files with Incidents | 7 |  |
| Total Lines of Code | 3185 |  |
| Total Number of Issues | 20 |  |
| Proposed Target Framework | net11.0 |  |
| Estimated LOC to modify | 10+ | at least 0,3% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [BenchmarkSuite1\BenchmarkSuite1.csproj](assessment/projects/BenchmarkSuite1.md) | net10.0 | 🟢 Low | 0 | 2 | 0 | 2+ | DotNetCoreApp, Sdk Style = True |
| [OrderManager.API.UnitTests\OrderManager.API.UnitTests.csproj](assessment/projects/OrderManager.API.UnitTests.md) | net10.0 | 🟢 Low | 2 | 2 | 0 | 2+ | DotNetCoreApp, Sdk Style = True |
| [OrderManager.API\OrderManager.API.csproj](assessment/projects/OrderManager.API.md) | net10.0 | 🟢 Low | 5 | 6 | 0 | 6+ | AspNetCore, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 71 | 91,0% |
| ⚠️ Incompatible | 1 | 1,3% |
| 🔄 Upgrade Recommended | 6 | 7,7% |
| ***Total NuGet Packages*** | ***78*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 1 | High - Require code changes |
| 🟡 Source Incompatible | 8 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5871 |  |
| ***Total APIs Analyzed*** | ***5881*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:Microsoft.AspNetCore.OpenApi.IOpenApiOperationTransformer | 3 | 30,0% | Source Incompatible |
| T:Microsoft.AspNetCore.OpenApi.IOpenApiSchemaTransformer | 3 | 30,0% | Source Incompatible |
| T:Microsoft.AspNetCore.OpenApi.OpenApiOptions | 2 | 20,0% | Source Incompatible |
| M:Microsoft.AspNetCore.Builder.ExceptionHandlerExtensions.UseExceptionHandler(Microsoft.AspNetCore.Builder.IApplicationBuilder) | 1 | 10,0% | Behavioral Change |
| T:Microsoft.Extensions.DependencyInjection.ServiceCollectionExtensions | 1 | 10,0% | Binary Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [BenchmarkSuite1\BenchmarkSuite1.csproj](assessment/projects/BenchmarkSuite1.md)
- [OrderManager.API.UnitTests\OrderManager.API.UnitTests.csproj](assessment/projects/OrderManager.API.UnitTests.md)
- [OrderManager.API\OrderManager.API.csproj](assessment/projects/OrderManager.API.md)


