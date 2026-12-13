---
title: Gamer architecture decisions
address: suite/design/decisions
owner: agent/sa
status: draft
version: 0.6.5
last_updated: 2026-12-13
tags: [gamer, design, adr]
---

# Gamer architecture decisions

ADR list for the [[system-design|system design]]. Each record has an ID, status, context, decision and consequences. Status `proposed` means SA proposed and awaiting CEO or EA confirmation (the CEO waived independent approval and acts as approver). Status `applied` means the decision implements a CEO decision of 2026-12-07 recorded in the [[ontology|ontology]] Resolutions. Items marked **CEO review** are those the SA chose beyond what the CEO decided. **Revision 0.2.0** applied the CEO ruling that each component owns its own contracts and objects and the CEO input of two separate Resource Access components. **Revision 0.3.0** applies the CEO Ifx rulings: global interfaces are allowed and business objects are not (ADR-030), storage is always an Access (ADR-031), randomness is a Util (ADR-032), the four evaluations for CEO decision (ADR-033 to ADR-036), two Ifx layers, and null provider defaults. History is kept: ADR-001, 003 to 008 and 023 and 028 are superseded, and ADR-010, 011, 017, 019, 020, 022, 024, 025, 026, 027 and 029 are amended as marked. Status `superseded` text is retained unchanged for history. **Revision 0.4.0 (2026-12-08)** rechecks the ADRs against re-pinned Governance a829ee5: ADR-033 and ADR-036 are marked `conflicts with Governance` with a conforming fallback, ADR-035 is conditional, ADR-034's shape is mandated by Governance, and ADR-037 records the review. No CEO ruling was changed.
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
| ADR-022 | Each component owns its contracts and objects; no suite-local Ifx | proposed, applies the CEO ruling; **"no suite-local Ifx" part amended by ADR-030** |
| ADR-023 | One Session Manager per game; catalog discovery without a god interface | **superseded by ADR-038 (CEO directive)** |
| ADR-024 | Each Engine owns its contract and objects, including its snapshot | proposed; amended by ADR-033 (snapshot is text; contract implements the Ifx interface) |
| ADR-025 | Card games own their card, deck and hand types | proposed; amended by ADR-035 |
| ADR-026 | Deck injection through an Engine-owned deck order and a generic permutation | proposed; amended by ADR-032 and ADR-033 (the arrangement is a list of integers) |
| ADR-027 | Clients own their presentation; E-1 withdrawn | proposed, **CEO review**; amended by ADR-033 (Clients reference Engine types) |
| ADR-028 | Response shape from the universal `vc.Ifx` package | **superseded by ADR-034** |
| ADR-029 | Two separate Resource Access components: Catalog (JSON) and GameState | applies CEO input; JSON-state shape **CEO review**; amended by ADR-031 |
| ADR-030 | Two Ifx layers: universal `vc.Ifx` consumed; suite-local Ifx with strict content rules and null defaults | applies the CEO rulings |
| ADR-031 | Every data store is a Resource Access component, in memory by default | applies the CEO rulings |
| ADR-032 | Randomness is a Util alone, with no Ifx abstraction | applies the CEO ruling (choice recorded), SA choice |
| ADR-033 | One generic Session Manager and a generic Ifx engine interface | proposed, **conflicts with Governance a829ee5; CEO decision needed** |
| ADR-034 | Response envelope and helpers from universal `vc.Ifx` | shape **mandated by Governance**; use of `vc.Ifx` proposed, EA confirms (resolves ADR-028) |
| ADR-035 | Abstract generic pile shape in the suite-local Ifx | proposed, **conditionally conforms (rename to a neutral type); CEO decision needed** |
| ADR-036 | Engine parameters from catalog JSON, rule logic stays in code | catalog-JSON parameters conform; Ifx provider and null default **conflict with Governance a829ee5; CEO decision needed** |
| ADR-037 | Governance a829ee5 conformance review and fallback designs | proposed, records the review |
| ADR-038 | One GameSession Manager, engine families and capability folders | **directed by the CEO**; supersedes ADR-023; Governance conflict open |
| ADR-039 | Fluent 2 presentation and card-deck rendering in the clients | proposed, **CEO decisions needed (deck art, Fluent package)** |

## ADR-001 Volatility-based component set

- **Status:** superseded by ADR-023 (revision 0.2.0). Retained for history.
- **Context:** Seven requirement documents invite one component per game or screen.
- **Decision:** Decompose by volatility ([[system-design|system design]] section 3): Clients, a Catalog Manager and a Session Manager, six Engines, one Access, one Util and Ifx. No Manager per game.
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
- **Decision:** Exceptions E-1 (`src/client/shared`) and E-2 (`src/util`), see [[system-design|system design]] section 5.4.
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

