---
title: MAUI client implementation plan
address: suite/plan/maui-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-13
tags: [gamer, plan, maui, client, parity]
---

# MAUI client implementation plan

Branch `feature/maui` (worktree `E:\dev\wt\gamer-maui`), cut from `main`. Not merged, not pushed.

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified** and no host is named here. The CEO chose to proceed unqualified. No approval or evidence record was created or edited.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## Scope

Traces to GAM-TR-001, SHELL-AC-06, SHELL-AC-14, the parity criteria (CHK-AC-08, SOL-AC-07, GIN-AC-07, FCS-AC-05; Tic-Tac-Toe and Chess parity) and system-design 5.1, 5.5 and 6.1.

| Project | Role |
|---|---|
| `src/client/desktop/vc.Gamer.Client.Maui` | Native MAUI client, `net11.0-windows10.0.19041.0` only, unpackaged. References the seven Manager `.Contract` projects and `vc.Gamer.Hosting.Composition` (in-process, no AppHost). |
| `...Maui\ViewModels` | Plain C# view models with no MAUI types: the presentation mapping, accessible names, selection, focus targets and rejection text for the catalog and each game. |
| `...Maui\Views` | `CatalogPage`, `GamePage` and one renderer per game that builds native controls from the view model. |
| `tests/unit/client/vc.Gamer.Client.Maui.Tests` | xUnit and bUnit. Compiles the view-model sources directly (the MAUI project builds only on Windows) and compares them with the Blazor pages. |

Decisions:

- Each client owns its presentation (ADR-027), so view models are not shared with Blazor; the logic and labels are duplicated deliberately and checked against Blazor by the parity tests.
- One service scope per open game page, disposed when the player leaves, so game state does not leak between visits.
- Accessibility: every control has a `SemanticProperties.Description` equal to the Blazor `aria-label`, headings use `HeadingLevel`, status and rejection changes are announced through `SemanticScreenReader`, focus returns to the control the view model nominates, Escape (Windows) and a visible button cancel a selection where the Blazor client does.
- The client-dependency test in `tests/integration` now checks every project under `src/client`, so the MAUI project is held to the same closed hierarchy.

## Parity coverage

Each test runs the same arrangement and actions through the Blazor page and the MAUI view model (both over the real Managers) and compares status, rejection and accessible names.

| Criterion | Test |
|---|---|
| Tic-Tac-Toe parity (win, draw, occupied cell) | `TicTacToe_MauiMatchesBlazor` |
| CHK-AC-08 | `Checkers_MauiMatchesBlazorIncludingMandatoryCaptureRejection` |
| Chess parity | `Chess_MauiMatchesBlazorIncludingRejection` |
| SOL-AC-07 | `Solitaire_MauiMatchesBlazorForTheSameDealAndActions` |
| GIN-AC-07 | `GinRummy_MauiMatchesBlazorHandOverHandAndDraw` |
| FCS-AC-05 | `FiveCardStud_MauiMatchesBlazorDealAndShowdown` |
| SHELL-AC-14 (catalog journey) | `Catalog_ListsEveryAvailableGameWithAScreen` |
| View-model behaviour (focus, selection, rejection) | `MauiViewModelTests` |

## Results

- `dotnet build Gamer.slnx -c Release`: 0 warnings, 0 errors (the MAUI project is part of the solution on this machine).
- `dotnet test Gamer.slnx -c Release`: all projects pass, including 12 MAUI tests.
- Smoke run: the built `vc.Gamer.Client.Maui.exe` started, showed a responsive window titled "Gamer" after 12 seconds and was then stopped.

## Limitations and open items

- Windows only. The `macos` workload is not installed here, so Android, iOS and macOS are not in `TargetFrameworks` and were not built or tested. Add them when the toolchains exist; a non-Windows host cannot build `Gamer.slnx` while the project is included, so conditional inclusion is needed there.
- Native UI automation of the window (WI-1-08, INT-08 at window level) is not done. Parity is demonstrated at the view-model level, which risk R-2 names as the fallback; the Test Architect has not agreed this and nothing is recorded as approved.
- The XAML pages and renderers were exercised only by the smoke launch, not by clicking through every game.
- Screen-reader behaviour (Narrator) and keyboard traversal were not verified manually.
- The rc.2 workloads against the stable SDK work today; re-check after `dotnet workload update`.
- Gate evidence and approvals for the planned and implementation gates are pending.

## Launch

See the README section "MAUI client".
