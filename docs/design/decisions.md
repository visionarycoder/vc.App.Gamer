---
title: Gamer architecture decisions
address: suite/design/decisions
owner: agent/sa
status: draft
version: 0.1.1
last_updated: 2026-12-07
tags: [gamer, design, adr]
---

# Gamer architecture decisions

ADR list for the [system design](system-design.md). Each record has an ID, status, context, decision and consequences. Status `proposed` means SA proposed and awaiting CEO or EA confirmation (the CEO waived independent approval and acts as approver). Status `applied` means the decision implements a CEO decision of 2026-12-07 recorded in the [ontology](../business/ontology.md) Resolutions. Items marked **CEO review** are those the SA chose beyond what the CEO decided.

| ID | Title | Status |
| --- | --- | --- |
| ADR-001 | Volatility-based component set | proposed |
| ADR-002 | One pure, immutable, synchronous rules engine per game | proposed |
| ADR-003 | Common `IGameRules` contract in Ifx with thin per-engine contract projects | proposed |
| ADR-004 | Shared code only through Ifx | proposed |
| ADR-005 | Opaque `GameState` and verb-and-operand `GameAction` | proposed |
| ADR-006 | `GameView` is the single presentation contract | proposed |
| ADR-007 | Shared client-neutral presentation project | proposed, **CEO review** |
| ADR-008 | Result vocabulary | proposed (OQ-04) |
| ADR-009 | Client hosting: MAUI in-process, Blazor Web App interactive server | proposed, **CEO review**, EA to confirm |
| ADR-010 | Randomness through Util.Randomness and deck injection | proposed (OQ-07) |
| ADR-011 | In-memory sessions, discard on leave | applied (OQ-01, OQ-02) |
| ADR-012 | Hidden information redacted by the engine | applied (OQ-08) |
| ADR-013 | Checkers rules choices | applied and proposed (OQ-10, OQ-11) |
| ADR-014 | Solitaire stuck detection | applied and proposed, **CEO review** (OQ-16) |
| ADR-015 | Chess rules choices and performance approach | applied and proposed (OQ-12, 13, 14) |
| ADR-016 | Gin Rummy rules and scoring model (empty-stock rule superseded by ADR-021) | applied and proposed, **CEO review** (OQ-08, 17, 18) |
| ADR-017 | Coordinates and orientation | proposed (OQ-15) |
| ADR-018 | Five-Card Stud tie and scope | applied (OQ-19) |
| ADR-019 | Naming and code conventions | proposed (standards) |
| ADR-020 | Solution layout exceptions | proposed |
| ADR-021 | Gin Rummy three-pass stock (supersedes the ADR-016 empty-stock rule) | applied (OQ-17), pass counting **PO interpretation, CEO to confirm** |

## ADR-001 Volatility-based component set

- **Context:** Seven requirement documents invite one component per game or screen.
- **Decision:** Decompose by volatility ([system design](system-design.md) section 3): Clients, a Catalog Manager and a Session Manager, six Engines, one Access, one Util and Ifx. No Manager per game.
- **Consequences:** Adding a game touches an Engine, catalog metadata, client presentation and composition only. The Managers stay unchanged.

## ADR-002 One pure, immutable, synchronous rules engine per game

- **Context:** Both clients must agree exactly (SHELL-AC-07). Shell must never decide rules (SHELL-FR-002).
- **Decision:** Each game has exactly one Engine. It is a pure function over immutable state: no I/O, clock, random or static state. Operations are synchronous.
- **Consequences:** Trivially unit testable and reusable by both clients. Long CPU work is bounded by design (Chess perft is a test). Engines are not async, so the `Async` and cancellation rules apply only to Manager and Access operations.

## ADR-003 Common `IGameRules` contract in Ifx with thin per-engine contract projects

