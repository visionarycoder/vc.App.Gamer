---
title: Gamer component interactions
address: suite/design/interactions
owner: agent/sa
status: draft
version: 0.5.0
last_updated: 2026-12-13
tags: [gamer, design, composition, interactions]
---

# Gamer component interactions

Ordered interactions that satisfy each use case, following `method/system-design/composition`. Components and addresses are in the [[system-design|system design]]; decisions are in [[decisions|decisions]]. Requirement IDs are traced in [[validation|validation]]. Nouns and verbs resolve to the draft [[ontology|ontology]] (0.6.0) at revision 1.

Revision 0.5.0 (2026-12-13) applies [[decisions|ADR-038 to ADR-040]] and [[system-design|system design]] 0.6.2. **The interactions in section "Revision 0.5.0 changes" at the end of this document take precedence over the sequences below where they differ**: the Manager calls each Engine family through that family's own contract (not the Ifx `IRefereeingEngine` or `IGameEngine`), engine parameters are constants (not a provider), clients reference Manager contracts only (IX-09 is withdrawn), and new interactions INT-10 to INT-12 cover game help, the first-play prompt and deck and theme choice. The older revision notes below are history.

Revision 0.4.0 (2026-12-08) rechecks against Governance a829ee5: the generic engine interface call (ADR-033) and the parameters provider (ADR-036) conflict with the IFX scope wording (system design 5.0.3, C-1 and C-2). The sequences below are the CEO-ruled baseline. Under F-1 each step "Manager.Session calls the Engine through the Ifx interface" becomes "the `<Game>Session` Manager calls its Engine's own contract", and under F-3 the "parameters provider" step becomes "Manager.Session calls `Access.Catalog.GetGameAsync` and reads `ParametersText`"; all other steps are unchanged. The Client-to-Engine type-only reference is IX-09 in the boundary type inventory (5.7).

Revision 0.3.0 applies the CEO rulings on the Ifx (ADR-030 to ADR-036): one generic `Manager.Session` drives every Engine through the suite-local Ifx engine interface, and the response envelope comes from the universal `vc.Ifx`. Two separate Resource Access components remain (ADR-029, ADR-031): `Access.Catalog` (catalog JSON) and `Access.GameState` (state). Where the CEO decisions of ADR-033 to ADR-036 are pending, the baseline below is the SA recommendation; each ADR names the fallback.

Abbreviations: **Client** MAUI or Blazor, each with its own view models; **CatMgr** `Manager.Catalog`; **SesMgr** `Manager.Session` closed over one game's types; **Eng** that game's `<Game>Refereeing` Engine, seen through the Ifx `IRefereeingEngine`; **CatAcc** `Access.Catalog`; **StateAcc** `Access.GameState`; **Rnd** `Util.Randomness`; **Params** `IEngineParametersProvider` (null default returns empty text, otherwise the `Access.Catalog` service). Every operation returns the `vc.Ifx` `ComponentResponse<T>`.

## Contracts consumed by clients

| Contract (owner) | Operations | Purpose |
| --- | --- | --- |
| `ICatalogManager` (`Manager.Catalog`) | `ListGamesAsync(ct)`, `GetRulesAsync(gameKey, ct)` | Lists planned games with category and availability; returns a game's rules text for the rules view |
| `ISessionManager<TMove, TView, TOutcome>` (`Manager.Session`) | `StartSessionAsync(playerNames, ct)`, `ApplyAsync(sessionId, move, ct)`, `GetViewAsync(sessionId, seat, ct)`, `StartAgainAsync(sessionId, ct)`, `LeaveSessionAsync(sessionId, ct)` | One contract for every game; `TMove`, `TView` and `TOutcome` are the game Engine's own types, so a Client references that Engine's `.Contract` for those types only |

The game-specific verbs are values of the Engine's own move type, for example place mark (Tic-Tac-Toe), move piece (Checkers, Chess), draw card and move cards (Solitaire), draw, discard, knock, gin and confirm hand-over (Gin Rummy). `ct` is the last parameter. The Client reads only the session view and the Engine's view inside it.

