---
title: Gamer architecture decisions
address: suite/design/decisions
owner: agent/sa
status: draft
version: 0.2.0
last_updated: 2026-12-07
tags: [gamer, design, adr]
---

# Gamer architecture decisions

ADR list for the [system design](system-design.md). Each record has an ID, status, context, decision and consequences. Status `proposed` means SA proposed and awaiting CEO or EA confirmation (the CEO waived independent approval and acts as approver). Status `applied` means the decision implements a CEO decision of 2026-12-07 recorded in the [ontology](../business/ontology.md) Resolutions. Items marked **CEO review** are those the SA chose beyond what the CEO decided. **Revision 0.2.0** applies the CEO ruling of 2026-12-07 that each component owns its own contracts and objects and the CEO input of two separate Resource Access components. History is kept: ADR-001, 003, 004, 005, 006, 007 and 008 are superseded by ADR-022 to ADR-029, and ADR-010, 011, 017, 019 and 020 are amended. Status `superseded` text is retained unchanged for history.

| ID | Title | Status |
| --- | --- | --- |
| ADR-001 | Volatility-based component set | **superseded by ADR-023** |
| ADR-002 | One pure, immutable, synchronous rules engine per game | proposed |
| ADR-003 | Common `IGameRules` contract in Ifx with thin per-engine contract projects | **superseded by ADR-022, ADR-024** |
| ADR-004 | Shared code only through Ifx | **superseded by ADR-022, ADR-025** |
| ADR-005 | Opaque `GameState` and verb-and-operand `GameAction` | **superseded by ADR-024** |
| ADR-006 | `GameView` is the single presentation contract | **superseded by ADR-023, ADR-024** |
| ADR-007 | Shared client-neutral presentation project | **superseded by ADR-027** |
| ADR-008 | Result vocabulary | **superseded by ADR-024** (OQ-04) |
| ADR-009 | Client hosting: MAUI in-process, Blazor Web App interactive server | proposed, **CEO review**, EA to confirm |
| ADR-010 | Randomness through Util.Randomness and deck injection | amended by ADR-026 (OQ-07) |
| ADR-011 | In-memory sessions, discard on leave | amended by ADR-029 (OQ-01, OQ-02) |
| ADR-012 | Hidden information redacted by the engine | applied (OQ-08) |
| ADR-013 | Checkers rules choices | applied and proposed (OQ-10, OQ-11) |
| ADR-014 | Solitaire stuck detection (superseded by ADR-021) | superseded |
| ADR-015 | Chess rules choices and performance approach | applied and proposed (OQ-12, 13, 14) |
| ADR-016 | Gin Rummy rules and scoring model | applied and proposed, **CEO review** (OQ-08, 17, 18) |
| ADR-017 | Coordinates and orientation | amended by ADR-024 (OQ-15) |
| ADR-018 | Five-Card Stud tie and scope | applied (OQ-19) |
| ADR-019 | Naming and code conventions | amended by ADR-023 (standards) |
| ADR-020 | Solution layout exceptions | amended by ADR-027 (E-1 withdrawn) |
| ADR-021 | Solitaire three-pass stock and stuck detection (supersedes ADR-014) | applied (OQ-16), pass counting **PO interpretation, CEO to confirm** |
| ADR-022 | Each component owns its contracts and objects; no suite-local Ifx | proposed, applies the CEO ruling |
| ADR-023 | One Session Manager per game; catalog discovery without a god interface | proposed, **CEO review** |
| ADR-024 | Each Engine owns its contract and objects, including its snapshot | proposed |
| ADR-025 | Card games own their card, deck and hand types | proposed |
| ADR-026 | Deck injection through an Engine-owned deck order and a generic permutation | proposed |
| ADR-027 | Clients own their presentation; E-1 withdrawn | proposed, **CEO review** |
| ADR-028 | Response shape from the universal `vc.Ifx` package | proposed, **CEO decision needed** |
| ADR-029 | Two separate Resource Access components: Catalog (JSON) and GameState | applies CEO input; JSON-state shape **CEO review** |

## ADR-001 Volatility-based component set

