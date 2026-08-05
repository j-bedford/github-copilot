# Before You Start: Environment and Code Setup Guide

This guide covers everything you need to set up your development environment and
run the sample code for this course. Unlike some of my other courses, there's no
Azure infrastructure to create here: everything runs locally, and the only cloud
service involved is GitHub Copilot itself. 

## Prerequisites

### Development Tools

| Tool | Purpose | Install Link |
| --- | --- | --- |
| Visual Studio 2026 (with the ".NET desktop development" and "ASP.NET and web development" workloads) | IDE used throughout the course | [Visual Studio](https://visualstudio.microsoft.com/) |
| .NET 10 SDK | Build and run the OrderManager solution | [Download .NET](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) |
| GitHub Copilot subscription | The whole point of the course (the free tier works for following along) | [GitHub Copilot](https://github.com/features/copilot) |


> I record this course on Visual Studio 2026 Insiders. Copilot features move
> fast, so what you see on screen may differ slightly from your build. When in
> doubt, check the current docs; I link the important ones in the README.


## Sign In to GitHub Copilot

1. Open Visual Studio 2026.
2. Sign in with the GitHub account that has your Copilot subscription (the
   account badge in the top-right corner, or **File → Account Settings**).
3. Confirm the Copilot status icon in the bottom-right of the editor shows
   Copilot is active.

Section 2 of the course walks through installing, subscribing, and configuring
Copilot in detail, so don't worry if you're not fully set up yet.

## The Two Solutions

The repository contains two independent solutions:

| Solution | Path | Target Framework | Used In |
| --- | --- | --- | --- |
| AIDemoLibrary | `AIDemoLibrary/AIDemoLibrary.sln` | .NET 8 | The first few sections (learning to talk to Copilot) |
| OrderManager | `OrderManager/OrderManager.sln` | .NET 10 | The rest of the course (the full development lifecycle) |

> For each section, starter and finished codebases are provided. 

## Run the AIDemoLibrary

This is a class library with no runnable entry point; there's nothing to start.
Just open `AIDemoLibrary/AIDemoLibrary.sln`, let it restore, and build it:

```
dotnet build AIDemoLibrary/AIDemoLibrary.sln
```

You use it purely as a playground for inline completions, chat, and prompt
techniques.

## Run the OrderManager API

The OrderManager API is an ASP.NET Core Minimal API backed by a local **SQLite**
database (`OrderManager.db`). No SQL Server, no connection strings to configure.

### 1. Restore and build

```
dotnet restore OrderManager/OrderManager.sln
dotnet build OrderManager/OrderManager.sln
```

### 2. Create the SQLite database

The database is created and seeded through EF Core. From the Package Manager
Console (default project: `OrderManager.API`):

```
Add-Migration InitialMigration
Update-Database
```

Or, from a terminal in the `OrderManager/OrderManager.API` directory:

```
dotnet ef migrations add InitialMigration
dotnet ef database update
```

This creates `OrderManager.db` next to the API project and seeds it with demo
data (customers, orders, order lines, products, and vendors).

> Don't have the EF Core tools installed? Run `dotnet tool install --global dotnet-ef`.

### 3. Run it

```
dotnet run --project OrderManager/OrderManager.API
```

Then open the OpenAPI endpoint shown in the console output to explore the API.
In Visual Studio, you can also just press F5.


Ready to go, I hope you'll enjoy the course! 🚀