- **Context:** The Session Manager must run any game without knowing its types, while the standard requires a `.Contract` project per Engine.
- **Decision:** `IGameRules` lives in `vc.Gamer.Ifx.Games`. Each Engine `.Contract` project declares only `I<Game>RefereeingEngine : IGameRules`, registered under its `GameKey`. The Session Manager depends on `IGameRules`, not on engine contracts.
- **Consequences:** Manager code never changes for a new game. The Engine to Manager dependency stays inside the closed hierarchy because the Manager only sees an Ifx abstraction. Alternative rejected: a Manager referencing six engine contracts.

## ADR-004 Shared code only through Ifx

- **Context:** Card games share cards, grid games share squares. Engines may not call each other.
- **Decision:** Only value primitives (Card, Rank, Suit, Deck, Pile, Square, results, views) are shared, and only through Ifx. Rules, move generation, scoring and hand evaluation stay inside their Engine even when similar (for example run detection in Gin Rummy versus straight detection in Five-Card Stud). Extraction of any further shared logic is an SA decision.
- **Consequences:** Some intentional duplication of rule code; fewer coupling points between games.

## ADR-005 Opaque `GameState` and verb-and-operand `GameAction`

- **Context:** Clients and Managers must handle six action shapes through one contract.
- **Decision:** `GameState` is an opaque immutable object owned by the Engine. `GameAction` carries an ontology verb, the acting role and operands built only from `Square`, `CardReference`, `PileReference` and `Choice`. The Engine validates and may reject any action.
- **Consequences:** One Manager operation serves all games. Engines parse their own verbs. Rejection reasons are stable codes from each Engine's rule vocabulary (ontology `game/reject-move`).

## ADR-006 `GameView` is the single presentation contract

- **Context:** OQ-06 asks what identical presentation means for piles and hands.
- **Decision:** Engines return a `GameView` containing named regions, tokens, accessible names, turn, status, result, messages and highlights. Clients render only this view. Parity tests compare `GameView` values for identical action sequences, not pixels.
- **Consequences:** SHELL-AC-07 and every `*-AC` parity scenario become view equality tests. Accessible names are authored once, in the Engine, in ontology terms.

## ADR-007 Shared client-neutral presentation project (**CEO review**)

- **Context:** Selection state, focus order, announcement text and view mapping would otherwise be written twice.
- **Decision:** `vc.Gamer.Client.Presentation` under `src/client/shared`. It has no UI toolkit types and calls only Manager contracts. It is the layout exception E-1.
- **Consequences:** Both clients differ only in rendering and input. A Client AA owns it. Rejected alternative: duplicating presentation logic per client.

## ADR-008 Result vocabulary

- **Context:** OQ-04 differing terminal states: side win, draw, stuck, hand versus game, tie.
- **Decision (PO proposed):** `GameResult` has outcome kind `Win`, `Draw` or `Stuck`, an optional winning role, a game-specific reason code and detail. Solitaire win and stuck have no side. Gin Rummy exposes hand results and cumulative scores in its view; only the game end is a `GameResult` Win. A Five-Card Stud tie is `Draw`.
- **Consequences:** The shell displays the result unchanged (SHELL-FR-003).

## ADR-009 Client hosting (**CEO review**, EA to confirm)

- **Context:** GAM-TR-001 to GAM-TR-003, CEO decision of no persistence and no offline requirement.
- **Decision:** The MAUI client composes Managers and Engines in-process, Windows target first. The Blazor client is a Blazor Web App using interactive server rendering, composed in the web host, with one session store per user circuit. Aspire AppHost starts the web host with `ServiceDefaults`; the MAUI launch path is documented, not orchestrated.
- **Consequences:** Engines run in one place for each client and there is no network protocol to design. Hidden Gin Rummy hands never leave the server (ADR-012). Choosing Blazor WebAssembly would move engines to the browser with no design change in Managers, and affects only hosting. The EA owns the final choice.

## ADR-010 Randomness through Util.Randomness and deck injection

- **Context:** OQ-07: tests need repeatable decks on both clients.
- **Decision (PO proposed):** `Util.Randomness` supplies a shuffled `Deck` through an injectable shuffle source: random in production, seeded or fixture in tests. The Session Manager asks for a deck and passes it to `Start` or `Apply`. Engines never shuffle.
- **Consequences:** Dealing (Solitaire, Gin Rummy, Stud) is deterministic under test. TA owns fixture decks.

