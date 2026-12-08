---
title: Gamer system design
address: suite/design/system-design
owner: agent/sa
status: draft
version: 0.2.0
last_updated: 2026-12-07
tags: [gamer, design, system-design, vbd]
---

# Gamer system design

SA System Design for the seven-game Gamer suite, following the pinned Governance method (`method/system-design`: requirements-analysis, volatility-analysis, decomposition, structure, composition, design-validation) and the implementation standards `architecture-and-vbd-boundaries`, `contracts-and-public-surface`, `solution-and-project-organization` and `util-components`. Draft. The CEO waived independent SA approval and acts as Scribe and auditor for this repository ([status](../plan/status.md)); no Scribe receipt exists.

**Revision 0.2.0 applies the CEO ruling of 2026-12-07:** each component owns its own contracts and its own objects. God-objects and global or shared contracts are banned. Revision 0.1.0 had a suite-local Ifx (`Ifx.Games`, `Ifx.Cards`, `Ifx.Grids`, `Ifx.Responses`) and a common `IGameRules` contract; both are removed (ADR-022 to ADR-029 supersede ADR-001, 003 to 008, 017, 019, 020 as marked in [decisions](decisions.md)).

Companion documents: [interactions](interactions.md) (composition), [decisions](decisions.md) (ADR-nnn), [validation](validation.md) (design validation and requirement traceability), [verification design](verification-design.md) (TA).

**Approval:** CEO approval of this revision is pending. CEO: ______ Date: ______

## 1. Inputs and ontology status

| Input | Revision | State |
| --- | --- | --- |
| [Ontology](../business/ontology.md) (domains shell, game, cards, tic-tac-toe, checkers, chess, solitaire, gin-rummy, five-card-stud) | 0.4.0, entries at revision 1 | **Draft, not approved.** No digest exists. This design cites entries by address and revision 1 and is not approvable until the CEO approves the ontology. |
| [Requirements inventory](../business/requirements-inventory.md) and seven requirement documents | 0.2.2 and drafts 0.1.x | Draft; originals preserved. |
| CEO decisions of 2026-12-07 | Ontology Resolutions, plus the ownership ruling | Applied (OQ-01, 02, 08, 10, 14, 16, 17, 18, 19; component ownership). |
| PO proposed resolutions | Ontology Resolutions | Applied provisionally (OQ-03 to 07, 09, 11 to 13, 15, 20). |
| Technology | `global.json` SDK 11.0.100, `rollForward: latestFeature`, no prerelease | Applied. C# language version 14 is pinned explicitly in the build props. |
| Pinned upstream | Governance 963a687, Ifx d93da50, Agentic eae0aa4 | Read-only. The suite creates no Ifx project (ADR-022). The Ifx revision d93da50 was not found locally (ADR-028). |

## 2. Requirements analysis

Behavior is the seven requirement documents. No requirement is edited here. Architectural pressure found:

1. **Six unrelated rule sets and a shell.** Each game's rules, interaction vocabulary and view differ; the catalog must show them all (SHELL-FR-001 to 003, GAM-IN-002).
2. **Two clients, one behavior.** Identical results, boards, piles and rejection reasons on MAUI and Blazor (GAM-TR-001, GAM-TR-002, every `*-AC` parity scenario).
3. **Chance and hidden information.** Shuffling repeatable in tests (OQ-07). Gin Rummy hands private on a shared device (OQ-08).
4. **Discard on leaving, no persistence, no offline requirement** (OQ-01, OQ-02).
5. **Accessibility for every game** by keyboard and screen reader without color alone (SHELL-FR-005, TTT-BR-008, OQ-20).
6. **Traceability** (GAM-IN-001): every requirement ID resolves to a component and an interaction ([validation](validation.md)).
7. **Chess move generation cost** (CHS-AC-02 perft) is the one real performance pressure (U-1).
8. **Ownership ruling:** no shared contracts or objects between components; consumers translate at the boundary.

The design does not decompose by feature, screen or use case. A rule set is decomposed because it is an independent volatility (section 3), not because it is a feature.

