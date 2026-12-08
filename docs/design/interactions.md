---
title: Gamer component interactions
address: suite/design/interactions
owner: agent/sa
status: draft
version: 0.2.0
last_updated: 2026-12-07
tags: [gamer, design, composition, interactions]
---

# Gamer component interactions

Ordered interactions that satisfy each use case, following `method/system-design/composition`. Components and addresses are in the [system design](system-design.md); decisions are in [decisions](decisions.md). Requirement IDs are traced in [validation](validation.md). Nouns and verbs resolve to the draft [ontology](../business/ontology.md) (0.4.0) at revision 1.

Revision 0.2.0 applies the CEO ruling that each component owns its contracts and objects (ADR-022), plus the CEO input of two separate Resource Access components (ADR-029): `Access.Catalog` (catalog JSON: games and their rules) and `Access.GameState` (game state). Every arrow below crosses a boundary through the callee's own contract, and the caller translates the callee's objects into its own.

Abbreviations: **Client** MAUI or Blazor, each with its own view models; **CatMgr** `Manager.Catalog`; **SesMgr** the game's own `<Game>Session` Manager (`TicTacToeSession` and so on); **Eng** that same game's `<Game>Refereeing` Engine; **CatAcc** `Access.Catalog`; **StateAcc** `Access.GameState`; **Rnd** `Util.Randomness`.

## Contracts consumed by clients (each owned by its Manager)

| Contract | Operations | Purpose |
| --- | --- | --- |
| `ICatalogManager` | `ListGamesAsync(ct)`, `GetRulesAsync(gameKey, ct)` | Lists planned games with category and availability; returns a game's rules text for the rules view |
| `I<Game>SessionManager` | `StartSessionAsync(ct)`, `GetViewAsync(sessionId, ct)`, `StartAgainAsync(sessionId, ct)`, `LeaveSessionAsync(sessionId, ct)` | Present in every game's Manager |
| `ITicTacToeSessionManager` | `PlaceMarkAsync(sessionId, cell, ct)` | Tic-Tac-Toe use cases |
| `ICheckersSessionManager`, `IChessSessionManager` | `MovePieceAsync(sessionId, from, to, ct)` | Board games |
| `ISolitaireSessionManager` | `DrawCardAsync(sessionId, ct)`, `MoveCardsAsync(sessionId, source, destination, ct)` | Solitaire |
| `IGinRummySessionManager` | `ConfirmHandOverAsync(sessionId, ct)`, `DrawCardAsync(sessionId, source, ct)`, `DiscardAsync(sessionId, card, ct)`, `KnockAsync(sessionId, card, ct)`, `GinAsync(sessionId, card, ct)`, `StartNextHandAsync(sessionId, ct)` | Gin Rummy; `GetViewAsync` takes the viewer implied by the active player |
| `IFiveCardStudSessionManager` | (none beyond the common four; the deal is the start) | Five-Card Stud |

Each Manager returns its own `<Game>SessionView`, outcome and rejection objects in the response shape (ADR-028); `ct` is the last parameter. The client reads only the view of the Manager it called.

## INT-01 List the catalog (SHELL-FR-001, SHELL-AC-01)

1. Client calls `CatMgr.ListGamesAsync`.
2. CatMgr calls `CatAcc.ListGamesAsync`. CatAcc reads its JSON catalog document, parses it into its own `CatalogGame` objects and returns them.
3. CatMgr translates each into its own `CatalogEntry` (key, name, category, availability from the shipped flag). A planned game that is not shipped is unavailable.
4. Client maps entries to its own view models, shows each game exactly once grouped by category, and shows a game as unavailable when the catalog says so or when it has no screen for that key (INT-S1).

## INT-01a Show the rules of a game (shell and per-game rules text)

1. Client calls `CatMgr.GetRulesAsync(gameKey)`.
2. CatMgr calls `CatAcc.GetGameAsync(gameKey)`; an unknown key is rejected.
3. CatMgr translates the rules sections to its own objects and returns them. The text is for display only; no Engine uses it.

## INT-02 Start a session (SHELL-FR-002, TTT-UC-001, TTT-BR-005, SHELL-AC-02)

