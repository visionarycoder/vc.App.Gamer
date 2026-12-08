---
title: Gamer component interactions
address: suite/design/interactions
owner: agent/sa
status: draft
version: 0.1.1
last_updated: 2026-12-07
tags: [gamer, design, composition, interactions]
---

# Gamer component interactions

Ordered interactions that satisfy each use case, following `method/system-design/composition`. Components and addresses are in the [system design](system-design.md); decisions are in [decisions](decisions.md). Requirement IDs are traced in [validation](validation.md). Nouns and verbs resolve to the draft [ontology](../business/ontology.md) at revision 1.

Abbreviations: **Cl** client (MAUI or Blazor) with the shared **Pres** presentation library; **CatM** Catalog Manager; **SesM** Session Manager; **Eng** the game's Engine through `IGameRules`; **Acc** `ISessionsAccess`; **Rnd** Util.Randomness; **Host** hosting and composition.

## Manager contracts (consumed by clients)

| Operation | Purpose |
| --- | --- |
| `ICatalogManager.ListGamesAsync(ct)` | Returns every planned game with category and availability |
| `ISessionManager.StartSessionAsync(StartSessionRequest, ct)` | Opens a fresh session for a `GameKey`; returns `SessionId` and the first `GameView` |
| `ISessionManager.ApplyActionAsync(SessionId, GameAction, ct)` | Applies one action (a move, a draw, `new-game`, `confirm-hand-over`); returns the new `GameView` or a rejection with the view unchanged |
| `ISessionManager.GetViewAsync(SessionId, ct)` | Returns the current `GameView` (for refresh and screen-reader revisit) |
| `ISessionManager.LeaveSessionAsync(SessionId, ct)` | Discards the session |

All Manager operations return the Ifx response shape; `ct` is the last parameter.

## INT-01 List the catalog (SHELL-FR-001, SHELL-AC-01)

1. Cl calls `CatM.ListGamesAsync`.
2. CatM combines the Ifx catalog metadata with the registered engine descriptors. A planned game with no registered engine is returned as unavailable.
3. CatM returns entries (key, name, category, availability).
4. Pres presents each game exactly once grouped by category; unavailable games are shown as unavailable.

## INT-02 Start a session (SHELL-FR-002, TTT-UC-001, TTT-BR-005, SHELL-AC-02)

1. Cl calls `SesM.StartSessionAsync` with the chosen `GameKey`.
2. SesM resolves the engine for the key; an unknown or unavailable key is rejected.
3. If the engine's descriptor says it uses a deck, SesM obtains a `Deck` from Rnd.
4. SesM calls `Eng.Start`.
5. SesM stores the state through `Acc` under a new opaque `SessionId`. A new session has no inherited state.
6. SesM calls `Eng.ViewOf` and returns `SessionId` and the `GameView`.
7. Pres renders the view and announces the active role.

## INT-03 Apply an action (TTT-UC-002, SHELL-AC-02)

1. Cl turns a gesture (touch, pointer, key) into a `GameAction` through Pres. One gesture yields at most one action.
2. Cl calls `SesM.ApplyActionAsync`.
3. SesM loads state from `Acc`.
4. If the verb deals cards (a new deal, a next hand), SesM obtains a `Deck` from Rnd.
5. SesM calls `Eng.Apply`.
6. On acceptance SesM stores the new state through `Acc`. On rejection SesM stores nothing, so the board, turn and result are preserved (TTT-BR-006, CHK-BR-007, CHS-BR-008, SOL-BR-006).
7. SesM calls `Eng.ViewOf` and returns the view with the rejection reason code and text when rejected.
8. Pres renders the view unchanged, announces turn changes and reports a rejection without changing focus away from the action.

## INT-04 Finish and show a result (TTT-UC-003, SHELL-FR-003, SHELL-AC-03)

1. The accepted action in INT-03 step 5 produces a state whose `GameView` status is finished and which carries a `GameResult` (Win with winner, Draw or Stuck with reason) and any highlights (all winning lines in Tic-Tac-Toe).
2. SesM returns it unchanged; it neither alters nor hides the result.
3. Pres displays the result and keeps the final board visible until the player starts again or leaves. Further actions are rejected by Eng.

## INT-05 Start again after a result (TTT-UC-004, TTT-AC-12, SOL-BR-007, FCS-BR-005)

1. Cl sends the `new-game` verb through INT-03.
2. Eng rejects it while a game is in progress and accepts it before play or after a result, returning a fresh state with no result or highlights. Card games receive a fresh `Deck` (INT-03 step 4).
3. The same session identifier then holds the fresh game.

## INT-06 Leave to the catalog (SHELL-FR-004, SHELL-AC-04)

1. Cl calls `SesM.LeaveSessionAsync`.
2. SesM removes the session through `Acc`. No result is recorded and nothing persists (OQ-01, OQ-02).
3. Cl navigates to INT-01. Closing the application or ending a Blazor circuit has the same effect because the state is only in memory.