## INT-01 List the catalog (SHELL-FR-001, SHELL-AC-01)

1. Client calls `CatMgr.ListGamesAsync`.
2. CatMgr calls `CatAcc.ListGamesAsync`. CatAcc reads its JSON catalog document, parses it into its own `CatalogGame` objects and returns them.
3. CatMgr translates each into its own `CatalogEntry` (key, name, category, availability from the shipped flag). A planned game that is not shipped is unavailable.
4. Client maps entries to its own view models, shows each game exactly once grouped by category, and shows a game as unavailable when the catalog says so or when it has no screen for that key (INT-S1).

## INT-01a Show the rules of a game

1. Client calls `CatMgr.GetRulesAsync(gameKey)`.
2. CatMgr calls `CatAcc.GetGameAsync(gameKey)`; an unknown key is rejected.
3. CatMgr translates the rules sections to its own objects and returns them. The text is for display only.

## INT-02 Start a session (SHELL-FR-002, TTT-UC-001, TTT-BR-005, SHELL-AC-02)

1. Client opens the game's screen (selected by game key), resolves the closed `ISessionManager` for that game, and calls `SesMgr.StartSessionAsync` with the player names.
2. SesMgr reads `Eng.ArrangementSize`. When it is above 0 (card games) SesMgr asks `Rnd` for an arrangement of that size, a list of distinct integers. Board games skip this step.
3. SesMgr asks `Params` for the game's parameter text (empty with the null default, ADR-036) and calls `Eng.Start(parameters, arrangement)`.
4. SesMgr calls `Eng.Snapshot` and `StateAcc.CreateAsync` (game key, players, snapshot text). `StateAcc` returns an opaque session key. A new session has no inherited state.
5. SesMgr calls `Eng.ViewOf(state, seat)` and `Eng.OutcomeOf(state)` and returns them in its `SessionView` with the session id.
6. Client renders the Engine's view from its own view model and announces the active role.

## INT-03 Perform a game action (TTT-UC-002, SHELL-AC-02)

Common pattern for every game verb:

1. Client turns a gesture (touch, pointer, key) into one `ApplyAsync` call carrying the Engine's own move value. One gesture yields at most one call.
2. SesMgr calls `StateAcc.ReadAsync` and `Eng.Restore(text)`. A stored state the Engine rejects is a fault, returned to the client without changing storage.
3. SesMgr calls `Eng.Apply(state, move)`.
4. On acceptance SesMgr takes `Eng.Snapshot` and calls `StateAcc.ReplaceAsync` with the record revision it read. A stale revision is rejected by StateAcc and reported as a rejection with the current view.
5. On an Engine rejection SesMgr stores nothing, so the board, turn and result are preserved (TTT-BR-006, CHK-BR-007, CHS-BR-008, SOL-BR-006).
6. SesMgr calls `Eng.ViewOf` and `Eng.OutcomeOf` and returns the Engine's own objects unchanged in the response, with `Success`, or `Success = false`, the stable reason code and text on a rejection, and the unchanged view.
7. Client renders the view, announces turn changes, and reports a rejection without moving focus away from the action.

## INT-04 Finish and show a result (TTT-UC-003, SHELL-FR-003, SHELL-AC-03)

1. The accepted action in INT-03 leaves a state whose Engine outcome reports a finished game (Win with winner, Draw or Stuck with reason) and any highlights (all winning lines in Tic-Tac-Toe).
2. SesMgr returns the outcome as the Engine produced it; it neither alters nor hides the result. A pass-through test proves it.
3. Client displays the result and keeps the final board visible until the player starts again or leaves. Further actions are rejected by Eng.

## INT-05 Start again after a result (TTT-UC-004, TTT-AC-12, SOL-BR-007, FCS-BR-005)

1. Client calls `SesMgr.StartAgainAsync` (for Gin Rummy this is the next hand, or a new game after the match ends).
2. SesMgr reads and restores state (INT-03 step 2) and, when `ArrangementSize` is above 0, obtains a fresh arrangement from `Rnd`.
3. SesMgr calls `Eng.StartAgain(state, arrangement)`, which rejects it while a game is in progress and accepts it before play or after a result, returning a fresh state with no result or highlights.
4. SesMgr replaces the stored record (INT-03 step 4) and returns the fresh view. The same session id holds the fresh game.