## 3. Volatility analysis

Volatility ordering: Client > Manager > Engine > Access. Similar vocabulary is not a shared volatility. Card games all say rank and suit but Ace is low in Solitaire foundations, low in Gin Rummy runs, and high or low only in a Five-Card Stud straight; sharing a card type would couple three independent rule sets (ADR-025).

| ID | Volatility (what may change) | Why independent | Existing boundary? | Containing boundary |
| --- | --- | --- | --- | --- |
| V-01 | UI toolkit, form factor and rendering: MAUI, Blazor, future Android, iOS, macOS, theming, localization | Highest rate of change | None | **Clients** (each owns its view models; ADR-027) |
| V-02 | The set of games, their category, order and availability (additive per shell document) | Games are added without changing other games | None | **Manager.Catalog**, with **Access.Catalog** hiding where the listing comes from |
| V-03 | How a player's session with one particular game progresses: start, turn flow, restart, hand-over, leave, and what the session view shows | Differs by game (Gin hand-over, card dealing, chain captures) and is expected to change per game | None | One **Manager per game** (`<Game>Session`): `TicTacToeSession`, `CheckersSession`, `ChessSession`, `SolitaireSession`, `GinRummySession`, `FiveCardStudSession` |
| V-04 | Where and how game state (board, players, piles, hands) is stored: process memory today, durable store later (explicitly deferred scope) | OQ-01 and OQ-02 may be revisited | None | **Access.GameState** (CEO input: a separate Resource Access for game state) |
| V-05 to V-10 | Rules of one game each: Tic-Tac-Toe, Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud (including pending variants: pass counting, scoring, promotion, betting) | Each rule set changes independently | None | One **Engine** per game (`<Game>Refereeing`), each pure, each with its own contract and objects |
| V-11 | Randomness source: random in production, seeded or fixture in tests, a future audited shuffler | Determinism needed by tests on both clients (OQ-07) | None | **Util.Randomness** (generic, no business content) |
| V-12 | Hidden-information policy per game (what a viewer may see) | Private-hand rules belong to the game rules | None | The owning **Engine**'s view; the **Manager** passes only what the engine returns |
| V-13 | Hosting and orchestration: Aspire AppHost, Blazor hosting model, MAUI targets | Infrastructure choices vary independently of behavior | None | **Hosting** projects |
| V-14 | Accessibility presentation: announcement wording, focus order, non-color cues | Changes with assistive technology and platform | None | Each **Client** (verified against TA-owned wording patterns) |
| V-15 | Storage and format of the catalog: the list of games and their rules, held as JSON documents (CEO input) | The list and the rules text change at every game release | None | **Access.Catalog** |

Rejected boundaries: a boundary per use case or per screen; a shared "game rules" or "card" library (a similarity, not a volatility; couples games; ADR-022, ADR-025); a single Session Manager with a lowest-common-denominator game contract (a god contract that every game change would touch; ADR-023); a shared presentation project for the two clients (ADR-027); a generic rules Util (business content).

## 4. Decomposition

### 4.1 Component inventory

Component types follow `architecture-and-vbd-boundaries`. Engine capabilities are gerunds and no other type is. Project names follow `<Type>.<Capability>.Contract` and `.Service` under the root namespace `vc.Gamer`. Interfaces follow `I<Capability><Type>`. **Every component owns the contract and objects listed for it in section 5.**