## INT-07 Accessible play (SHELL-FR-005, TTT-FR-005, SHELL-AC-05, TTT-AC-13)

1. Pres maps each region, cell, piece and card of the `GameView` to a focusable element with the accessible name, role and state taken from the view.
2. Keyboard actions map to the same `GameAction` as pointer or touch (INT-03).
3. After each response Pres announces: turn change, rejection reason, check or capture state as in the view messages, and the result.
4. Focus stays visible and returns to the logical cell or control after an action; the new-game control is reachable after a result.

## INT-08 Client parity (GAM-TR-001, GAM-TR-002, every parity scenario)

1. A test harness drives the same action sequence through the same Managers and engines for each client's composition.
2. It compares the returned `GameView` values for equality after every action (ADR-006) and, per client, that Pres renders every view element.
3. Client-specific checks (device, browser, version) are recorded by the independent Test Developer per the client acceptance standard.

## INT-09 Local environment launch (GAM-TR-003, SHELL-AC-08, TTT-AC-15)

1. A developer runs the Aspire AppHost.
2. Host starts the Blazor web host with `ServiceDefaults`; the dashboard shows it ready. No backing service exists.
3. The developer opens the Blazor client in a browser and launches the documented MAUI target (it composes engines in-process, so no endpoint edit is needed).
4. Both clients complete a game through INT-02 to INT-04.

## Per-game use case sequences

Each game uses INT-01 to INT-08. The sequences below add only the engine-owned steps.

### Tic-Tac-Toe (TTT-UC-001 to TTT-UC-005)

| Use case | Interaction | Engine-owned detail |
| --- | --- | --- |
| TTT-UC-001 start | INT-02 | Nine empty cells, X active, no result. An action before start is rejected as no active game (TTT-AC-01) |
| TTT-UC-002 select an empty cell | INT-03 | `place-mark` checks in order: no active game, wrong mark, invalid coordinate, occupied cell |
| TTT-UC-003 finish | INT-04 | Win evaluated before draw; all winning lines returned |
| TTT-UC-004 play again | INT-05 | `new-game` rejected during play |
| TTT-UC-005 accessible play | INT-07 | Cell names such as "A1, empty" and "A1, X" come from the view |

### Checkers (CHK-BR-001 to 007)

1. INT-02 starts with 12 Red and 12 Black men, Red to move.
2. INT-03 with verb `move` (from square, to square). Eng determines mandatory capture, forward-only men, chain continuation and crowning (a crowned man ends the turn).
3. A chain is one action sequence: after a capture Eng keeps the same role active with the continuing piece highlighted until no capture exists; the turn then passes once.
4. Eng tracks the king-only counter and reports the 40-move draw; also win by no pieces or no legal move (INT-04).

### Solitaire (SOL-BR-001 to 007)

1. INT-02 deals with a deck from Rnd: 28 tableau cards, 24 stock.
2. INT-03 verbs: `draw-card` (stock to waste, one card; an empty stock recycles the waste), `move` (waste, tableau or foundation source to tableau or foundation destination; runs as a unit; Kings only on empty piles).
3. Eng reports Won when all 52 cards are on foundations and Stuck per ADR-014; then INT-05 offers a new deal.

### Gin Rummy (GIN-BR-001 to 007)

1. INT-02 deals 10 cards each with a deck from Rnd, turns one card to the discard pile and makes the non-dealer active. The view is in `AwaitingHandOver`: no cards visible, only counts.
2. `confirm-hand-over` by the active role reveals that role's hand (ADR-012).
3. `draw-card` from the stock or discard (not the card the same role just discarded), then `discard`. Knock or gin accompany the discard when allowed.
4. After the discard Eng returns to `AwaitingHandOver` for the other role.
5. On knock or gin Eng reveals both hands, computes deadwood, scores (ADR-016), and either ends the hand with a continue action (`new-game` meaning the next hand with a fresh deck and alternate dealer) or ends the game at 100.
6. When the stock is exhausted Eng turns the discard pile, except its top card, over to form a new stock (up to 3 passes in total, the initial stock being pass 1; ADR-021). The hand ends as a draw only when the stock is exhausted after the 3rd pass.

### Five-Card Stud (FCS-BR-001 to 005)

1. INT-02 gets a `Deck` from Rnd; Eng deals five face-up cards to each of two roles.
2. Eng evaluates both hands at once: ranks, kickers and the tie. The view shows hands, ranks and the result (Win or Draw). No betting, no pot.
3. INT-05 starts a new deal.

### Chess (CHS-BR-001 to 008)

1. INT-02 starts the standard position, White to move.
2. INT-03 verb `move` (from, to). Eng checks piece movement, check, castling, en passant, automatic queen promotion.
3. Eng reports check state in the view and result: checkmate (Win), stalemate, fifty-move, repetition, insufficient material (Draw with reason codes).
4. Perft is a test of `Eng` against the start position and is not an interaction.
