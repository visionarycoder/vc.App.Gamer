---
title: Tic-Tac-Toe vertical slice implementation plan
address: suite/plan/ttt-slice-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, tic-tac-toe, vertical-slice]
---

# Tic-Tac-Toe vertical slice implementation plan

Branch `feature/ttt-slice` (worktree `E:\dev\wt\gamer-ttt`), not merged, not pushed.

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified**: the source driver cannot produce live evidence. The CEO chose to proceed unqualified. No approval or evidence record was created or edited for this slice.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions and this plan records that fact. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## CEO decisions applied

ADR-033, ADR-035 and ADR-036 are rejected. The conforming options are used (system-design 5.0.3): a per-game Session Manager (ADR-023, fallback F-1), no engine-parameter provider, no shared generic engine interface and no `Ifx.Engines`/`Ifx.Piles`. Each component owns its `.Contract`; a consumer references only the owner's `.Contract`.

## Components built

| Component | Projects | Traces to |
|---|---|---|
| Engine TicTacToeRefereeing | `.Contract`, `.Service` | TTT-BR-001..008, AC-01..12 |
| Access GameState (in-memory) | `.Contract`, `.Service` | session persistence for INT-02..07 |
| Access Catalog (embedded JSON) | `.Contract`, `.Service` | GAM catalog listing |
| Manager Catalog | `.Contract`, `.Service` | game list, planned games shown as unavailable |
| Manager TicTacToeSession | `.Contract`, `.Service` | start, place, start again, leave |
| Hosting Composition | `vc.Gamer.Hosting.Composition` | DI root |
| Client Blazor (interactive server) | `vc.Gamer.Client.Blazor` | TTT-FR-005 (AC-13), journey |

Tests: five component unit projects, one bUnit client project, one integration project (composition, scope isolation, reference-graph rule).

## Deviations from the design text

- Engine `ViewOf` carries the outcome; there is no separate `OutcomeOf`.
- No `Players` list in game state (no accounts or names in TTT).
- Access.Catalog has no game lookup, rules text or parameters text, and Manager.Catalog has no rules operation (no consumer yet).
- The client binds the Manager contract types directly (no separate view models yet).
- The Manager contract repeats the Engine's reason-code strings rather than coupling to the Engine contract.
- Util.Randomness is not built (no arrangement in TTT).
- vc.Ifx 0.5.1 (upstream 3bd2b50, the current framework-lock pin) is not published. It was built from a copy of the upstream clone into the local feed `E:\dev\wt\ifx-feed` and referenced through `nuget.config`. The design text's c1cc15a / 5.0.6 pin is stale. Re-create the feed on another machine from the pinned upstream source (`dotnet build src\Ifx\Ifx.csproj -c Release -p:TargetFrameworks=net10.0 -p:PackageOutputPath=<feed>`), or adjust `nuget.config`.

## Open items

- Aspire AppHost and ServiceDefaults (GAM-TR-003 / AC-15) are built on `feature/aspire`; see [[aspire-plan|Aspire plan]].
- MAUI client is not built: no project exists yet. The rc.2 Windows workload builds a Windows-only MAUI project on SDK 11.0.100 (see [[aspire-plan|Aspire plan]]).
- Checkers, Solitaire, Gin Rummy, Five-Card Stud and Chess are listed as planned only.
- Persistent GameState storage, rules text and per-game parameters are deferred.
- Gate evidence and approvals for the planned/implementation gates are pending.
- Replace the machine-specific `nuget.config` feed once vc.Ifx is published.