- **Status:** proposed; applies the CEO ruling of 2026-12-07. Supersedes ADR-003 and ADR-004. **Amended by ADR-030:** the ban on any suite-local Ifx is replaced by a restricted suite-local Ifx; the ownership of business objects stands unchanged.
- **Context:** Revision 0.1 shared `IGameRules`, `GameAction`, `GameState`, `GameView`, `GameResult`, `Card`, `Deck` and `Square` through a suite-local Ifx. That is a god-contract: every game change touches every consumer. Similar vocabulary is not shared volatility (system design section 3).
- **Decision:** Every Client, Manager, Engine, Access and Util owns its contract and its objects, published with its `.Contract` project. A consumer references only the owner's `.Contract`, never copies or re-exports its types, and translates at its own boundary. No `vc.Gamer.Ifx.*` project exists. The one suite-wide convention is the response shape (ADR-028). Shared parts are considered only through Governance `cross-component-reuse`, `ifx-reuse-escalation` and `util-components` at pinned revision a829ee5 and are recorded as a separate ADR for CEO decision. Only `Util.Randomness`, which has no business content, qualifies today (ADR-026).
- **Consequences:** Duplication across components (square, card, rank) is accepted over coupling. Each boundary has a mapping, tested for losslessness. The cost is more mapping code; the benefit is that games change independently.
- **Alternatives rejected:** a shared Ifx primitives library; a shared Games contract.

## ADR-023 One Session Manager per game; catalog discovery without a god interface

- **Status:** superseded by ADR-038 (CEO directive). Supersedes ADR-001; replaces the single `ISessionManager`. Retained for history.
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

- **Status:** superseded by ADR-034. Retained for history.
- **Context:** `contracts-and-public-surface` mandates the Ifx response shape (`Success`, `ErrorsCollection`, `FaultsCollection`). A suite-local Ifx is banned (ADR-022). The pinned vc.Ifx revision d93da50 was not available locally at the time (later fetched; see ADR-034).
- **Decision (SA default):** consume the universal upstream `vc.Ifx` package for the response shape only. It is infrastructure, not suite business vocabulary, and carries no game types.
- **Alternative:** each component declares its own response types with the same shape, avoiding even that dependency but breaking the standard's single shape. CEO to choose; the EA confirms the package is obtainable.

## ADR-029 Two separate Resource Access components: Catalog (JSON) and GameState

- **Status:** applies CEO input of 2026-12-07; the JSON-state shape is **CEO review**. Amends ADR-011.
- **Context:** The CEO allowed the Manager to call a Resource Access component that stores the catalog (the games and their rules) as JSON, and a separate one that stores game state (board, players and so on). Each owns its contracts and objects.
- **Decision:**
  - `Access.Catalog` stores the catalog as a JSON document (embedded resource today): games with key, name, category, sequence, shipped flag, and rules text sections. It parses it into its own `CatalogGame` objects. Read-only at run time. The rules text is display content; no Engine reads it.
  - `Access.GameState` stores one record per session: session key, game key, players, a board JSON document and a revision. It is in-memory and discards on leave. Access never interprets the board JSON. The owning Manager serializes its own snapshot to and from it.
  - Managers call them: the game Manager calls `Access.GameState` (and `Access.Catalog` for its rules text), `Manager.Catalog` calls `Access.Catalog`. Managers translate Access objects to their own. Engines never call Access and remain pure.
- **Consequences:** Catalog format and storage (V-15) and state storage (V-04) change independently. The state record is a typed envelope with an opaque JSON body, so it is not a shared game object. **Alternative for CEO decision:** one state Access per game (each owning a typed board record) gives stricter ownership at the cost of six more components. **Amended by ADR-031:** the in-memory store is the default implementation of the Access, and nothing implementing storage lives in Ifx.

## ADR-030 Two Ifx layers: universal `vc.Ifx` consumed; suite-local Ifx with strict content rules

- **Status:** applies the CEO rulings of 2026-12-07 (global interfaces allowed, business objects banned; null provider default allowed; two Ifx layers). Amends ADR-022.
- **Context:** The earlier ruling banned any shared contract. The CEO then allowed global interfaces and business-free generic types, but not business instances, engine behavior or real providers, and directed the use of the upstream `vc.Ifx` as a helper library plus a suite-local Ifx for suite-specific needs. Governance `ifx-reuse-escalation` allows a suite-local Ifx under `src/ifx` that may consume the universal `vc.Ifx`.
- **Decision:**
  1. **Layer 1, universal `vc.Ifx`** (pinned in framework-lock.json at c1cc15a): consumed as a package, never modified. Used for the response envelope (ADR-034) and any fitting helper.
  2. **Layer 2, suite-local Ifx** (`vc.Gamer.Ifx.*`, owned by an Ifx AA): may hold interfaces, abstract generic types parameterised on a component's own types with no business information, technical non-business helpers and envelopes, provider interfaces, and a **null provider** default (no-op or empty behavior, no business content, no real storage). It must not hold business information or instances (suits, colors, ranks, values, rules, outcomes, results), engine behavior or rule evaluation, or any real provider implementation. All real providers (in-memory, JSON and so on) live in Access or Util components. Ifx is never an Engine.
  3. New suite-local candidates beyond ADR-033, 035 and 036 go through `cross-component-reuse` and `ifx-reuse-escalation` and a new ADR.