| Address | Type | Capability | Volatility | Responsibility | Owner |
| --- | --- | --- | --- | --- | --- |
| `suite/component/client/maui` | Client | `vc.Gamer.Client.Maui` | V-01, V-14 | MAUI desktop client (Windows first): catalog and a screen per game | Client AA |
| `suite/component/client/blazor` | Client | `vc.Gamer.Client.Blazor` | V-01, V-14 | Blazor Web App client: catalog and a screen per game | Client AA |
| `suite/component/manager/catalog` | Manager | Catalog | V-02 | Lists games with category and availability | Manager AA |
| `suite/component/manager/tic-tac-toe-session` | Manager | TicTacToeSession | V-03 | Tic-Tac-Toe session use cases | Manager AA |
| `suite/component/manager/checkers-session` | Manager | CheckersSession | V-03 | Checkers session use cases | Manager AA |
| `suite/component/manager/chess-session` | Manager | ChessSession | V-03 | Chess session use cases | Manager AA |
| `suite/component/manager/solitaire-session` | Manager | SolitaireSession | V-03 | Solitaire session use cases, including the deal | Manager AA |
| `suite/component/manager/gin-rummy-session` | Manager | GinRummySession | V-03, V-12 | Gin Rummy session use cases, deal, hand-over flow | Manager AA |
| `suite/component/manager/five-card-stud-session` | Manager | FiveCardStudSession | V-03 | Five-Card Stud session use cases, including the deal | Manager AA |
| `suite/component/engine/tic-tac-toe-refereeing` | Engine | TicTacToeRefereeing | V-05 | Tic-Tac-Toe rules | Engine AA |
| `suite/component/engine/checkers-refereeing` | Engine | CheckersRefereeing | V-06 | American checkers rules | Engine AA |
| `suite/component/engine/chess-refereeing` | Engine | ChessRefereeing | V-07 | Standard chess rules | Engine AA |
| `suite/component/engine/solitaire-refereeing` | Engine | SolitaireRefereeing | V-08 | Klondike draw-one rules, three-pass stock (ADR-021) | Engine AA |
| `suite/component/engine/gin-rummy-refereeing` | Engine | GinRummyRefereeing | V-09, V-12 | Gin Rummy rules, scoring, hand-over redaction | Engine AA |
| `suite/component/engine/five-card-stud-refereeing` | Engine | FiveCardStudRefereeing | V-10 | Deal, hand ranking, showdown | Engine AA |
| `suite/component/access/catalog` | Access | Catalog | V-15 | Resource Access that stores the catalog as JSON: the list of games and their rules (display text). Read-only at run time | Access AA |
| `suite/component/access/game-state` | Access | GameState | V-04 | Separate Resource Access that stores game state (board, players and so on) per session as JSON; in memory today | Access AA |
| `suite/component/util/randomness` | Util | `vc.Gamer.Util.Randomness` | V-11 | Seeded, fixture and random permutations | Util AA |
| `suite/component/hosting/composition` | Hosting | `vc.Gamer.Hosting.Composition` | V-13 | The composition root: registers every component module for both clients and tests | DevOps AA |
| `suite/component/hosting/apphost` | Hosting | `vc.Gamer.Hosting.AppHost` | V-13 | Aspire AppHost | DevOps AA |
| `suite/component/hosting/servicedefaults` | Hosting | `vc.Gamer.Hosting.ServiceDefaults` | V-13 | Telemetry, health and resilience defaults for the web host | DevOps AA |

Application Architect owners are roles; the PM assigns them. Each component has exactly one durable AA for Detailed Design and publishes its own contract.

The system has two Resource Access components and they are separate (ADR-029): `Access.Catalog` stores the catalog (games and their rules) as JSON, and `Access.GameState` stores game state. Neither reaches an external service (no accounts or network per CEO decisions): the catalog JSON ships with the application as an embedded resource, and game state is held in process memory and discarded on leaving (OQ-01, OQ-02). Each exists to contain its own volatility (V-15, V-04). **Engines remain pure:** they never call Access, and the rules text held in the catalog is display content only; no engine reads it, and no rule is executed from JSON.

### 4.2 Engine rules

1. **One pure rules engine per game**: no I/O, clock, random source, static mutable state or UI types. Output depends only on inputs; state is immutable.
2. An Engine calls no other component. It depends on nothing but the language runtime and, for the response shape, the universal `vc.Ifx` package (ADR-028).
3. Every Engine owns its own contract, state, view, outcome and rejection reasons, and its own copies of the primitives it needs (square, card, deck, hand). Two engines never share a type.
4. A new game is a new Engine, a new Session Manager, a catalog row, and client screens. No other game's contract changes.