## INT-06 Leave to the catalog (SHELL-FR-004, SHELL-AC-04)

1. Client calls `SesMgr.LeaveSessionAsync`.
2. SesMgr calls `StateAcc.RemoveAsync`. No result is recorded and nothing persists (OQ-01, OQ-02).
3. Client navigates to INT-01. Closing the application or ending a Blazor circuit has the same effect because state is only in memory.

## INT-07 Accessible play (SHELL-FR-005, TTT-FR-005, SHELL-AC-05, TTT-AC-13)

1. Each Client maps every region, cell, piece and card of the Engine's view to a focusable element with the accessible name, role and state given by that view.
2. Keyboard actions map to the same `ApplyAsync` call as pointer or touch (INT-03).
3. After each response the Client announces turn change, rejection reason, check or capture state as the view's messages say, and the result.
4. Focus stays visible and returns to the logical cell or control after an action; the start-again control is reachable after a result.

## INT-08 Client parity (GAM-TR-001, GAM-TR-002, every parity scenario)

1. A test harness drives the same call sequence through the same Managers (composed by `Hosting.Composition`) for each client's composition. The harness is an integration test, not shared code between clients.
2. It compares the session views for equality after every call, and per client checks that every element of the Engine's view is rendered by that client's own view model.
3. Client-specific checks (device, browser, version) are recorded by the independent Test Developer per the client acceptance standard.

## INT-09 Local environment launch (GAM-TR-003, SHELL-AC-08, TTT-AC-15)

1. A developer runs the Aspire AppHost.
2. Hosting starts the Blazor web host with `ServiceDefaults`; the dashboard shows it ready. No backing service exists.
3. The developer opens the Blazor client in a browser and launches the documented MAUI target (it composes Managers, Engines and Access in-process, so no endpoint edit is needed).
4. Both clients complete a game through INT-02 to INT-04.

## INT-S1 Catalog consistency (integration check)

1. Composition registers one closed `SessionManager` and one Engine per shipped game. The check lists the catalog through `CatMgr` and, for each available entry, asserts that a closed Manager for that key is registered and that each client has a screen for it. Unavailable entries must have neither in the shipped build. A mismatch fails the check. This replaces any central game registry.

## Session lifecycle activity diagrams

Mermaid activity diagrams for the common play loop. Step names match the INT sections above.

### Start a session (INT-02)

```mermaid
flowchart TD
    S([Start]) --> A[Client opens the game screen and resolves the closed ISessionManager]
    A --> B[SesMgr.StartSessionAsync with player names]
    B --> C{Engine ArrangementSize above 0?}
    C -- yes --> D[Rnd creates a permutation of that size]
    C -- no --> E[Board games skip the arrangement]
    D --> F[Read parameter text from Access.Catalog]
    E --> F
    F --> G[Eng.Start with parameters and arrangement]
    G --> H{Engine accepted start?}
    H -- yes --> I[Eng.Snapshot, then StateAcc.CreateAsync]
    I --> J[Return SessionView with session id, Engine view and outcome]
    H -- no --> K[Return rejection with reason code, nothing stored]
    J --> Z([End])
    K --> Z
```

### Perform a game action (INT-03)

```mermaid
flowchart TD
    S([Start]) --> A[One gesture becomes one ApplyAsync call carrying the Engine move value]
    A --> B[SesMgr reads the stored record and Eng.Restore]
    B --> C{Stored state restores?}
    C -- no --> D[Return fault, storage unchanged]
    C -- yes --> E[Eng.Apply with state and move]
    E --> F{Engine accepts the move?}
    F -- no --> G[Store nothing]
    G --> H[Return rejection with the stable reason code and unchanged view]
    F -- yes --> I[Eng.Snapshot, then StateAcc.ReplaceAsync with the revision read]
    I --> J{Revision current?}
    J -- no --> K[Return rejection with the current view]
    J -- yes --> L[Return Success with the Engine view and outcome]
    D --> M[Client renders the view and announces turn changes]
    H --> M
    K --> M
    L --> M
    M --> Z([End])
```