- **Status:** superseded by ADR-023 (revision 0.2.0). Retained for history.
- **Context:** Seven requirement documents invite one component per game or screen.
- **Decision:** Decompose by volatility ([system design](system-design.md) section 3): Clients, a Catalog Manager and a Session Manager, six Engines, one Access, one Util and Ifx. No Manager per game.
- **Consequences:** Adding a game touches an Engine, catalog metadata, client presentation and composition only. The Managers stay unchanged.

## ADR-002 One pure, immutable, synchronous rules engine per game

- **Context:** Both clients must agree exactly (SHELL-AC-07). Shell must never decide rules (SHELL-FR-002).
- **Decision:** Each game has exactly one Engine. It is a pure function over immutable state: no I/O, clock, random or static state. Operations are synchronous.
- **Consequences:** Trivially unit testable and reusable by both clients. Long CPU work is bounded by design (Chess perft is a test). Engines are not async, so the `Async` and cancellation rules apply only to Manager and Access operations.

## ADR-003 Common `IGameRules` contract in Ifx with thin per-engine contract projects

- **Status:** superseded by ADR-022 and ADR-024 (CEO ruling: no shared contracts). Retained for history.
- **Context:** The Session Manager must run any game without knowing its types, while the standard requires a `.Contract` project per Engine.
- **Decision:** `IGameRules` lives in `vc.Gamer.Ifx.Games`. Each Engine `.Contract` project declares only `I<Game>RefereeingEngine : IGameRules`, registered under its `GameKey`. The Session Manager depends on `IGameRules`, not on engine contracts.
- **Consequences:** Manager code never changes for a new game. The Engine to Manager dependency stays inside the closed hierarchy because the Manager only sees an Ifx abstraction. Alternative rejected: a Manager referencing six engine contracts.

## ADR-004 Shared code only through Ifx

- **Status:** superseded by ADR-022 and ADR-025. Retained for history.
- **Context:** Card games share cards, grid games share squares. Engines may not call each other.
- **Decision:** Only value primitives (Card, Rank, Suit, Deck, Pile, Square, results, views) are shared, and only through Ifx. Rules, move generation, scoring and hand evaluation stay inside their Engine even when similar (for example run detection in Gin Rummy versus straight detection in Five-Card Stud). Extraction of any further shared logic is an SA decision.
- **Consequences:** Some intentional duplication of rule code; fewer coupling points between games.

## ADR-005 Opaque `GameState` and verb-and-operand `GameAction`

- **Status:** superseded by ADR-024. Retained for history.
- **Context:** Clients and Managers must handle six action shapes through one contract.
- **Decision:** `GameState` is an opaque immutable object owned by the Engine. `GameAction` carries an ontology verb, the acting role and operands built only from `Square`, `CardReference`, `PileReference` and `Choice`. The Engine validates and may reject any action.
- **Consequences:** One Manager operation serves all games. Engines parse their own verbs. Rejection reasons are stable codes from each Engine's rule vocabulary (ontology `game/reject-move`).

## ADR-006 `GameView` is the single presentation contract

- **Status:** superseded by ADR-023 and ADR-024: each Manager owns its session view and parity compares those views. Retained for history.
- **Context:** OQ-06 asks what identical presentation means for piles and hands.
- **Decision:** Engines return a `GameView` containing named regions, tokens, accessible names, turn, status, result, messages and highlights. Clients render only this view. Parity tests compare `GameView` values for identical action sequences, not pixels.
- **Consequences:** SHELL-AC-07 and every `*-AC` parity scenario become view equality tests. Accessible names are authored once, in the Engine, in ontology terms.

## ADR-007 Shared client-neutral presentation project (**CEO review**)

- **Status:** superseded by ADR-027. Retained for history.
- **Context:** Selection state, focus order, announcement text and view mapping would otherwise be written twice.
- **Decision:** `vc.Gamer.Client.Presentation` under `src/client/shared`. It has no UI toolkit types and calls only Manager contracts. It is the layout exception E-1.
- **Consequences:** Both clients differ only in rendering and input. A Client AA owns it. Rejected alternative: duplicating presentation logic per client.

## ADR-008 Result vocabulary

- **Status:** superseded by ADR-024: each Engine and Manager owns its own outcome object (the Win, Draw and Stuck notions stay in the ontology). Retained for history.
- **Context:** OQ-04 differing terminal states: side win, draw, stuck, hand versus game, tie.
- **Decision (PO proposed):** `GameResult` has outcome kind `Win`, `Draw` or `Stuck`, an optional winning role, a game-specific reason code and detail. Solitaire win and stuck have no side. Gin Rummy exposes hand results and cumulative scores in its view; only the game end is a `GameResult` Win. A Five-Card Stud tie is `Draw`.
- **Consequences:** The shell displays the result unchanged (SHELL-FR-003).