## 5. Structure

### 5.1 Allowed dependency direction (closed hierarchy)

| Caller | May call |
| --- | --- |
| Client (MAUI, Blazor) | `Manager.Catalog` and the six `<Game>Session` Manager contracts |
| Manager.Catalog | `Access.Catalog` |
| `<Game>Session` Manager | Its own game's Engine contract only; `Access.GameState`; `Access.Catalog` (only to read its own game's rules text for the rules view); `Util.Randomness` (card games) |
| Engine | Nothing in the suite |
| Access | Nothing in the suite |
| Any | Any Util |

No Client to Engine or Access. No Engine to Engine. No Manager to Manager. A consumer references only the owning component's `.Contract` project, never its `.Service`, and never copies its types.

### 5.2 Ownership and translation

- Each component's `.Contract` project holds its interface, requests, responses, objects, enumerations and reason codes. Nothing else is public.
- A consumer translates at the boundary: the Manager maps its own request into the Engine's contract objects, and maps the Engine's view and outcome into its own session view and outcome; the Client maps the Manager's view into its own view model. Translation is mechanical and unaltered (SHELL-FR-003: the shell neither alters nor hides a result); a test per Manager proves each mapping is lossless.
- Duplication is accepted over coupling. Not shared: result, move or action, view, card, rank, suit, deck, hand, square, player or role, rejection, response-of-a-game types.
- The only suite-wide convention is the response shape (`Success`, `ErrorsCollection`, `FaultsCollection`) required by `contracts-and-public-surface`. It comes from the universal upstream `vc.Ifx` package, not from a suite-local library (ADR-028, CEO decision).

### 5.3 Contracts by component

Members are fixed in each component's Detailed Design by its AA. This is the owned vocabulary. Names use ontology terms at revision 1.

