---
title: Aspire orchestration implementation plan
address: suite/plan/aspire-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, aspire, hosting, observability]
---

# Aspire orchestration implementation plan

Branch `feature/aspire` (worktree `E:\dev\wt\gamer-aspire`), cut from `main` after the Tic-Tac-Toe slice merge. Not merged, not pushed.

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified** and no host is named here. The CEO chose to proceed unqualified. No approval or evidence record was created or edited.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## Scope

Traces to GAM-TR-003, SHELL-AC-08, TTT-AC-15 (INT-09), and system-design 6.1 (Aspire AppHost row) and 8 (Q-10 observability, Aspire version record).

| Project | Role |
|---|---|
| `src/hosting/vc.Gamer.Hosting.ServiceDefaults` | OpenTelemetry (logs, metrics, traces, OTLP when configured), health checks (`/health`, `/alive`, Development only), service discovery, HTTP resilience. No business logic. |
| `src/hosting/vc.Gamer.Hosting.AppHost` | Starts the Blazor web client as resource `web` with an HTTP health check. No backing services. References the client project (build order only). |
| `src/client/web/vc.Gamer.Client.Blazor` | Calls `AddServiceDefaults` and `MapDefaultEndpoints`. Allowed by the rule that clients reference only `.Contract` or `vc.Gamer.Hosting.*`. |
| `tests/integration/vc.Gamer.Hosting.AppHost.Tests` | Builds the AppHost model, starts it, waits for `web` healthy, requests `/health` and `/`, stops. |
| `scripts/Test-AppHostStart.ps1` | The same proof from the built executable, plus a check that nothing remains running. |

Packages are under central package management in `Directory.Packages.props`.

## Technology record (system-design section 8, Aspire)

- Aspire 17.0.1 (`Aspire.Hosting.AppHost`, `Aspire.Hosting.Dotnet`, `Aspire.Hosting.Testing`), the latest stable on nuget.org. Aspire 17 deprecates `Aspire.AppHost.Sdk`; the AppHost uses `Microsoft.NET.Sdk` with package references and `AddDotnetProject` (the SDK path produced ASPIRE012 and an obsolete-API error under warnings as errors).
- OpenTelemetry 1.21.0 packages; `Microsoft.Extensions.ServiceDiscovery` and `Http.Resilience` 11.1.0. SDK 11.0.100, net11.0.
- No Aspire workload is needed. The Aspire CLI is not required.

## Findings and decisions

- `AddDotnetProject` runs a coordinated `dotnet build` that reuses MSBuild nodes holding its output pipe, so the orchestrator never saw the build finish and `web` never started. The AppHost sets `MSBUILDDISABLENODEREUSE=1` before creating the builder.
- With an Aspire CLI installed, `dotnet run` on the AppHost is intercepted and can fail (it looked for a Debug executable). The README gives the executable fallback.
- The Blazor home page renders only a marker during prerender (interactive server); the proof therefore checks `/health` and the document shell, not game content. Playing a game remains covered by the client tests.
- Dashboard "Failed to enable orchestration logging" appears when `%TEMP%` is on a volume that rejects ACL changes (here `D:\temp`); it is not fatal.

## MAUI assessment (this machine)

- SDK 11.0.100; installed workloads `android`, `ios`, `maccatalyst`, `maui-windows` and `wasm-tools`, all at the rc.2 manifest (11.0.100-rc.2). `dotnet workload list` shows no `macos` workload.
- A scratch `dotnet new maui` project restricted to `net11.0-windows10.0.19041.0` **built with 0 warnings and 0 errors**. A Windows-first MAUI client (system-design ADR for MAUI, Windows target first) can therefore be built here.
- The template's default multi-target build fails (NETSDK1147, workload `macos` missing). Only the Windows target must be used until Android, iOS and macOS are in scope; those are deferred by the design.
- Remaining blockers for MAUI are not tooling: no MAUI project exists, and its parity harness (INT-08) and launch documentation are not built. The rc.2 workloads against the stable SDK work for Windows today; update with `dotnet workload update` when the stable manifests are available, and re-check.

## Open items

- Playing a game through the AppHost in a real browser is not automated (no browser tool in the suite yet).
- Launch documentation for the MAUI target.
- Gate evidence and approvals for the planned and implementation gates are pending.
- Update the Tic-Tac-Toe slice plan open item when this branch merges.