## ADR-009 Client hosting (**CEO review**, EA to confirm)

- **Context:** GAM-TR-001 to GAM-TR-003, CEO decision of no persistence and no offline requirement.
- **Decision:** The MAUI client composes Managers and Engines in-process, Windows target first. The Blazor client is a Blazor Web App using interactive server rendering, composed in the web host, with one game-state store per user circuit. Aspire AppHost starts the web host with `ServiceDefaults`; the MAUI launch path is documented, not orchestrated.
- **Consequences:** Engines run in one place for each client and there is no network protocol to design. Hidden Gin Rummy hands never leave the server (ADR-012). Choosing Blazor WebAssembly would move engines to the browser with no design change in Managers, and affects only hosting. The EA owns the final choice.

## ADR-010 Randomness through Util.Randomness and deck injection

- **Status:** amended by ADR-026 (a generic permutation replaces a shared `Deck`).
- **Context:** OQ-07: tests need repeatable decks on both clients.
- **Decision (PO proposed, OQ-07, amended by ADR-026):** `Util.Randomness` supplies a generic permutation through an injectable source: random in production, seeded or fixture in tests. The Session Manager asks for a permutation, wraps it in the Engine's own deck order and passes it to `Start` or the deal operation. Engines never shuffle.
- **Consequences:** Dealing (Solitaire, Gin Rummy, Stud) is deterministic under test. TA owns fixture decks.

## ADR-011 In-memory sessions, discard on leave

- **Status:** amended by ADR-029: the store is `Access.GameState`, not `Access.Sessions`.
- **Context:** OQ-01 and OQ-02, CEO decided.
- **Decision:** `Access.GameState` (ADR-029) keeps state in process memory keyed by an opaque session identifier. Leaving the game to the catalog removes the session without recording a result. Nothing is written to disk. Session state is also removed when a Blazor circuit ends.
- **Consequences:** Persistence stays a contained future change. Idle sessions are bounded by one active session per client instance.

## ADR-012 Hidden information redacted by the engine

- **Context:** OQ-08, CEO decided: Gin Rummy shows a hand-over screen between turns.
- **Decision:** The Gin Rummy Engine owns a hand-over state. After a discard it enters `AwaitingHandOver` and its view contains no cards of either hand and only counts. The `ConfirmHandOver` operation by the incoming player reveals only that role's hand. No other rule is changed by the confirmation.
- **Consequences:** Clients and Managers cannot leak hidden cards, including over a Blazor circuit. A knock or gin reveals both hands for the showdown.

## ADR-013 Checkers rules choices

- **Decision (CEO, OQ-10):** American draughts: men move and capture forward only, kings in all four directions, no flying kings. A draw follows 40 consecutive king-only moves by each side. A move counts as king-only when neither a capture nor a man move occurs. The counter resets on a capture or any man move.
- **Decision (PO proposed, OQ-11):** a man crowned during a capture ends the turn.
- **Decision (SA):** coordinates are A to H, rows 1 to 8, Red on rows 1 to 3 (ADR-017).
- **Consequences:** Mandatory capture and chain rules are engine-internal, tested with CHK-AC-01 to 08.

## ADR-014 Solitaire stuck detection (superseded by ADR-021)

- **Status:** superseded on 2026-12-07 by ADR-021. Retained for history.
- **Context:** CEO decided unlimited recycling and "stuck means no legal move exists". With unlimited recycling a stock draw is always legal while cards remain, so the literal rule can never fire.
- **Decision (SA refinement, withdrawn):** progress-marker detection of stuck across a full pass.
- **Consequences:** None now; the CEO's three-pass limit makes the literal rule workable.

## ADR-015 Chess rules choices and performance approach

