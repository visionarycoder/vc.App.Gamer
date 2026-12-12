---
title: Checkers implementation plan (addendum to the Tic-Tac-Toe slice)
address: suite/plan/checkers-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, checkers]
---

# Checkers implementation plan

Branch `feature/checkers` (worktree `E:\dev\wt\gamer-checkers`), not merged, not pushed. Addendum to [[ttt-slice-plan]]; the same conventions apply.

## Host qualification and approvals (honest record)

- The protected runtime host is **unqualified**. No approval or evidence record was created or edited.
- The `planned` gate was not passed through the normal workflow; the CEO delegated the decisions. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## Components built

| Component | Projects | Traces to |
|---|---|---|
| Engine CheckersRefereeing | `.Contract`, `.Service` | CHK-BR-001..007 |
| Manager CheckersSession (per-game, ADR-023) | `.Contract`, `.Service` | CHK-AC-01..08 |
| Catalog | `catalog.json` marks checkers shipped | |
| Composition root | `GamerModule` registrations | |
| Blazor client | `Checkers.razor`, route `/games/checkers`, Home link | accessibility |

Engine rules: American checkers; men move and capture forward, kings one square in any direction; capture mandatory; chains are repeated single-jump moves by the same piece; a man crowned mid-capture ends the turn; a draw follows 80 plies with no capture and no man move. State persists through `IGameStateAccess` as a text snapshot.

## AC coverage

| AC | Engine tests | Manager tests | Client (bUnit) | Integration |
|---|---|---|---|---|
| CHK-AC-01 | yes | yes | `AC01_*` | composed stack |
| CHK-AC-02 | yes | yes | `AC02_*` | |
| CHK-AC-03 | yes | yes | `AC03_*` | mandatory capture |
| CHK-AC-04..07 | yes | yes | | full game to a result |
| CHK-AC-08 | | view parity | `AC08_*` (two clients) | |

## Deviations and open items

- CHK-AC-08 (MAUI/Blazor parity) is verified at the Manager-view level, across two Blazor clients and between the Blazor page and the MAUI view model (see [[maui-plan|MAUI plan]], on `feature/maui`). Native UI automation of the MAUI window is not done.
- Manager contract types are prefixed `CheckersSession*` to avoid clashes with the Tic-Tac-Toe types in the client.
- The Engine has no game-start players list, mirroring Tic-Tac-Toe.
- The NuGet feed in `nuget.config` is machine-specific (see the TTT plan).
- The client keeps a rejected move's piece selected.