## ADR-011 In-memory sessions, discard on leave

- **Context:** OQ-01 and OQ-02, CEO decided.
- **Decision:** `Access.Sessions` keeps state in process memory keyed by an opaque session identifier. Leaving the game to the catalog removes the session without recording a result. Nothing is written to disk. Session state is also removed when a Blazor circuit ends.
- **Consequences:** Persistence stays a contained future change. Idle sessions are bounded by one active session per client instance.

## ADR-012 Hidden information redacted by the engine

- **Context:** OQ-08, CEO decided: Gin Rummy shows a hand-over screen between turns.
- **Decision:** The Gin Rummy Engine owns a hand-over state. After a discard it enters `AwaitingHandOver` and its `GameView` contains no cards of either hand and only counts. The `confirm-hand-over` action by the incoming role reveals only that role's hand. No other rule is changed by the confirmation.
- **Consequences:** Clients and Managers cannot leak hidden cards, including over a Blazor circuit. A knock or gin reveals both hands for the showdown.

## ADR-013 Checkers rules choices

- **Decision (CEO, OQ-10):** American draughts: men move and capture forward only, kings in all four directions, no flying kings. A draw follows 40 consecutive king-only moves by each side. A move counts as king-only when neither a capture nor a man move occurs. The counter resets on a capture or any man move.
- **Decision (PO proposed, OQ-11):** a man crowned during a capture ends the turn.
- **Decision (SA):** coordinates are A to H, rows 1 to 8, Red on rows 1 to 3 (ADR-017).
- **Consequences:** Mandatory capture and chain rules are engine-internal, tested with CHK-AC-01 to 08.

## ADR-014 Solitaire stuck detection (**CEO review**)

- **Context:** CEO decided unlimited recycling and "stuck means no legal move exists". With unlimited recycling a stock draw is always legal while cards remain, so the literal rule can never fire.
- **Decision (SA refinement):** the Engine detects stuck when, after a complete pass through stock and waste without any intervening tableau or foundation move, no card exposed in that pass could make a tableau or foundation move, and no tableau or foundation move exists. Stock draws and recycles never count as progress by themselves. The Engine reports `Stuck` and offers a new deal.
- **Consequences:** The state needs a progress marker since the last tableau or foundation move. The CEO should confirm this reading of "stuck". Alternatives: a recycle cap (contradicts the CEO) or manual give-up (new scope).

## ADR-015 Chess rules choices and performance approach

- **Decision (CEO, OQ-14):** automatic queen promotion; no underpromotion action.
- **Decision (PO proposed, OQ-12, OQ-13):** fifty-move rule is 50 moves by each side; repetition key is placement, side to move, castling rights and en passant availability; insufficient material is king versus king and king plus one minor versus king; draws are automatic.
- **Decision (SA):** the Engine owns a position history in `GameState` for repetition and the half-move counter. Legal-move generation approach (mailbox or bitboard) is Detailed Design, within Q-03 and Q-04.
- **Consequences:** Perft (CHS-AC-02) verifies generation. Draw announcement is a `GameResult` of kind `Draw` with the reason code.

## ADR-016 Gin Rummy rules and scoring model (**CEO review**)

- **Context:** CEO decided: hand-over screen; non-dealer plays first; empty stock ends the hand as a draw; cannot draw own just-discarded card; gin bonus 25; undercut bonus 25; knock win equals deadwood difference; game to 100; no layoff.
- **Decision (PO proposed and SA refinements):**
  - Deadwood is the point total (Ace 1, 2 to 10 pip, face cards 10) of the cards outside the player's best meld arrangement. The Engine computes the arrangement that minimizes deadwood.
  - Deal: 10 cards each, one card turned from the stock starts the discard pile, so the stock holds 31. The dealer alternates each hand and the non-dealer plays first.
  - A turn is a draw followed by a discard. Knock and gin are made with the discard and require deadwood of 10 or fewer, or 0, after it.
  - Scores per hand: knock with knocker deadwood lower than opponent's: knocker scores the difference. Gin: knocker scores 25 plus the opponent's deadwood. Undercut (opponent deadwood strictly lower): opponent scores 25 plus the difference. Equal deadwood: nobody scores.
  - The hand ends as a draw, scoring nothing, when the stock is exhausted after the 3rd pass and nobody knocked or ginned (superseding the earlier empty-stock rule, see ADR-021).
  - The game ends when a cumulative score reaches 100; that player wins. Then no layoff or exposed melds exist.