- **Decision (CEO, OQ-14):** automatic queen promotion; no underpromotion action.
- **Decision (PO proposed, OQ-12, OQ-13):** fifty-move rule is 50 moves by each side; repetition key is placement, side to move, castling rights and en passant availability; insufficient material is king versus king and king plus one minor versus king; draws are automatic.
- **Decision (SA):** the Engine owns a position history in its own state for repetition and the half-move counter. Legal-move generation approach (mailbox or bitboard) is Detailed Design, within Q-03 and Q-04.
- **Consequences:** Perft (CHS-AC-02) verifies generation. Draw announcement is an Engine outcome of kind Draw with the reason code.

## ADR-016 Gin Rummy rules and scoring model (**CEO review**)

- **Context:** CEO decided: hand-over screen; non-dealer plays first; empty stock ends the hand as a draw; cannot draw own just-discarded card; gin bonus 25; undercut bonus 25; knock win equals deadwood difference; game to 100; no layoff.
- **Decision (PO proposed and SA refinements):**
  - Deadwood is the point total (Ace 1, 2 to 10 pip, face cards 10) of the cards outside the player's best meld arrangement. The Engine computes the arrangement that minimizes deadwood.
  - Deal: 10 cards each, one card turned from the stock starts the discard pile, so the stock holds 31. The dealer alternates each hand and the non-dealer plays first.
  - A turn is a draw followed by a discard. Knock and gin are made with the discard and require deadwood of 10 or fewer, or 0, after it.
  - Scores per hand: knock with knocker deadwood lower than opponent's: knocker scores the difference. Gin: knocker scores 25 plus the opponent's deadwood. Undercut (opponent deadwood strictly lower): opponent scores 25 plus the difference. Equal deadwood: nobody scores.
  - The hand ends as a draw, scoring nothing, when the stock is empty after a turn's discard and nobody knocked or ginned.
  - The game ends when a cumulative score reaches 100; that player wins. Then no layoff or exposed melds exist.
- **Consequences:** The CEO should confirm the gin and undercut totals (bonus plus difference). These are the standard readings of the decided bonuses but were not stated. GIN-AC-01's stock of 32 is read as 31 after the turn-up (ontology `gin-rummy/discard-pile`).

## ADR-017 Coordinates and orientation

- **Status:** amended by ADR-024: there is no shared `Square`; each Engine owns its own square object. The notion and orientation below stay.
- **Decision (PO proposed, OQ-15):** one `Square` primitive (column letter, row number). Tic-Tac-Toe uses A to C with row 1 at the top; Chess uses A to H, ranks 1 to 8 with White at rank 1; Checkers uses A to H and 1 to 8 with Red on rows 1 to 3. Orientation of display is the Engine's `GameView`, not the client's.
- **Consequences:** Clients do not translate coordinates.

## ADR-018 Five-Card Stud tie and scope

- **Decision (CEO, OQ-19):** the game keeps the name Five-Card Stud. Five face-up cards each, no betting, no pot. Equal best hands are a `Draw`.
- **Consequences:** FCS-BR-003's "split the pot" is read as a drawn result. No wagering component is designed.

## ADR-019 Naming and code conventions

- **Status:** amended by ADR-023: Managers are `Catalog` and one `<Game>Session` each; Access `Catalog` and `GameState` (not `Sessions`).
- **Decision:** Root namespace `vc.Gamer`. Projects `<Type>.<Capability>.Contract|Service`. Engine capabilities are gerunds (`<Game>Refereeing`) and only Engines. Managers `Catalog`, `Session`; Access `Sessions`; Util `Randomness`. Interfaces `I<Capability><Type>`. Modules end in `Module`. No underscore-prefixed fields. Async methods end in `Async` with `CancellationToken` last. Constructor order logger, component dependencies, framework dependencies. C# 14 on SDK 11.0.100.
- **Consequences:** Naming is checked by the Architect conformance review and the layout script.

## ADR-020 Solution layout exceptions

- **Status:** amended by ADR-027: E-1 is withdrawn; only E-2 (`src/util`) remains.
- **Decision:** Exceptions E-1 (`src/client/shared`) and E-2 (`src/util`), see [system design](system-design.md) section 5.4.
- **Consequences:** The initializer skill and solution file must include these folders.

## ADR-021 Solitaire three-pass stock and stuck detection

