# Gamer

Gamer is a suite of card and board games with a Blazor web client (built) and a Windows MAUI client (built; Android, iOS and macOS are follow-up). Design and requirements are under [docs](docs/design/README.md).

## Start the local environment (GAM-TR-003, SHELL-AC-08)

The Aspire AppHost starts the Blazor web client with service defaults (OpenTelemetry, health checks). There are no backing services.

### Prerequisites (clean machine)

1. Windows with Git.
2. .NET SDK 11.0.100 (see `global.json`). No extra workload is needed for the AppHost or the web client.
3. NuGet access to nuget.org (Aspire 17.0.1 and OpenTelemetry packages restore from there).
4. The `vc.Ifx` package. It is not on nuget.org: build it from the pinned upstream source into a local feed and point `nuget.config` (`ifx-local`) at that folder. See [the Tic-Tac-Toe slice plan](docs/plan/ttt-slice-plan.md), "Deviations".
5. Ports 5180 (web client), 15180 and 15181 (dashboard and OTLP, if you use the script) free.

The Aspire CLI and Docker are not required. The AppHost orchestrates a .NET project only.

### Steps

```powershell
git clone <repository-url> Gamer; cd Gamer
dotnet build Gamer.slnx -c Release
dotnet run --project src\hosting\vc.Gamer.Hosting.AppHost
```

Open the dashboard URL printed in the console (the login link includes a token). The `web` resource should show **Running** and healthy; open its endpoint (default `http://localhost:5180`) to play Tic-Tac-Toe. No endpoint edits are needed.

If `dotnet run` is intercepted by an installed Aspire CLI and fails to start the AppHost, run the built executable instead: `src\hosting\vc.Gamer.Hosting.AppHost\bin\Release\net11.0\vc.Gamer.Hosting.AppHost.exe` (set `ASPNETCORE_URLS=http://localhost:15180`, `ASPIRE_DASHBOARD_OTLP_ENDPOINT_URL=http://localhost:15181`, `ASPIRE_ALLOW_UNSECURED_TRANSPORT=true`, `ASPNETCORE_ENVIRONMENT=Development` first).

### Verify

```powershell
pwsh scripts\Test-AppHostStart.ps1          # starts the AppHost, checks /health and the home page, stops everything
dotnet test tests\integration\vc.Gamer.Hosting.AppHost.Tests -c Release
```

## MAUI client

The MAUI client (`src/client/desktop/vc.Gamer.Client.Maui`) targets `net11.0-windows10.0.19041.0` only (the `macos` workload is not installed; Android, iOS and macOS are follow-up). It composes Managers and Engines in-process through `vc.Gamer.Hosting.Composition`, so it needs no endpoint or AppHost. Windows is required.

```powershell
dotnet run --project src\client\desktop\vc.Gamer.Client.Maui -f net11.0-windows10.0.19041.0
# or run the built executable
src\client\desktop\vc.Gamer.Client.Maui\bin\Release\net11.0-windows10.0.19041.0\win-x64\vc.Gamer.Client.Maui.exe
```

See [the MAUI plan](docs/plan/maui-plan.md).

## Build and test

```powershell
dotnet build Gamer.slnx -c Release
dotnet test Gamer.slnx -c Release
```

## Solution layout

Components sit in capability folders: `src\component\<type>\<capability>\<project>` (types: access, engine, manager, util), each capability with a `.Contract` and a `.Service` project.

```text
src\component\access\catalog        Access.Catalog
src\component\access\gamestate      Access.GameState
src\component\engine\boardgames     Engine.BoardGames (Tic-Tac-Toe, Checkers, Chess)
src\component\engine\cardgames      Engine.CardGames (Solitaire, Gin Rummy, Five-Card Stud)
src\component\manager\catalog       Manager.Catalog
src\component\manager\gamesession   Manager.GameSession (one Manager for every game)
src\component\util\randomness       Util.Randomness
```

`Manager.GameSession` finds a game in the catalog and picks its rule engine from the catalog's `engine` family. Adding a game means adding its rules to a family, a catalog entry and an engine registration in `GamerModule`. See [ADR-038](docs/design/decisions.md) and [the refactor plan](docs/plan/gamesession-refactor-plan.md).