### Finish, start again, leave (INT-04, INT-05, INT-06)

```mermaid
flowchart TD
    S([Start]) --> A[An accepted action leaves a state whose outcome reports a finished game]
    A --> B[SesMgr returns the Engine outcome unchanged, pass-through]
    B --> C[Client displays the result and keeps the final board visible]
    C --> D{Player choice?}
    D -- start again --> E[SesMgr.StartAgainAsync]
    E --> F[Eng.StartAgain rejects while a game is in progress]
    F --> G[Fresh state, fresh arrangement when ArrangementSize is above 0]
    G --> H[Replace the stored record under the same session id]
    D -- leave --> I[SesMgr.LeaveSessionAsync]
    I --> J[StateAcc.RemoveAsync, nothing persists]
    J --> K[Navigate to the catalog, INT-01]
    H --> Z([End])
    K --> Z
```

## Per-game use case sequences

Each game uses INT-01 to INT-08 through `Manager.Session` and its own Engine. The sequences add only the Engine-owned steps.

### Tic-Tac-Toe (TTT-UC-001 to TTT-UC-005)

| Use case | Interaction | Engine-owned detail |
| --- | --- | --- |
| TTT-UC-001 start | INT-02 | Nine empty cells, X active, no result. An action before start is rejected as no active game (TTT-AC-01) |
| TTT-UC-002 select an empty cell | INT-03 place mark | `Apply` checks in order: no active game, wrong mark, invalid coordinate, occupied cell |
| TTT-UC-003 finish | INT-04 | Win evaluated before draw; all winning lines returned |
| TTT-UC-004 play again | INT-05 | `StartAgain` rejected during play |
| TTT-UC-005 accessible play | INT-07 | Cell names such as "A1, empty" and "A1, X" come from the Engine's view |

### Checkers (CHK-BR-001 to 007)

1. INT-02 starts with 12 Red and 12 Black men, Red to move.
2. INT-03 move piece (from square, to square). Eng determines mandatory capture, forward-only men, chain continuation and crowning (a crowned man ends the turn).
3. A chain is one sequence: after a capture Eng keeps the same side active with the continuing piece highlighted until no capture exists; the turn then passes once.
4. Eng tracks the king-only counter and reports the 40-move draw; also win by no pieces or no legal move (INT-04).

### Solitaire (SOL-BR-001 to 007)

1. INT-02 deals with an arrangement from Rnd: 28 tableau cards, 24 stock. The pass limit may come from the game's parameter text (ADR-036; default 3).
2. INT-03 draw card (stock to waste, one card; on an empty stock the waste is turned over to recreate the stock, allowed after pass 1 and pass 2 only, the initial stock being pass 1; ADR-021) and move cards (waste, tableau or foundation source to tableau or foundation destination; runs as a unit; Kings only on empty piles).
3. Eng reports Won when all 52 cards are on foundations and Stuck (lost) when no legal move remains after the 3rd pass is exhausted (ADR-021); then INT-05 offers a new deal.

### Gin Rummy (GIN-BR-001 to 007)