- **Status:** applied. Supersedes ADR-014 (CEO decision of 2026-12-07, OQ-16).
- **Context:** The CEO replaced unlimited recycling with a limit of 3 passes (loops) through the stock. The initial stock run is pass 1. The waste is turned over to recreate the stock after pass 1 and after pass 2. After the 3rd pass is exhausted no recycle is allowed, and the game ends as stuck (lost) when no legal move remains. This makes the literal "stuck means no legal move" rule workable.
- **Decision (PO interpretation, CEO to confirm):**
  - The Engine's state carries a pass counter (1 to 3). The turn-over (`DrawCard` on an empty stock) is allowed only while the counter is below 3; it moves the waste back in reverse order without shuffling and increments the counter.
  - A legal move is a tableau or foundation move, a draw from a non-empty stock, or a recycle while fewer than 3 passes are used. A draw from a non-empty stock is a legal move even when it cannot help, so stuck is detected only when the stock is empty and recycles are exhausted (or the stock and waste are both empty) and no tableau or foundation move exists.
  - The Engine then returns an outcome of kind Stuck with reason `NoLegalMoveAfterThirdPass` and offers a new deal (INT-05). A won position still ends as `Win`.
  - A turn-over after pass 3 is rejected with a stable reason code; the view shows the pass number, stock and waste counts.
- **Consequences:** No progress marker is needed. Tests need fixture decks reaching each pass (TA). The CEO should confirm pass counting; alternative readings (a recycle limit of 3 turn-overs, or drawing counted by cards) change only Engine internals.

## ADR-022 Each component owns its contracts and objects; no suite-local Ifx

- **Status:** proposed; applies the CEO ruling of 2026-12-07. Supersedes ADR-003 and ADR-004.
- **Context:** Revision 0.1 shared `IGameRules`, `GameAction`, `GameState`, `GameView`, `GameResult`, `Card`, `Deck` and `Square` through a suite-local Ifx. That is a god-contract: every game change touches every consumer. Similar vocabulary is not shared volatility (system design section 3).
- **Decision:** Every Client, Manager, Engine, Access and Util owns its contract and its objects, published with its `.Contract` project. A consumer references only the owner's `.Contract`, never copies or re-exports its types, and translates at its own boundary. No `vc.Gamer.Ifx.*` project exists. The one suite-wide convention is the response shape (ADR-028). Shared parts are considered only through Governance `cross-component-reuse`, `ifx-reuse-escalation` and `util-components` at pinned revision 963a687 and are recorded as a separate ADR for CEO decision. Only `Util.Randomness`, which has no business content, qualifies today (ADR-026).
- **Consequences:** Duplication across components (square, card, rank) is accepted over coupling. Each boundary has a mapping, tested for losslessness. The cost is more mapping code; the benefit is that games change independently.
- **Alternatives rejected:** a shared Ifx primitives library; a shared Games contract.

## ADR-023 One Session Manager per game; catalog discovery without a god interface

- **Status:** proposed, **CEO review**. Supersedes ADR-001; replaces the single `ISessionManager`.
- **Context:** One Session Manager over all games needs one game contract (`IGameRules`, `GameAction`, `GameView`), which ADR-022 bans. Session workflow differs by game (Gin Rummy hand-over, Solitaire passes, Checkers chains) and changes per game (V-03).
- **Decision:** `Manager.Catalog` plus `TicTacToeSession`, `CheckersSession`, `ChessSession`, `SolitaireSession`, `GinRummySession` and `FiveCardStudSession`. Each owns operations named for its game's ontology verbs, its own session view, outcome and rejection objects, and calls only its own Engine, `Access.GameState` and (card games) `Util.Randomness`. `Manager.Catalog` reads `Access.Catalog` and knows no Engine or game Manager. Clients choose a game screen from the catalog game key and call that game's Manager. Composition registers all Managers; the catalog-consistency check INT-S1 asserts that availability, registered Managers and client screens agree.
- **Consequences:** Adding a game adds components and one catalog JSON entry; no existing contract changes. Clients carry a per-game screen each. Some workflow is similar across Managers and is deliberately duplicated.
- **Alternatives rejected:** a generic Session Manager with a generic view; a game registry component (a hidden shared contract).

## ADR-024 Each Engine owns its contract and objects, including its snapshot