| Component | Contract (own operations) | Owned objects |
| --- | --- | --- |
| Manager.Catalog | `ListGamesAsync(ct)` | `CatalogEntry` (game key, name, category, availability, planned sequence), `GameCategory` |
| Access.Catalog | `ListGamesAsync(ct)`, `GetGameAsync(gameKey, ct)` (the JSON catalog document is parsed inside Access) | `CatalogGame` (key, name, category, sequence, shipped flag, `RulesText` sections: heading and paragraphs), `CatalogRulesSection` |
| Access.GameState | `CreateAsync(gameKey, state, ct)`, `ReadAsync(sessionKey, ct)`, `ReplaceAsync(sessionKey, state, ct)`, `RemoveAsync(sessionKey, ct)` | `GameStateRecord` (`SessionKey`, `GameKey`, `Players` list of `StatePlayer` name and seat, `Board` JSON document text written and read by the owning Manager and never interpreted by Access, `Revision` counter for stale-write rejection), `StatePlayer`, `SessionKey` |
| Util.Randomness | `CreatePermutation(count)`, `CreateSeededPermutation(count, seed)` | `Permutation` (a list of distinct integers 0 to count minus 1) |
| Engine `TicTacToeRefereeing` | `Start`, `StartAgain(state)`, `PlaceMark(state, mark, cell)`, `ViewOf(state)`; every Engine also has `Snapshot(state)` and `Restore(snapshot)` (section 5.4.1) | `TicTacToeState`, `TicTacToeMark`, `TicTacToeCell`, `TicTacToeView`, `TicTacToeOutcome`, `TicTacToeRejection` |
| Engine `CheckersRefereeing` | `Start`, `StartAgain`, `MovePiece(state, from, to)`, `ViewOf` | `CheckersState`, `CheckersSquare`, `CheckersPiece` (man or king), `CheckersSide`, `CheckersView`, `CheckersOutcome`, `CheckersRejection` |
| Engine `ChessRefereeing` | `Start`, `StartAgain`, `MovePiece(state, from, to)` (queen promotion automatic), `ViewOf` | `ChessState`, `ChessSquare`, `ChessPiece`, `ChessSide`, `ChessView`, `ChessOutcome`, `ChessRejection` |
| Engine `SolitaireRefereeing` | `Start(deckOrder)`, `StartAgain(state, deckOrder)`, `DrawCard(state)`, `MoveCards(state, source, destination)`, `ViewOf` | `SolitaireState`, `SolitaireCard`, `SolitaireDeckOrder` (a permutation of the engine's canonical 52-card order), `SolitaireView`, `SolitaireOutcome`, `SolitaireRejection` |
| Engine `GinRummyRefereeing` | `Start(deckOrder)`, `StartNextHand(state, deckOrder)`, `DrawCard(state, source)`, `Discard(state, card)`, `Knock(state, card)`, `Gin(state, card)`, `ConfirmHandOver(state, player)`, `ViewFor(state, viewer)` | `GinRummyState`, `GinRummyCard`, `GinRummyDeckOrder`, `GinRummyHand`, `GinRummyPlayer`, `GinRummyView` (redacted per viewer), `GinRummyHandOutcome`, `GinRummyGameOutcome`, `GinRummyRejection` |
| Engine `FiveCardStudRefereeing` | `Start(deckOrder)`, `StartAgain(state, deckOrder)`, `ViewOf` | `FiveCardStudState`, `FiveCardStudCard`, `FiveCardStudDeckOrder`, `FiveCardStudHand`, `FiveCardStudRank`, `FiveCardStudView`, `FiveCardStudOutcome` |
| Manager `<Game>Session` | Game-specific, asynchronous operations in ontology terms, for example `StartSessionAsync(ct)`, `PlaceMarkAsync(sessionId, cell, ct)`, `StartAgainAsync`, `GetViewAsync`, `LeaveSessionAsync`. Card games add `DrawCardAsync`; Gin Rummy adds `DiscardAsync`, `KnockAsync`, `GinAsync`, `ConfirmHandOverAsync`, `StartNextHandAsync`; Solitaire adds `MoveCardsAsync`; board games add `MovePieceAsync` | `<Game>SessionView`, `<Game>SessionOutcome`, `<Game>SessionRejection` and the game's own operand objects (cell, square, card, pile reference) |

Operation conventions that are not shared types: Engines are synchronous and pure (CPU-bound, no I/O, no cancellation token); Manager, Access and Catalog operations are asynchronous, end in `Async` and take `CancellationToken` last. Every operation returns the response shape. A rejected action is `Success = false` with an error holding a stable reason code and display text (ontology `game/reject-move`), the session unchanged, and the Manager returns the unchanged view with it. Each Engine's `deckOrder` is a permutation of that engine's own canonical card order, defined in its Detailed Design (rank within suit within suit order). The Engine never shuffles.

### 5.4 How the shell discovers games without a god interface

1. **Catalog** is data owned by `Access.Catalog`: a JSON document of games (key, display name, category, planned sequence, shipped flag) and their rules text, parsed inside Access into its own `CatalogGame` objects. `Manager.Catalog` turns the list into its own `CatalogEntry` list, marking unshipped games unavailable. It knows nothing about engines or session Managers. The catalog holds descriptive rules text for display (the rules view, SHELL-FR and per-game rules requirements); it is never executed and no Engine reads it.
2. Each **Client** owns a screen per game keyed by the catalog game key and a reference to that game's own Manager contract. Selecting an available entry opens that game's screen, which calls that game's `<Game>Session` Manager. A catalog entry that is available but has no screen in a client is shown as unavailable by that client (tested by the catalog-consistency scenario INT-S1).
3. Each **Session Manager** invokes **its own game's Engine through that Engine's own contract only**, and persists and reloads game state through `Access.GameState`. No Manager sees another game's Engine.
4. **Hosting.Composition** registers each Engine, Manager and Access in the dependency container for both clients and tests. It adds no contract of its own.
5. Adding a game: its Engine and Manager (new components), one entry in the catalog JSON, one screen per client, one registration. No existing contract changes.

### 5.4.1 Game state persistence and Engine purity

Engines stay pure and never call Access. The Manager is the only caller of `Access.GameState` for its game and does this translation at its boundary:

1. **Save.** After an Engine call succeeds, the Manager asks the Engine for its own `Snapshot(state)`, a plain-data object (board or piles, players, turn, counters, deck remainder) owned by the Engine. The Manager maps it to its own `<Game>SessionSnapshot`, serializes that to JSON text, and sends it as `GameStateRecord.Board` with the players to `Access.GameState` (`CreateAsync` or `ReplaceAsync`).
2. **Load.** The Manager reads the record, deserializes its own snapshot, maps it to the Engine's snapshot object, and calls the Engine's `Restore(snapshot)`, which validates it and returns an engine state or a rejection. Access never interprets the JSON, so it never needs a game's types.
3. Every Engine therefore adds `Snapshot(state)` and `Restore(snapshot)` to its own contract, and its own snapshot object. This does not share any type; the JSON shape is the Manager's own and is versioned by the Manager.
4. The record `Revision` rises on each replace; a stale replace is rejected by Access (second window, double submit).
5. Discard on leaving (OQ-01) is `Access.GameState.RemoveAsync`; nothing outlives the process (OQ-02). A future durable store changes only `Access.GameState`.

### 5.5 Project layout

Default .NET suite layout applies with `vc.Gamer.slnx` at the root and solution folders matching physical paths.

```text
docs/docs.csproj
src/client/desktop/vc.Gamer.Client.Maui
src/client/web/vc.Gamer.Client.Blazor
src/component/manager/vc.Gamer.Manager.Catalog.{Contract,Service}
src/component/manager/vc.Gamer.Manager.<Game>Session.{Contract,Service}   six games
src/component/engine/vc.Gamer.Engine.<Game>Refereeing.{Contract,Service}  six games
src/component/access/vc.Gamer.Access.{Catalog,GameState}.{Contract,Service}   (Catalog embeds its JSON document)
src/hosting/vc.Gamer.Hosting.{Composition,AppHost,ServiceDefaults}
src/util/vc.Gamer.Util.Randomness                                   (exception E-2)
tests/unit/{client,component,hosting}
tests/integration
```

There is no `src/ifx` and no shared client folder. The single layout exception is **E-2** (`src/util`, because the default layout has no Util location), recorded in ADR-020. Each unit test project mirrors one component and references only that component's `.Contract` and `.Service`.

### 5.6 Language and code constraints

.NET per `global.json` (SDK 11.0.100); libraries target `net11.0`; C# 14 pinned (`LangVersion` 14); nullable enabled. No underscore-prefixed private fields. Every asynchronous method ends in `Async` and takes a `CancellationToken` as its last parameter. Constructor order: logger first, component dependencies, then framework dependencies. Handler placement under `Internal/Handlers`. Component responses use the response shape (ADR-028). One namespace per project root, file-scoped, one top-level type per file, `vc.` prefix.

## 6. Composition (summary)

Full ordered sequences are in [interactions](interactions.md). In outline:

1. A client calls `Manager.Catalog.ListGamesAsync`, shows each game once, and opens the selected game's screen.
2. The screen calls its game's Manager. The Manager creates or loads the game-state record through `Access.GameState` (translating through its engine's `Snapshot` and `Restore`), asks `Util.Randomness` for a permutation when the game deals cards, calls its own Engine, saves the new state, and returns its own session view.
3. The client renders only its Manager's session view. Parity (SHELL-AC-07) is verified by the harness comparing what each client shows with that Manager's session view; it is not a property of shared presentation code.