1. Client opens the game's own screen (selected by game key) and calls `SesMgr.StartSessionAsync`.
2. For a card game SesMgr asks `Rnd` for a permutation of 52 and wraps it in the Engine's own `DeckOrder`. Board games skip this step.
3. SesMgr calls `Eng.Start` (with the deck order for card games).
4. SesMgr calls `Eng.Snapshot`, translates it to its own snapshot, serializes it to JSON and calls `StateAcc.CreateAsync` (game key, players, board JSON). `StateAcc` returns an opaque session key. A new session has no inherited state.
5. SesMgr calls `Eng.ViewOf` (Gin Rummy: `ViewFor`), translates to its own `<Game>SessionView`, and returns it with the session id.
6. Client renders it from its own view model and announces the active role.

## INT-03 Perform a game action (TTT-UC-002, SHELL-AC-02)

Common pattern for every game verb (`PlaceMarkAsync`, `MovePieceAsync`, `DrawCardAsync`, `MoveCardsAsync`, `DiscardAsync`, `KnockAsync`, `GinAsync`, `ConfirmHandOverAsync`):

1. Client turns a gesture (touch, pointer, key) into one call on its game's Manager, using the Manager's own operand objects. One gesture yields at most one call.
2. SesMgr calls `StateAcc.ReadAsync`, deserializes its own snapshot, translates it and calls `Eng.Restore`. A stored state the Engine rejects is a fault, returned to the client without changing storage.
3. SesMgr translates the operands into the Engine's own objects and calls the Engine verb.
4. On acceptance SesMgr takes `Eng.Snapshot`, serializes it and calls `StateAcc.ReplaceAsync` with the record revision it read. A stale revision is rejected by StateAcc and reported as a rejection with the current view.
5. On an Engine rejection SesMgr stores nothing, so the board, turn and result are preserved (TTT-BR-006, CHK-BR-007, CHS-BR-008, SOL-BR-006).
6. SesMgr calls `Eng.ViewOf`, translates it to its own view, and returns it with `Success`, or `Success = false`, the stable reason code and text on a rejection, and the unchanged view.
7. Client renders the view, announces turn changes, and reports a rejection without moving focus away from the action.

## INT-04 Finish and show a result (TTT-UC-003, SHELL-FR-003, SHELL-AC-03)

1. The accepted action in INT-03 leaves a state whose Engine view reports a finished game with its own outcome (Win with winner, Draw or Stuck with reason) and any highlights (all winning lines in Tic-Tac-Toe).
2. SesMgr translates the outcome one-to-one into its own outcome and returns it; it neither alters nor hides the result. A lossless-mapping test per Manager proves it.
3. Client displays the result and keeps the final board visible until the player starts again or leaves. Further actions are rejected by Eng.

## INT-05 Start again after a result (TTT-UC-004, TTT-AC-12, SOL-BR-007, FCS-BR-005)

1. Client calls `SesMgr.StartAgainAsync` (Gin Rummy: `StartNextHandAsync`).
2. SesMgr reads and restores state (INT-03 steps 2) and, for card games, obtains a fresh permutation from `Rnd`.
3. Eng rejects it while a game is in progress and accepts it before play or after a result, returning a fresh state with no result or highlights.
4. SesMgr replaces the stored record (INT-03 step 4) and returns the fresh view. The same session id holds the fresh game.

## INT-06 Leave to the catalog (SHELL-FR-004, SHELL-AC-04)

1. Client calls `SesMgr.LeaveSessionAsync`.
2. SesMgr calls `StateAcc.RemoveAsync`. No result is recorded and nothing persists (OQ-01, OQ-02).
3. Client navigates to INT-01. Closing the application or ending a Blazor circuit has the same effect because state is only in memory.

## INT-07 Accessible play (SHELL-FR-005, TTT-FR-005, SHELL-AC-05, TTT-AC-13)

1. Each Client maps every region, cell, piece and card of its Manager's view to a focusable element with the accessible name, role and state given by that view.
2. Keyboard actions map to the same Manager call as pointer or touch (INT-03).
3. After each response the Client announces turn change, rejection reason, check or capture state as the view's messages say, and the result.
4. Focus stays visible and returns to the logical cell or control after an action; the start-again control is reachable after a result.

## INT-08 Client parity (GAM-TR-001, GAM-TR-002, every parity scenario)

1. A test harness drives the same call sequence through the same Managers (composed by `Hosting.Composition`) for each client's composition. The harness is an integration test, not shared code between clients.
2. It compares the Manager `<Game>SessionView` values for equality after every call (ADR-006 as superseded by ADR-023), and per client checks that every element of the view is rendered by that client's own view model.
3. Client-specific checks (device, browser, version) are recorded by the independent Test Developer per the client acceptance standard.

## INT-09 Local environment launch (GAM-TR-003, SHELL-AC-08, TTT-AC-15)