- **Consequences:** The CEO should confirm the gin and undercut totals (bonus plus difference). These are the standard readings of the decided bonuses but were not stated. GIN-AC-01's stock of 32 is read as 31 after the turn-up (ontology `gin-rummy/discard-pile`).

## ADR-017 Coordinates and orientation

- **Decision (PO proposed, OQ-15):** one `Square` primitive (column letter, row number). Tic-Tac-Toe uses A to C with row 1 at the top; Chess uses A to H, ranks 1 to 8 with White at rank 1; Checkers uses A to H and 1 to 8 with Red on rows 1 to 3. Orientation of display is the Engine's `GameView`, not the client's.
- **Consequences:** Clients do not translate coordinates.

## ADR-018 Five-Card Stud tie and scope

- **Decision (CEO, OQ-19):** the game keeps the name Five-Card Stud. Five face-up cards each, no betting, no pot. Equal best hands are a `Draw`.
- **Consequences:** FCS-BR-003's "split the pot" is read as a drawn result. No wagering component is designed.

## ADR-019 Naming and code conventions

- **Decision:** Root namespace `vc.Gamer`. Projects `<Type>.<Capability>.Contract|Service`. Engine capabilities are gerunds (`<Game>Refereeing`) and only Engines. Managers `Catalog`, `Session`; Access `Sessions`; Util `Randomness`. Interfaces `I<Capability><Type>`. Modules end in `Module`. No underscore-prefixed fields. Async methods end in `Async` with `CancellationToken` last. Constructor order logger, component dependencies, framework dependencies. C# 14 on SDK 11.0.100.
- **Consequences:** Naming is checked by the Architect conformance review and the layout script.

## ADR-020 Solution layout exceptions

- **Decision:** Exceptions E-1 (`src/client/shared`) and E-2 (`src/util`), see [system design](system-design.md) section 5.4.
- **Consequences:** The initializer skill and solution file must include these folders.

## ADR-021 Gin Rummy three-pass stock

- **Status:** applied. Supersedes the "empty stock ends the hand as a draw" rule of ADR-016 (CEO decision of 2026-12-07, OQ-17).
- **Context:** The CEO decided that when the stock is exhausted the discard pile except its top card is turned over to form a new stock, allowing 3 total passes (loops) through the deck. The hand ends as a draw only when the stock would be exhausted after the 3rd pass.
- **Decision (PO interpretation, CEO to confirm):**
  - A pass is one full pass through the 52-card deck from the stock. The initial stock of 31 cards after the deal and the first discard is pass 1.
  - At the end of the turn in which the stock empties (after the discard, with no knock or gin), the Engine turns over the discard pile except its top card, in reverse order and without shuffling, to form the stock, and increments the pass counter, up to pass 3.
  - If the stock empties during pass 3 the hand ends as a draw and scores nothing.
  - Because the turn-over is deterministic, no `Deck` is requested from Util.Randomness for it.
  - The restriction against drawing the card a player just discarded is unchanged; the retained top discard remains the available discard draw.
- **Consequences:** `GameState` carries a pass counter (1 to 3). `GameView` shows the pass number, stock count and discard count. A draw is a `GameResult`-style hand result with reason `StockExhaustedAfterThirdPass`. Tests need fixture decks that reach each pass (TA). An alternative reading (pass count based on cards drawn, shuffle on turn-over, or immediate turn-over when the last card is drawn) would change only Engine internals.