### 6.1 Client composition

| Client | Composition |
| --- | --- |
| MAUI (Windows first) | In-process: references the Composition root and runs Managers and Engines locally. No server. |
| Blazor | Blazor Web App with interactive server rendering, composed in the web host. Game state records are held per user circuit in `Access.GameState`; a closed circuit discards them (ADR-009, EA to confirm). |
| Aspire AppHost | Starts the web host with `ServiceDefaults`. No backing services exist today (GAM-TR-003). The MAUI launch path is documented by DevOps AA. |

## 7. System-level constraints and quality requirements

Proposed by the SA for EA and PO confirmation (inventory U-1). Measures are verified by TA-designed tests.

| ID | Constraint | Measure |
| --- | --- | --- |
| Q-01 Determinism | Same inputs yield the same engine state, session view and outcome on every client | Fixture and property tests per Engine; identical session views for identical action sequences (SHELL-AC-07) |
| Q-02 Purity | Engines have no I/O, clock, random, global state, and no reference to any other suite component | Reference-graph and static dependency checks; Engine tests need no fakes |
| Q-03 Performance | Any non-Chess engine operation and the view mapping complete in 50 ms at the 95th percentile on the reference Windows desktop; Chess in 200 ms; a client reflects a move within 250 ms | Benchmarks and client timing checks. Targets to be confirmed by EA and PO |
| Q-04 Chess generation | Perft depth 4 (197,281 nodes) within 5 s in a unit test run; depth 5 (4,865,609) within 120 s when the test budget allows | CHS-AC-02 |
| Q-05 Accessibility | Every cell, piece, card and control has a name, role and state; focus is visible; every outcome is announced; color is never the only cue (WCAG 2.2 AA intent) | SHELL-AC-05, TTT-AC-13; OQ-20 |
| Q-06 Privacy of hidden information | A Gin Rummy session view never contains a card the viewer may not see; Blazor never sends a hidden hand over the circuit | Gin Rummy hand-over tests |
| Q-07 Discard on leave | Leaving or closing discards state and records no result; nothing is written to disk | OQ-01, OQ-02 |
| Q-08 Offline | No network needed for any game in MAUI; Blazor needs only its own host | OQ-02 (stated behavior, not a requirement) |
| Q-09 Security | No accounts, secrets, telemetry content beyond operational data, or third-party calls. Session keys are opaque and unguessable. Dependencies pinned in central package management | Security Architect review (inventory U-3, U-4) |
| Q-10 Observability | Structured logging and OpenTelemetry through `ServiceDefaults` for the web host; no game state beyond key and outcome in logs | DevOps AA |
| Q-11 Build | Warnings as errors, nullable, central package management, deterministic builds, `Test-CSharpLayout` layout check | Standards |
| Q-12 Extensibility | Adding a game adds components and rows and changes no existing component's contract (section 5.4) | Contract-surface regression: no published contract of another component changes |
| Q-13 Ownership | No project references a `.Service` of another component, and no two components share a type; each component's contract compiles in isolation | Reference-graph test and contract-isolation build (verification design VT-S-01, VT-S-04) |

## 8. Technology decisions and choices needed from the EA

| Item | SA choice | EA action |
| --- | --- | --- |
| .NET | SDK 11.0.100 per `global.json` | Confirm |
| MAUI target | Windows only first; Android, iOS, macOS deferred (shell document) | Confirm and record MAUI version |
| Blazor hosting model | Blazor Web App, interactive server (ADR-009) | Confirm or select WebAssembly |
| Response shape | Universal upstream `vc.Ifx` package (ADR-028) | Confirm the pinned revision is obtainable, or approve per-component response types |
| Aspire | AppHost with ServiceDefaults; version aligned to SDK | Record version |
| Supported browsers | Evergreen desktop browsers | Record |
| Test frameworks | As recorded by TA | TA |

## 9. Impacted components and downstream information

Impacted components: all new. The PM needs: the component list (section 4.1), contract publication order per component (each component publishes its own contract before its service, and a consumer waits only for the contracts it calls: Engine and Access and Util contracts, then the Manager that calls them, then the clients), and the open items in [validation](validation.md). Delivery order is in the [project plan](../plan/project-plan.md). Test Architect impact: contract tests per owning component, fixture permutations, perft, the parity harness comparing each client with its Manager's session view, keyboard and screen-reader scenarios per client.