- **Consequences:** Business objects stay owned by their component (ADR-022, ADR-024). A static scan (VT-S-05) checks that Ifx projects contain no business type, no rule logic and no non-null provider. The Ifx publishes before Engines because they implement its interfaces.
- **Alternatives rejected:** no suite-local Ifx (ADR-022 original); a rich shared Ifx of cards, results and rules.
- **Governance a829ee5 note (ADR-037):** Layer 2 content must meet `architecture-and-vbd-boundaries#ifx-scope`: only "domain-neutral technical capabilities and their technical APIs". "An interface that defines a business operation or a Manager-to-Engine interaction remains a component contract even when every input and output is generic." The rule that Layer 2 may hold "provider interfaces" and a null provider therefore applies to technical providers only; business-operation interfaces are excluded. This narrows the ruling's reading; the ruling text itself is unchanged and the conflicts are ADR-033 and ADR-036.

## ADR-031 Every data store is a Resource Access component, in memory by default

- **Status:** applies the CEO rulings of 2026-12-07. Amends ADR-029 and ADR-011.
- **Decision:** All data stores are Resource Access components even when in memory. `Access.GameState` stores game state (board text, players, revision) and `Access.Catalog` stores the catalog and rules JSON. The default implementation of each is in memory or an embedded resource. A durable store later replaces only the Access service. Ifx holds no storage implementation; the only Ifx provider default is a null provider (ADR-030).
- **Consequences:** Managers never hold state in fields or call `ICache` or `IRepository` from `vc.Ifx` (not used, ADR-034).

## ADR-032 Randomness is a Util alone

- **Status:** applies the CEO ruling (choose one and record); SA choice. Amends ADR-026 and ADR-010.
- **Context:** Options were an Ifx interface with the implementation in a Util, or a Util alone. Only `Manager.Session` consumes randomness and it needs one operation.
- **Decision:** `Util.Randomness` is a Util with its own small contract: random, seeded (a specified stable algorithm, not `System.Random`) and fixture arrangements, each a list of distinct integers 0 to count minus 1. No Ifx abstraction exists. Tests construct the Util in its seeded or fixture form.
- **Consequences:** No extra Ifx declaration. If a second consumer or a pluggable shuffler appears, an Ifx provider interface with a null default can be added by a new ADR.

## ADR-033 One generic Session Manager and a generic Ifx engine interface

- **Status:** proposed, **conflicts with Governance a829ee5 (`docs/implementation-standards/architecture-and-vbd-boundaries.md`, IFX scope); CEO decision needed**. Supersedes ADR-023; amends ADR-024, ADR-026 and ADR-027. The CEO ruling is kept as the baseline until decided.
- **Conflict:** "An interface that defines a business operation or a Manager-to-Engine interaction remains a component contract even when every input and output is generic." (same text in `vc.Ifx` `docs/architecture/root-library-consolidation.md`). `IRefereeingEngine` is a Manager-to-Engine interface, so it is a component contract, not Ifx content, and each Engine would have to publish its own.
- **Conforming fallback F-1 (SA recommendation for conformance):** each Engine publishes its own contract; one `<Game>Session` Manager per Engine (ADR-023 restored), each translating at its boundary. `decomposition#review-boundary-choices` requires showing what independent change each Manager isolates (its session record and mapping, Gin Rummy hand-over, Solitaire pass handling); if none, the SA revises. **F-2 (needs CEO and EA decision):** one `Manager.Session` declaring its own engine port in `Manager.Session.Contract`, with per-game adapters in `Hosting.Composition`.
- **Context:** The CEO judged the 1:1 mapping of a Manager per Engine a smell. Every game runs the same lifecycle (start, apply, view, start again, leave, save and load), so the six Managers would repeat one workflow.
- **Decision:** The suite-local `Ifx.Engines` declares `IRefereeingEngine<TState, TMove, TView, TOutcome>` (declaration only): `ArrangementSize`, `Start(parameters, arrangement)`, `StartAgain(state, arrangement)`, `Apply(state, move)`, `ViewOf(state, seat)`, `OutcomeOf(state)`, `Snapshot(state)` and `Restore(text)`. `Manager.Session` is one generic Manager, `SessionManager<TState, TMove, TView, TOutcome>`, closed per game by composition. Game types stay the Engine's own; nothing in Ifx names a suit, mark, square, result or rule. The interface carries no behavior and the Manager contains no game rule.
- **Consequences:** Adding a game adds an Engine, a catalog row, a registration and screens; no Manager changes. The trade-off: a Client must reference each Engine's `.Contract` for the move and view types, which is a type-only reference (the Client never calls an Engine). Game objects pass through the Manager without translation, so the per-Manager mapping tests disappear and a pass-through test replaces them. Gin Rummy's hand-over is a move value. Players are seat numbers with display names held by the Manager.
- **Fallback if the CEO rejects:** restore six `<Game>Session` Managers over the same Engines (ADR-023), keep the Ifx interface optional, and restore translation at each Manager boundary.
- **Alternatives rejected:** a Manager contract with a verb-and-operand text move and a text view (a god contract, former ADR-005); a runtime game registry.