1. INT-02 deals 10 cards each with an arrangement from Rnd, turns one card to the discard pile and makes the non-dealer active. The view for the seat is in `AwaitingHandOver`: no cards visible, only counts (the Engine's `ViewOf` redacts, ADR-012).
2. Confirm hand-over by the active player reveals that player's hand to that seat.
3. Draw card from the stock or discard (not the card the same player just discarded), then discard. Knock or gin takes the place of the discard when allowed.
4. After the discard Eng returns to `AwaitingHandOver` for the other player.
5. On knock or gin Eng reveals both hands, computes deadwood, scores (ADR-016; the 25 bonuses and the 100 target may be parameters, ADR-036), and either ends the hand (`StartAgainAsync` makes a fresh arrangement, alternate dealer) or ends the game at 100.
6. An empty stock ends the hand as a draw.
7. The stored snapshot text holds both hands because state must survive a call; it is never sent to a client. Only the Engine's redacted view for the seat leaves the Manager (Q-06).

### Five-Card Stud (FCS-BR-001 to 005)

1. INT-02 gets an arrangement from Rnd; Eng deals five face-up cards to each of two players.
2. Eng evaluates both hands at once: ranks, kickers and the tie. The view shows hands, ranks and the result (Win or Draw). No betting, no pot.
3. INT-05 starts a new deal.

### Chess (CHS-BR-001 to 008)

1. INT-02 starts the standard position, White to move (the initial layout may be a parameter, ADR-036; the movement logic is code).
2. INT-03 move piece (from, to). Eng checks piece movement, check, castling, en passant, automatic queen promotion.
3. Eng reports check state in the view and result: checkmate (Win), stalemate, fifty-move, repetition, insufficient material (Draw with reason codes).
4. Perft is a test of the Engine against the start position and is not an interaction.

## Revision 0.5.0 changes (2026-12-13)

Abbreviations added: **GSesMgr** `Manager.GameSession`; **BoardEng** and **CardEng** the family contracts of `Engine.BoardGames` and `Engine.CardGames`; **Adapter** the private adapter inside `GameSession.Service`.

### Replacement for every "Manager calls the Engine through the Ifx interface" step (INT-02 to INT-06 and the per-game sequences)

1. GSesMgr selects the family for the game key and calls that family''s own contract (BoardEng or CardEng) with the Engine''s own types.
2. The Adapter, private to GSesMgr, normalizes the family''s results into the session view and action types of `Manager.GameSession.Contract`. It changes no result: the outcome and view content pass through unchanged (SHELL-FR-003; VT-F-03).
3. Engine parameters are constants inside the Engine. If tunable parameters are later wanted, GSesMgr reads the parameter text from `CatAcc.GetGameAsync` and passes it to the Engine start (no provider interface exists).
4. Clients call only `CatMgr` and `GSesMgr` and use the types in their contracts. No Client references an Engine contract (the former IX-09 is withdrawn).

### INT-10 Open the help for a game (UI-FR-006, UI-AC-10, UI-AC-12)

1. From the catalog tile or the help button in the game, the Client calls `CatMgr.GetRulesAsync(gameKey)` (INT-01a), which returns the game''s goal, rules and tips text from `CatAcc` unchanged in meaning.
2. The Client adds its own "how it is played" content (controls for pointer, touch and keyboard) from its own resources and shows the page with sections Goal, Rules, Controls and Tips.
3. Closing the help returns the player to the tile or the game with the session untouched; opening help never calls `GSesMgr` or changes game state.
4. Keyboard and screen-reader reading order and reduced-motion behavior follow INT-07. MAUI and Blazor show the same rules text (INT-08).

### INT-11 First-play prompt and coach marks (UI-FR-006, UI-AC-11)

1. When a game screen opens, the Client reads its own preference store for "help offered" for that game key.
2. If not yet offered, the Client shows the one-time prompt with Open help, Show coach marks and Skip, then records the preference. No component other than the Client is called.
3. Coach marks run over the live board using the Client''s own content; they can be skipped at any step and replayed from the help page (INT-10), which clears the preference for that game only.

### INT-12 Choose a theme or card deck (UI-FR-001, UI-FR-002, UI-AC-01, UI-AC-02)

1. The Client reads and writes its own preference store; the choice is persisted across restarts as a preference, not as game state.
2. The Client re-resolves its art assets (deck, board, pieces, dice) from the chosen theme or deck. The Manager, Engines and Access are not called and no view content, rule, result or accessible name changes.
3. Parity (INT-08) compares the chosen theme or deck state and the rendered names, not pixels.

### Backgammon (later phase)

Backgammon uses INT-01 to INT-08 with the board-game family contract. Dice come from Rnd through GSesMgr, as arrangements do, and the doubling cube offer, take, drop and redouble are values of the Engine''s own action type. Interaction sequences are detailed when the phase starts.