1. A developer runs the Aspire AppHost.
2. Hosting starts the Blazor web host with `ServiceDefaults`; the dashboard shows it ready. No backing service exists.
3. The developer opens the Blazor client in a browser and launches the documented MAUI target (it composes Managers, Engines and Access in-process, so no endpoint edit is needed).
4. Both clients complete a game through INT-02 to INT-04.

## INT-S1 Catalog consistency (integration check)

1. Composition registers every shipped Manager. The check lists the catalog through `CatMgr` and, for each available entry, asserts that a Manager for that key is registered and that each client has a screen for it. Unavailable entries must have neither in the shipped build. A mismatch fails the check. This replaces any central game registry.

## Per-game use case sequences

Each game uses INT-01 to INT-08 through its own Manager. The sequences add only the Engine-owned steps.

### Tic-Tac-Toe (TTT-UC-001 to TTT-UC-005)

| Use case | Interaction | Engine-owned detail |
| --- | --- | --- |
| TTT-UC-001 start | INT-02 | Nine empty cells, X active, no result. An action before start is rejected as no active game (TTT-AC-01) |
| TTT-UC-002 select an empty cell | INT-03 `PlaceMarkAsync` | `PlaceMark` checks in order: no active game, wrong mark, invalid coordinate, occupied cell |
| TTT-UC-003 finish | INT-04 | Win evaluated before draw; all winning lines returned |
| TTT-UC-004 play again | INT-05 | `StartAgain` rejected during play |
| TTT-UC-005 accessible play | INT-07 | Cell names such as "A1, empty" and "A1, X" come from the Manager's view |

### Checkers (CHK-BR-001 to 007)

1. INT-02 starts with 12 Red and 12 Black men, Red to move.
2. INT-03 `MovePieceAsync` (from square, to square). Eng determines mandatory capture, forward-only men, chain continuation and crowning (a crowned man ends the turn).
3. A chain is one sequence: after a capture Eng keeps the same side active with the continuing piece highlighted until no capture exists; the turn then passes once.
4. Eng tracks the king-only counter and reports the 40-move draw; also win by no pieces or no legal move (INT-04).

### Solitaire (SOL-BR-001 to 007)

1. INT-02 deals with a deck order from Rnd: 28 tableau cards, 24 stock.
2. INT-03 `DrawCardAsync` (stock to waste, one card; on an empty stock the waste is turned over to recreate the stock, allowed after pass 1 and pass 2 only, the initial stock being pass 1; ADR-021) and `MoveCardsAsync` (waste, tableau or foundation source to tableau or foundation destination; runs as a unit; Kings only on empty piles).
3. Eng reports Won when all 52 cards are on foundations and Stuck (lost) when no legal move remains after the 3rd pass is exhausted (ADR-021); then INT-05 offers a new deal.

### Gin Rummy (GIN-BR-001 to 007)

1. INT-02 deals 10 cards each with a deck order from Rnd, turns one card to the discard pile and makes the non-dealer active. The Manager view is in `AwaitingHandOver`: no cards visible, only counts (the Engine's `ViewFor` redacts, ADR-012).
2. `ConfirmHandOverAsync` by the active player reveals that player's hand.
3. `DrawCardAsync` from the stock or discard (not the card the same player just discarded), then `DiscardAsync`. `KnockAsync` or `GinAsync` takes the place of the discard when allowed.
4. After the discard Eng returns to `AwaitingHandOver` for the other player.
5. On knock or gin Eng reveals both hands, computes deadwood, scores (ADR-016), and either ends the hand with `StartNextHandAsync` (fresh deck order, alternate dealer) or ends the game at 100.
6. An empty stock ends the hand as a draw.
7. The stored `Board` JSON holds both hands because state must survive a call; it is never sent to a client. Only the redacted view leaves the Manager (Q-06).

### Five-Card Stud (FCS-BR-001 to 005)

1. INT-02 gets a deck order from Rnd; Eng deals five face-up cards to each of two players.
2. Eng evaluates both hands at once: ranks, kickers and the tie. The view shows hands, ranks and the result (Win or Draw). No betting, no pot.
3. INT-05 starts a new deal.

### Chess (CHS-BR-001 to 008)

1. INT-02 starts the standard position, White to move.
2. INT-03 `MovePieceAsync` (from, to). Eng checks piece movement, check, castling, en passant, automatic queen promotion.
3. Eng reports check state in the view and result: checkmate (Win), stalemate, fifty-move, repetition, insufficient material (Draw with reason codes).
4. Perft is a test of the Engine against the start position and is not an interaction.
