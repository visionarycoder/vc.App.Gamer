---
title: GameSession refactor plan
address: suite/plan/gamesession-refactor-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-09
tags: [gamer, refactor, plan]
---

# GameSession refactor plan

CEO-directed refactor (ADR-038). Branch `feature/gamesession-refactor`. This is a draft record, not an approval or an evidence record; the host remains unqualified.

## Decisions

1. **Layout (commit 1):** every component project moved with `git mv` into `src\component\<type>\<capability>\<project>`. Build and tests were green before the redesign began.
2. **One Manager `GameSession`** replaces the six per-game Session Managers. It reads the catalog through `ICatalogAccess`, requires the game to be shipped and chooses the engine by the catalog `engine` family and game key. No per-game switch exists in the Manager or the Clients.
3. **Engine families:** `Engine.BoardGames` and `Engine.CardGames`, one capability each (`.Contract`, `.Service`). Rules for each game stay in separate namespaces (`<Game>` under the family) and are tested separately. Engines do not call each other.
4. **Engine port:** `IGameEngine` is owned by `Manager.GameSession.Contract` (with `GameAction` and `GameSessionView`). Engine services reference that contract only (contract-only cross-component reference). Fallback: an `Engine.Common.Contract`.
5. **Clients:** Blazor pages and MAUI view models inject `IGameSessionManager`. Per-game facades keep the previous method names and typed views.
6. **Composition:** `GamerModule` registers rule engines, the six engine adapters, the catalog, randomness, state access and the Manager.
7. **Architecture tests:** `ProjectsReferenceOnlyContractsAcrossComponents` is kept; `ComponentsSitInCapabilityFoldersAndFollowTheCallRules` checks folder layout, project naming and allowed references (Access and Util reference no other component; Managers reference only Access, Engine and Util; Engines reference only Util and `Manager.GameSession`; no Manager to Manager or Engine to Engine reference).

Per-game plan documents in this folder describe the earlier per-game Managers and Engines; the names there are superseded by this plan and ADR-038. Rule interpretations in them are unchanged and still apply.

## Open items

- **Governance conflict:** Governance a829ee5 (generic manager/engine interface) conflicts with `IGameEngine`. Escalate upstream for a ruling; upstream repositories were not edited.
- **Shared types:** the families share only base-class plumbing so far. Merging card, deck, hand, pile and square types across games is not done; each game keeps its own, preserving rule independence.
- **Error names:** `GameSessionManager` uses the reason code string as the error name; the old Managers used type names. Error codes are unchanged.
- No approval or evidence record was created.

## Verification results

- `dotnet build Gamer.slnx -c Release`: 0 warnings, 0 errors.
- `dotnet test Gamer.slnx -c Release`: all projects pass. Counts: Access.Catalog 4, Access.GameState 5, Util.Randomness 11, Manager.Catalog 2, Manager.GameSession 52 (47 moved per-game Manager tests plus 5 generic), Engine.BoardGames 126, Engine.CardGames 75, Integration 14 (includes the new layout test), Blazor client 31, MAUI client 12, AppHost 1.
- AppHost start check: `scripts\Test-AppHostStart.ps1` and the AppHost test.