## ADR-034 Response envelope and helpers from universal `vc.Ifx`

- **Status:** shape **mandated by Governance a829ee5**; use of the `vc.Ifx` package proposed, EA to confirm. Supersedes ADR-028 (resolves it in favor of `vc.Ifx`).
- **Governance:** `architecture-and-vbd-boundaries`: "Component responses carry `Success`, `ErrorsCollection`, and `FaultsCollection`." The shape is no longer a CEO choice; only whether the suite takes the `vc.Ifx` package or an identical local type remains. Re-verified at Ifx c1cc15a: documentation changes only; version prefix 5.0.6 and `net10.0` are unchanged. The record of the artifact actually used (package or source) is required by `framework-adoption` and is an EA action.
- **Context:** The CEO directed use of the pinned `vc.Ifx` as a helper library where its shapes fit. The earlier pin d93da50 was fetched and read, and c1cc15a was fetched afterwards.
- **Decision:** Every component returns `vc.Ifx.Component.ComponentResponse<T>` (`Success`, `ErrorsCollection`, `FaultsCollection`, `Value`); a rejection is `Success = false` with an `Error` whose name is the stable reason code. The suite declares no response type of its own. Other `vc.Ifx` helpers are used only where they fit and never in a way that adds storage or I/O to an Engine; `ICache`, `IRepository`, proxies and providers are not used.
- **Verified at the pin:** package id `vc.Ifx`, version prefix 5.0.6, target frameworks `net10.0` (and windows, android variants), the types and members of `ComponentResponse`, `ComponentResponse<T>` and `Error`, and the packaged analyzers' Engine, Manager and Access rules. **Assumed, not verified:** restore and use of the `net10.0` package from `net11.0` projects, the package feed, no analyzer false positives against this design, and that `Error` fits the stable reason-code model.
- **Consequences:** No suite response type; Engines take a package dependency (so "Engine depends on nothing" becomes "depends on the language runtime, `vc.Ifx` response types and the Ifx interface").
- **Alternative:** each component declares its own response type with the same shape (no package dependency, a deviation from the standard's shared shape).

## ADR-035 Abstract generic pile shape in the suite-local Ifx

- **Status:** proposed, **conditionally conforms to Governance a829ee5; CEO decision needed**. Amends ADR-025. SA recommendation: adopt the minimal form only after the rename.
- **Governance:** `architecture-and-vbd-boundaries#ifx-scope`: "A bounded buffer can have capacity and ordering rules that apply to any element type" and "Use neutral names for technical types and test whether the same API and rules apply in an unrelated business domain." `Pile`, `draw`, `top` and "build from a canonical list plus an arrangement" are card-shaped. **Condition:** rename to a neutral immutable ordered sequence with generic operations, with invariants stated in the Ifx Detailed Design; otherwise the fallback applies.
- **Context:** Three card Engines each need an immutable ordered pile of their own items with draw, add and count, and the same step of applying an arrangement to a canonical list.
- **Decision:** `Ifx.Piles` holds an abstract `Pile<TItem>` (immutable, ordered; count, top, draw, add, and construction from a canonical list plus an arrangement). It has no suit, color, rank or value information. Each Engine owns its card, rank and suit types and its canonical order, and derives its deck and hand from the pile. No `Deck` or `Hand` type with card knowledge is shared.
- **Consequences:** Less duplication of pile mechanics; one more Ifx dependency, and a change to `Pile<TItem>` affects three Engines (so it is kept minimal). Ifx tests use a non-card item type.
- **Fallback if the CEO rejects:** each Engine writes its own pile (ADR-025 as in revision 0.2.0).

## ADR-036 Engine parameters from catalog JSON; rule logic stays in code

- **Status:** catalog-JSON parameters conform; the Ifx provider and null default **conflict with Governance a829ee5; CEO decision needed**. Amends ADR-029.
- **Conflict:** "An interface that defines a business operation or a Manager-to-Engine interaction remains a component contract even when every input and output is generic." `IEngineParametersProvider` returns business decision parameters. **Conforming fallback F-3:** `Access.Catalog` publishes the parameter text in its own contract; `Manager.Session` reads it directly (Manager to Access) and passes it to the Engine start. No Ifx provider and no null default. This matches `data-access-standards#rules` ("An Access component may own storage and retrieval of versioned decision parameters ... The responsible Engine applies the business rules") and builds no rules interpreter.
- **Context:** Scoring values (Gin bonuses 25, target 100), the Solitaire pass limit (3), the Checkers king-only draw count (40) and initial layouts could be tunable without a rebuild. A rules interpreter driven by JSON is out of scope.
- **Decision:** `Access.Catalog` keeps an opaque parameter text per game and never interprets it. `Ifx.Engines` declares `IEngineParametersProvider` with `NullEngineParametersProvider` (empty text) as the default; the real provider is the `Access.Catalog` service, not Ifx. `Manager.Session` passes the text to `Engine.Start`. Each Engine owns the schema, validates it, and falls back to code defaults when the text is empty. Movement tables, move generation, scoring formulas and meld logic stay in code.
- **Consequences:** Parameters are traceable (the catalog JSON is versioned) but changing them changes the rules, so acceptance fixtures must pin the parameter text. Parameters are stored with the snapshot, so a game in progress keeps the values it started with.
- **Fallback if the CEO rejects:** drop the provider and the `parameters` argument; Engines use constants.

## ADR-037 Governance a829ee5 conformance review and fallback designs

- **Status:** proposed; records the review of revision 0.4.0. No CEO ruling is changed.
- **Context:** The suite was re-pinned (Governance a829ee5, Ifx c1cc15a, Agentic 8e1c9e9). New text covers IFX scope and ownership, boundary type inventory, design evidence and Mermaid diagrams.
- **Decision:** Keep every CEO ruling as the baseline. Record each conflict with its quote and a conforming fallback (system design 5.0.3): C-1 ADR-033 (fallback F-1 per-game Managers, alternative F-2), C-2 ADR-036 (fallback F-3 through `Access.Catalog`), C-3 ADR-035 (rename or per-Engine piles). Add the boundary type inventory (5.7) and Mermaid diagrams (5.8). Hold design approval until the CEO decides C-1 to C-3.
- **Boundary review (`decomposition#review-boundary-choices`):** a Manager forwarding to one Engine (applies only under F-1; each Manager must justify its volatility); the Catalog category (a display grouping, not a boundary); repeated card types (accepted duplication, ADR-025, or the neutral sequence of ADR-035).
- **Consequences:** If the CEO adopts F-1, F-3 and the ADR-035 fallback, the suite-local Ifx is empty and not created, ADR-023 is restored, and ADR-033 and ADR-036 become rejected.


## ADR-038 One GameSession Manager, engine families and capability folders

- **Status:** accepted **by CEO directive** (the CEO authorized the change and the naming `GameSession`; not an SA proposal). Supersedes ADR-023. Narrows ADR-033, which stays unaccepted. **Open item:** the engine port below conflicts with Governance a829ee5 (see Governance conflict). No approval or evidence record exists for this change and the host remains unqualified.
- **Context:** ADR-023 sliced components per game: six Session Managers and six Engines. The Managers repeat one workflow (start, act, view, start again, leave) and the Engines share concepts (grids, squares, pieces and turns; cards, decks, hands and piles).
- **Decision:**
  1. **One Manager capability `GameSession`** (`vc.Gamer.Manager.GameSession.Contract` and `.Service`) replaces the six per-game Session Managers. `GameSessionManager` looks the game up through `ICatalogAccess` (Access, because Manager to Manager calls are forbidden), requires it to be shipped, and picks the rule engine from the catalog entry's new `engine` family field plus the game key. Later calls pick the engine by the session record's game key. There is no per-game switch in the Manager or in a Client.
  2. **Engine families.** `Engine.BoardGames` (Tic-Tac-Toe, Checkers, Chess) and `Engine.CardGames` (Solitaire, Gin Rummy, Five-Card Stud; shuffling through `Util.Randomness`). Each family is one capability with `.Contract` and `.Service`. Each game's rules stay in their own namespaces and classes (`...Service.<Game>`, `...Contract.<Game>`) and are tested separately. Engines do not call each other. Family base classes (`BoardGameEngine<TState>`, `CardGameEngine<TState>`) hold only the shared snapshot and randomness plumbing.
  3. **Common engine port.** `IGameEngine` (game key, family, `Start(snapshot)`, `Apply(snapshot, action)`, `ViewOf(sessionId, snapshot)`; snapshots are text) is **owned by `Manager.GameSession.Contract`**, with the abstract `GameAction` and `GameSessionView`. Engines implement it through one adapter per game and the Manager consumes it. Reason: Clients may reference only Manager contracts, so the typed per-game actions and views must live in a Manager contract, and the engines produce them directly. Allowed calls hold: Clients call Managers; the Manager calls Engines and Access; Engine `.Service` projects reference only `Manager.GameSession.Contract` (a contract-only reference), their own capability and Util contracts. The architecture test enforces this.
  4. **Typed client surface.** Per-game typed actions and views remain in the contract. Per-game facades (`manager.TicTacToe()` and so on) give the Clients their old method names over the one `IGameSessionManager`. Blazor pages and MAUI view models inject `IGameSessionManager`.
  5. **Capability folders.** `src\component\<type>\<capability>\<project>\<project>.csproj`, for example `src\component\manager\catalog\vc.Gamer.Manager.Catalog.Service`. Project names are `vc.Gamer.<Type>.<Capability>.<Contract|Service>`.
  6. **Adding a game** means rules in the family, an engine adapter, a catalog entry with its `engine` family, a client screen, and registering the adapter in `GamerModule`.
- **Governance conflict (open, escalate upstream):** Governance a829ee5 states that an interface defining a Manager-to-Engine interaction remains a component contract owned by one component, and rejects a generic manager/engine interface. `IGameEngine` is such an interface (here owned by one Manager contract, not Ifx), and the Engine to Manager contract reference points upward. Escalate upstream for a ruling; upstream repositories were not edited. Fallback if rejected: move `IGameEngine`, `GameAction` and `GameSessionView` into an `Engine.Common.Contract` that no Manager owns, or restore per-game Managers (ADR-023) over the same family engines.
- **Consequences:** One workflow implementation and one test suite for sessions. Engine selection is data. The Manager contract is larger (it carries every game's view and action types). Error names are the reason code strings; error codes are unchanged.
- **Known limits:** Families share only the base-class plumbing so far; shared card, square and piece types are not yet merged across games (each game keeps its own, so the rules remain independent).
- **Alternatives rejected:** keep six Managers (duplicated workflow); one Engine project per family without a port (Manager would need per-game switches); a generic game registry component.


## ADR-039 Fluent 2 presentation and card-deck rendering in the clients

- **Status:** proposed (SA), tracing to the CEO direction of 2026-12-13 in [UI requirements](../business/requirements/ui-look-and-feel.md) (UI-IN-001 to UI-IN-004). Needs CEO decisions on deck art and on the Fluent packages. Presentation only: engines, Managers and contracts are unchanged.
- **Context:** The clients style their own pages (Blazor `app.css` and scoped CSS, MAUI XAML). The CEO wants a Microsoft Solitaire Collection feel, Microsoft Fluent 2, icons and a better experience.
- **Decision:**
  1. **Ownership.** Each client owns its presentation (ADR-027). Tokens, deck rendering and interaction are implemented once per client and checked against each other by the existing parity tests; nothing presentational moves into a Manager or Engine contract.
  2. **Fluent 2 tokens.** Blazor adopts the Fluent UI Blazor library (`Microsoft.FluentUI.AspNetCore.Components` and its icons package), which implements Fluent 2 tokens, controls, light and dark themes. MAUI has no official Fluent 2 control set, so it adopts the Fluent 2 tokens (color ramps, type ramp, spacing, corner radius, elevation, motion durations) as a `ResourceDictionary` with light and dark themes, and uses the Fluent System Icons font (MIT) for glyphs.
  3. **Icons.** One named icon per catalog game and per command (new deal, draw, settings, back), each with an accessible name equal to the existing `aria-label` and `SemanticProperties.Description`.
  4. **Card deck rendering.** A deck is a directory of 52 face PNGs plus `back.png` (480 × 672 each, ratio 1 : 1.4) listed by a `manifest.json` (`cards[]` of `rank`, `suit`, `file`; `decks[]` of `id`, `name`, `directory`, `back`). The deck key is held in client settings. The Blazor client serves the PNGs as static assets and MAUI loads them as images; the layout scales them to the card size. Faces carry the existing card identity (rank, suit) so views and tests do not change.
  5. **Card interaction.** Select-or-drag to move, highlighted legal targets (from the engine's view, never computed in the client), and short deal, draw and move animations that respect the OS reduced-motion setting. Keyboard and screen-reader paths from SHELL-FR-005 stay complete.
  6. **Deck art source (CEO decision 2026-12-13).** Do not copy Microsoft Solitaire Collection artwork or branding; it is copyrighted. The CEO supplied two original decks, created with another agent, in `gamer-playing-card-decks.zip`: **Heritage** (cream face, crimson and gold) and **Midnight** (dark navy face, light blue), 52 faces plus a back each, with a shared `manifest.json`. Both are selectable by deck key; Heritage is the proposed default. Face cards (J, Q, K) carry the rank and suit marks without court artwork. Provenance (CEO, 2026-12-13): generated by ChatGPT (model version and prompts not supplied) a few minutes before supply on 2026-12-13; to be written into the vendored provenance record, which must say it is AI-generated. Gamer is a non-commercial proof of concept for validating the framework, so ownership of the output is not a gating concern. Assets are vendored under each client with a provenance record; none are fetched at runtime. The public-domain [notpeter/Vector-Playing-Cards](https://github.com/notpeter/Vector-Playing-Cards) SVG set is kept as an optional third deck and is not required. Any other deck needs its own licence review.
- **Consequences:** Two new client dependencies on the Blazor side and font and PNG deck assets on the MAUI side; larger client assets (about 1.6 MB per two decks); parity tests extend to the new accessible names and states. No change to Manager, Engine or Access components.
  7. **Board art (CEO supply 2026-12-13).** gamer-board-art.zip holds themed boards in the same two themes, Heritage and Midnight, generated by ChatGPT: chess.png and checkers.png (928x928, 8x8 grid, origin 64,64, 100 px cells, light top-left) and ackgammon.png (1440x928, with a bar and 24 point geometry in the manifest). The manifest carries the grid and point geometry, so clients draw pieces over the art rather than inferring cells. The CEO confirmed on 2026-12-13 that the art is applied (increment UI-5); the earlier "board games unchanged" decision applied to the first cycle only. The CEO also supplied Tic-Tac-Toe boards (`gamer-tic-tac-toe-boards.zip`) and piece art for Chess, Checkers and Tic-Tac-Toe (`gamer-game-pieces.zip`, ChatGPT-generated, per-theme, 256x256 anchored at 128,128, manifest lists game, side and kind). A **Backgammon game was requested** and registered as intake `backgammon.md`; it needs its own engine, so it is a new capability decided in the design, not in this ADR. Backgammon checkers, dice and doubling-cube art were supplied later the same day (`gamer-backgammon-checkers.zip`, `gamer-backgammon-dice.zip`; ChatGPT-generated, per theme, 256x256 anchored at 128,128). Same vendoring and provenance rules as decks.
  8. **Rules and how-to-play (CEO, 2026-12-13).** Each game has a help page and a one-time first-play prompt with coach marks. The "how the game works" text is Catalog data owned by `Access.Catalog` and read through the Catalog Manager contract, so both clients show identical rules; the "how it is played" text and coach marks are client presentation, because they name pointer, touch and keyboard interactions. Backgammon is a later construction phase, not part of the first UI cycle.
- **Open decisions:** acceptance scenarios (PO); Where the Backgammon engine sits (the Board Games family, to confirm in system design). Decided by the CEO on 2026-12-13: Fluent packages as proposed, the two CEO-supplied decks, selectable decks, board games unchanged for now. Board art added later the same day (item 7).
- **Alternatives rejected:** a shared UI project across both clients (conflicts with ADR-027); vector-only art (the CEO's decks are PNG at 480 × 672, which is adequate for card sizes in these clients; revisit if cards must render much larger); computing legal targets in the client (breaks the engine as the sole rules authority).


## ADR-040 Re-resolution of ADR-033, ADR-035 and ADR-036 against Governance a28c9b7

- **Status:** proposed (SA), **CEO decision needed**. Rechecks the three open conflicts of ADR-037 against Governance `a28c9b7` (Framework `db59305`). Governance #44 (`9b17787`, "Clarify component ownership and design boundaries") changed the rules these ADRs depend on. Nothing here is approved.
- **What changed upstream (quoted from `a28c9b7`):**
  - `contracts-and-public-surface` 1.2.3: "When several Engine implementations supply one capability, the approved System Design identifies one owning component and AA for the public contract. Record the shared volatility and why the implementations can substitute for one another. When the Engines own independent rules, keep their public contracts distinct. The Manager can normalize their results behind a private adapter without changing Engine contract ownership."
  - `architecture-and-vbd-boundaries` 1.6.4: a technical provider is "for a capability such as time, telemetry, or transport. A supplying component owns its business operations and payloads." A null or fixed default is allowed only "when the technical contract permits it and the caller can safely proceed without the provider's normal effects". The earlier rule that a Manager-to-Engine interface remains a component contract is unchanged.
  - `decomposition` 1.0.3: "When the rules change independently, preserve their separate ownership and record why the apparent duplication is intentional. A stateless algorithm that satisfies the IFX scope test may live in the appropriate technical capability."
- **Built state (checked 2026-12-13):** no suite-local Ifx project exists; there is no shared `Pile<T>` and no engine parameters provider in `src`. The one engine port is `IGameEngine` in `Manager.GameSession.Contract` (ADR-038), and `Engine.BoardGames.Service` and `Engine.CardGames.Service` reference that Manager contract, an upward reference. So ADR-035 and ADR-036 are already built on their fallbacks, and ADR-033 as superseded by ADR-038 is the real open item.

### Decision 1: engine port (ADR-033, ADR-038)

| Option | What it is | Fit with a28c9b7 | Cost |
| --- | --- | --- | --- |
| A | Keep as built: `IGameEngine` owned by `Manager.GameSession.Contract`; Engines reference it | Conflicts. It is a Manager-to-Engine interaction owned by the Manager, and Engines point up at a Manager | None now; a known violation |
| **B (recommended)** | Each Engine family owns its public contract: `Engine.BoardGames.Contract` and `Engine.CardGames.Contract` declare the family engine port and keep distinct per-game types. `GameSession.Service` normalizes both behind a private adapter into the client-facing views and actions in `Manager.GameSession.Contract` | Conforms. One owning component per shared capability, distinct contracts for independent rules, Manager normalizes privately, no upward reference | Mapping code in the Manager adapter (the translation ADR-033 wanted to avoid); the board and card families do not share a port, so there are two adapters |
| C | Restore per-game Managers over the family Engines (ADR-023, fallback F-1) | Conforms | Six Managers repeat one workflow; the CEO judged this a smell, and each Manager must justify its own volatility |
| D | New `Engine.Common.Contract` owning one port for both families (ADR-038 fallback) | Possible, but the System Design must show one shared volatility across board and card rules and that they substitute for each other, which does not hold | A contract-only component with no behavior |

Recommendation: **B**. It keeps the CEO's single GameSession Manager (ADR-038 point 1) and the engine families, and removes the upward dependency. Required System Design record: shared volatility within each family and why its games can substitute for one another, and why the two families cannot.

### Decision 2: shared pile (ADR-035)

Options: (a) a suite-local `Pile<TItem>` in `Ifx.Piles`; (b) per-Engine or per-family piles with the duplication recorded as intentional; (c) propose a neutral ordered-sequence type to `vc.Ifx` through the IFX reuse workflow.

Recommendation: **(b)**, which is what is built. The three card games' rules change independently, so `decomposition` says to preserve separate ownership and record why the duplication is intentional. Hold (c) until a second real consumer needs it. ADR-035 becomes rejected and the suite-local Ifx stays unnecessary.

### Decision 3: engine parameters (ADR-036)

Options: (a) `IEngineParametersProvider` with a null default in a suite-local Ifx; (b) `Access.Catalog` publishes the parameter text in its own contract and `GameSession.Service` passes it to the Engine start (fallback F-3); (c) constants in code only.

Recommendation: **(b)** when tunable parameters are wanted, otherwise **(c)** until then, which is what is built. (a) fails: the parameters are business decision values, not a technical capability, and a null default would silently change the rules, so the caller cannot safely proceed without the provider. ADR-036 becomes rejected in its Ifx form; the catalog-JSON parameters part remains conformant under `data-access-standards`.

### Consequences if the CEO adopts B, (b) and (b) or (c)

- The suite-local Ifx receives none of the three candidates. **Superseded in part by the CEO on 2026-12-13:** the suite-local Ifx is still created, empty of business content, as a default part of the system design once the initial design is complete (system design 10.5); the universal `vc.Ifx` is read-only (ADR-030, ADR-034). ADR-033, ADR-035 and the Ifx part of ADR-036 become rejected; ADR-038 is amended by Decision 1.
- Follow-up work, none started: move the engine port into the two family contracts, add the Manager adapter and update the architecture test and the contract tests. This needs the `planned` gate.
- **Ifx artifact record:** Governance expects the consumed artifact version, source revision and digest to be recorded (exact document not yet cited; verify before relying on this). The suite uses `vc.Ifx` 0.5.1 from a local feed (`nuget.config`, `ifx-local`, an absolute machine path) packed from pinned source `df1f7d0`; no digest is recorded yet. This is an EA action and is open.


### CEO decisions on ADR-040 (2026-12-13)

The CEO answered "yes" to adopting the recommendations. Recorded as **accepted, pending the `planned` gate for the code changes**:

1. Engine port: **Option B**. Each Engine family owns its public contract; `GameSession.Service` normalizes behind a private adapter. ADR-038 is amended accordingly (its Manager-owned `IGameEngine` is superseded).
2. ADR-035 is **rejected**: per-Engine piles, duplication intentional.
3. ADR-036 is **rejected** in its Ifx form: constants now; `Access.Catalog` publishes tunable parameters only when wanted.
4. The role-combination `waiver.json` is **not required to proceed** (the delivery gate is inactive until the first scope and delivery artifacts exist), so it is deferred until then. The suite keeps the prose waiver in `status.md`.