- **Status:** proposed. Supersedes ADR-005 and ADR-008; amends ADR-017 and ADR-006.
- **Decision:** Each Engine publishes `I<Game>RefereeingEngine` and owns its state, view, outcome, rejection reasons, operands (its own square or card) and a plain-data snapshot object. Operations are the game's verbs plus `Start`, `ViewOf` (Gin Rummy `ViewFor`), `Snapshot` and `Restore`. Engines are pure, immutable and synchronous. Outcome kinds Win, Draw and Stuck remain ontology notions; each Engine expresses them in its own outcome.
- **Consequences:** Engines remain pure (they never call Access); persistence is the Manager's translation through snapshot and restore (system design section 5.4.1). `Restore` validates, so tampered or corrupt stored state cannot produce an illegal position.

## ADR-025 Card games own their card, deck and hand types

- **Status:** proposed.
- **Context:** Solitaire, Gin Rummy and Five-Card Stud each use rank and suit but differ on Ace, melds and ranking.
- **Decision:** Each of the three Engines owns its own card, rank and suit objects, canonical deck order, and hand or pile objects. Managers translate. No Card library exists.
- **Consequences:** Three small duplicated vocabularies; no cross-game coupling. If the CEO later wants one shared card library it must go through the Governance reuse escalation and a new ADR.

## ADR-026 Deck injection through an Engine-owned deck order and a generic permutation

- **Status:** proposed; amends ADR-010 (OQ-07).
- **Decision:** `Util.Randomness` returns a generic `Permutation` (distinct integers 0 to count minus 1) from a random source, a seeded algorithm with a specified stable definition (not `System.Random`), or a fixture. The Session Manager wraps it in the Engine's own `DeckOrder`, a permutation over that Engine's canonical 52-card order. Engines never shuffle. Tests build fixture decks through the Engine's own contract.
- **Consequences:** Util stays business-free and satisfies `util-components`; each Engine remains deterministic. Fixture decks are Engine-specific.

## ADR-027 Clients own their presentation; E-1 withdrawn

- **Status:** proposed, **CEO review**. Supersedes ADR-007; amends ADR-020.
- **Decision:** `Client.Maui` and `Client.Blazor` each own their view models, selection, focus and announcement logic and their map from catalog game key to game screen. There is no `Client.Presentation` and no `src/client/shared`; layout exception E-1 is withdrawn.
- **Consequences:** Presentation logic is written twice (accepted). Parity (SHELL-AC-07) is shown by integration tests comparing each client's rendered state with the Manager's session view, not by shared code.

## ADR-028 Response shape from the universal vc.Ifx package

- **Status:** proposed, **CEO decision needed**.
- **Context:** `contracts-and-public-surface` mandates the Ifx response shape (`Success`, `ErrorsCollection`, `FaultsCollection`). A suite-local Ifx is banned (ADR-022). The pinned vc.Ifx revision d93da50 is not available locally.
- **Decision (SA default):** consume the universal upstream `vc.Ifx` package for the response shape only. It is infrastructure, not suite business vocabulary, and carries no game types.
- **Alternative:** each component declares its own response types with the same shape, avoiding even that dependency but breaking the standard's single shape. CEO to choose; the EA confirms the package is obtainable.

## ADR-029 Two separate Resource Access components: Catalog (JSON) and GameState

- **Status:** applies CEO input of 2026-12-07; the JSON-state shape is **CEO review**. Amends ADR-011.
- **Context:** The CEO allowed the Manager to call a Resource Access component that stores the catalog (the games and their rules) as JSON, and a separate one that stores game state (board, players and so on). Each owns its contracts and objects.
- **Decision:**
  - `Access.Catalog` stores the catalog as a JSON document (embedded resource today): games with key, name, category, sequence, shipped flag, and rules text sections. It parses it into its own `CatalogGame` objects. Read-only at run time. The rules text is display content; no Engine reads it.
  - `Access.GameState` stores one record per session: session key, game key, players, a board JSON document and a revision. It is in-memory and discards on leave. Access never interprets the board JSON. The owning Manager serializes its own snapshot to and from it.
  - Managers call them: the game Manager calls `Access.GameState` (and `Access.Catalog` for its rules text), `Manager.Catalog` calls `Access.Catalog`. Managers translate Access objects to their own. Engines never call Access and remain pure.
- **Consequences:** Catalog format and storage (V-15) and state storage (V-04) change independently. The state record is a typed envelope with an opaque JSON body, so it is not a shared game object. **Alternative for CEO decision:** one state Access per game (each owning a typed board record) gives stricter ownership at the cost of six more components.
