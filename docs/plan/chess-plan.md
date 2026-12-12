---
title: Chess implementation plan
address: suite/plan/chess-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, chess]
---

# Chess implementation plan

Branch `feature/chess` (worktree `E:\dev\wt\gamer-chess`), built on the merged Tic-Tac-Toe slice; not merged, not pushed. Follows [[ttt-slice-plan|the Tic-Tac-Toe plan]].

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified**. No approval or evidence record was created or edited.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions and this plan records that fact.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## CEO decisions applied

Same conforming options as the Tic-Tac-Toe slice: a per-game Session Manager, no shared generic engine interface, each component owns its `.Contract`, consumers reference only `.Contract`.

## Components built

| Component | Projects | Traces to |
|---|---|---|
| Engine ChessRefereeing (pure) | `.Contract`, `.Service` | CHS-BR-001..008, CHS-AC-01..06 |
| Manager ChessSession | `.Contract`, `.Service` | start, move, view, start again, leave |
| Catalog JSON | `chess` set `shipped: true` | catalog listing |
| Composition / Client | `GamerModule` registrations; `ChessGame.razor` at `/games/chess` | CHS-AC-07 (Blazor) |

Reuses Access GameState (game key `chess`, engine snapshot `fen|repetition keys`).

## Acceptance coverage

| AC | Engine tests | Manager tests | bUnit | Integration |
|---|---|---|---|---|
| CHS-AC-01..06 | rules, perft (to depth 5), outcomes | move/outcome flows | fool's mate | fool's mate |
| CHS-AC-07 | n/a | n/a | labelled squares, coordinates, live region, selection state, non-colour cues | catalog lists Chess |

## Decisions on ambiguities

- Promotion is automatic to queen.
- Insufficient material: K v K and K+minor v K only.
- Fifty-move (100 half-moves) and threefold repetition are automatic draws.
- Coordinate labels A-H / 1-8 shown on the board.
- Move entry is select-then-select; the screen submits for the active side.
- Blazor and a Windows MAUI client are built (the latter on `feature/maui`, see [[maui-plan|MAUI plan]]).

## Open items

- Design approvals remain pending; host remains unqualified.
