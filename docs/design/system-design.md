---
title: Gamer system design
address: suite/design/system-design
owner: agent/sa
status: draft
version: 0.1.0
last_updated: 2026-12-07
tags: [gamer, design, system-design, vbd]
---

# Gamer system design

SA System Design for the seven-game Gamer suite, following the pinned Governance method (`method/system-design`: requirements-analysis, volatility-analysis, decomposition, structure, composition, design-validation) and the implementation standards `standard/implementation/architecture-vbd` and `standard/implementation/solution-organization`. Draft. The CEO waived independent SA approval and acts as Scribe and auditor for this repository ([status](../plan/status.md)); no Scribe receipt exists.

Companion documents: [interactions](interactions.md) (composition), [decisions](decisions.md) (ADR-nnn), [validation](validation.md) (design validation and requirement traceability).

**Approval:** CEO approval of this revision is pending. CEO: ______ Date: ______

## 1. Inputs and ontology status

| Input | Revision | State |
| --- | --- | --- |
| [Ontology](../business/ontology.md) (domains shell, game, cards, tic-tac-toe, checkers, chess, solitaire, gin-rummy, five-card-stud) | 0.3.0, entries at revision 1 | **Draft, not approved.** No digest exists. This design cites entries by address and revision 1 and is not approvable until the CEO approves the ontology. |
| [Requirements inventory](../business/requirements-inventory.md) and seven requirement documents | 0.2.0 and drafts 0.1.x | Draft; originals preserved. |
| CEO decisions of 2026-12-07 | Ontology Resolutions | Applied (OQ-01, 02, 08, 10, 14, 16, 17, 18, 19). |
| PO proposed resolutions | Ontology Resolutions | Applied provisionally (OQ-03 to 07, 09, 11 to 13, 15, 20). A change by the CEO ripples into [decisions](decisions.md) as marked. |
| Technology | `global.json` SDK 11.0.100, `rollForward: latestFeature`, no prerelease | Applied. C# language version 14 is pinned explicitly in the build props because the SDK default is newer. |
| Pinned upstream | Governance 963a687, Ifx d93da50, Agentic eae0aa4 | Read-only; the suite-local Ifx is created under `src/ifx`. |

## 2. Requirements analysis

Behavior is the seven requirement documents. No requirement is edited here. Architectural pressure found:

1. **Many independent rule sets, one shell.** Six rules engines with unrelated rules, one catalog and result vocabulary (SHELL-FR-001 to 003, GAM-IN-002).
2. **Two clients, one behavior.** Identical results, boards, piles and rejection reasons on MAUI and Blazor (GAM-TR-001, GAM-TR-002, every `*-AC` parity scenario).
3. **Chance and hidden information.** Shuffling must be repeatable in tests (OQ-07). Gin Rummy hands are private on a shared device (OQ-08).
4. **Discard on leaving, no persistence, no offline requirement** (OQ-01, OQ-02).
5. **Accessibility for every game** by keyboard and screen reader without color alone (SHELL-FR-005, TTT-BR-008, OQ-20).
6. **Exemplar and traceability** (GAM-IN-001): every requirement ID resolves to a component and an interaction ([validation](validation.md)).
7. **Chess move generation cost** (CHS-AC-02 perft) is the one real performance pressure (U-1).

The design does not decompose by feature, game screen or use case. The game rule sets are decomposed because each is an independent volatility (section 3), not because games are features.

## 3. Volatility analysis

Volatility ordering follows the standard: Client > Manager > Engine > Access. For each pressure the table records what may change independently and the boundary that contains it.

| ID | Volatility (what may change) | Why independent | Existing boundary? | Containing boundary |
| --- | --- | --- | --- | --- |
| V-01 | UI toolkit and form factor: MAUI, Blazor, future Android, iOS, macOS, browsers, theming, localization | Highest rate of change; presentation differs per client | None | **Clients** and the shared client-neutral presentation library `Client.Presentation` |
| V-02 | Set of games in the catalog and their category, order and availability (additive per shell document) | Games are added without changing other games | None | **Manager.Catalog** plus the Ifx catalog metadata |
| V-03 | Session lifecycle: when a session starts, is replaced, discarded or (later) persisted; turn confirmation flow | OQ-01 and OQ-02 may be revisited ("saved games across restarts" is deferred scope) | None | **Manager.Session** orchestration; **Access.Sessions** hides the storage mechanism |
| V-04 | Where session state lives: process memory today, durable store later | Lowest rate of change, but explicitly deferred scope | None | **Access.Sessions** |
| V-05 to V-10 | Rules of one game each: Tic-Tac-Toe, Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud (including the pending CEO and PO variants: draw counts, scoring, promotion choice, betting) | Each rule set changes independently of all others and variants are already anticipated | None | One **Engine** per game, each pure |
| V-11 | Randomness source: random in production, seeded or fixture decks in tests, a future audited shuffler | Determinism is needed by tests on both clients (OQ-07) | None | **Util.Randomness** |
| V-12 | Shared card and grid vocabulary (Card, Rank, Suit, Deck, Square) | Stable foundations | None | **Ifx.Cards**, **Ifx.Grids** |
| V-13 | Result vocabulary and game contract shape (outcome kinds, view model, actions) | Shell must show every result unchanged (SHELL-FR-003) | None | **Ifx.Games** (cross-component, SA approval) |
| V-14 | Hidden information policy (what a viewer may see): Gin Rummy hand-over, any later private-hand game | Privacy rules belong to the game rules; clients must not be able to leak | None | Engine-owned **view redaction** returned through `GameView` |
| V-15 | Hosting and orchestration: Aspire AppHost, Blazor hosting model, MAUI targets | Infrastructure choices vary independently of behavior | None | **Hosting** projects |
| V-16 | Accessibility presentation: announcement wording, focus order, non-color cues | Changes with assistive technology and platform | None | Engine-supplied accessible names in `GameView` plus client presentation |

Rejected boundaries: a boundary per use case or per screen (explicitly prohibited); one Manager per game (games are volatility V-05 to V-10 behind Engines, not Manager responsibilities); a generic "rules" Util (it would hold business content, which a Util must not).

## 4. Decomposition

### 4.1 Component inventory

Component types follow `standard/implementation/architecture-vbd`. Engine capabilities are gerunds and no other type is: `Manager` and `Access` capabilities are nouns. Engine capability is `<Game>Refereeing`, the game name prefix being the ontology domain name in Pascal case. Project names follow `<VaultType>.<Capability>.Contract` and `.Service` under the root namespace `vc.Gamer`. Interfaces follow `I<Capability><VaultType>`.

| Address | Type | Capability | Volatility | Responsibility | Owner |
| --- | --- | --- | --- | --- | --- |
| `suite/component/client/maui` | Client | `vc.Gamer.Client.Maui` | V-01 | MAUI desktop client (Windows target first) | Client AA |
| `suite/component/client/blazor` | Client | `vc.Gamer.Client.Blazor` | V-01 | Blazor Web App client | Client AA |
| `suite/component/client/presentation` | Client (shared) | `vc.Gamer.Client.Presentation` | V-01, V-16 | Client-neutral presentation state: selection, focus, announcements, view-to-label mapping. No UI toolkit types. Calls only Manager contracts | Client AA |
| `suite/component/manager/catalog` | Manager | Catalog | V-02 | Lists games with category and availability; resolves a game key | Manager AA |
| `suite/component/manager/session` | Manager | Session | V-03 | Starts, advances, views, restarts and discards sessions; supplies decks to engines; never decides legality | Manager AA |
| `suite/component/engine/tic-tac-toe-refereeing` | Engine | TicTacToeRefereeing | V-05 | Tic-Tac-Toe rules | Engine AA |
| `suite/component/engine/checkers-refereeing` | Engine | CheckersRefereeing | V-06 | American checkers rules | Engine AA |
| `suite/component/engine/chess-refereeing` | Engine | ChessRefereeing | V-07 | Standard chess rules | Engine AA |
| `suite/component/engine/solitaire-refereeing` | Engine | SolitaireRefereeing | V-08 | Klondike draw-one rules | Engine AA |
| `suite/component/engine/gin-rummy-refereeing` | Engine | GinRummyRefereeing | V-09, V-14 | Gin Rummy rules, scoring, three-pass stock (ADR-021) and hand-over redaction | Engine AA |
| `suite/component/engine/five-card-stud-refereeing` | Engine | FiveCardStudRefereeing | V-10 | Deal, hand ranking, showdown | Engine AA |
| `suite/component/access/sessions` | Access | Sessions | V-04 | Holds and removes session state; in-memory | Access AA |
| `suite/component/util/randomness` | Util | `vc.Gamer.Util.Randomness` | V-11 | Shuffle source for decks; seeded and fixture variants for tests | Util AA |
| `suite/component/ifx/responses` | Ifx | `vc.Gamer.Ifx.Responses` | V-13 | Response shape: `Success`, `ErrorsCollection`, `FaultsCollection` | IFX AA |
| `suite/component/ifx/games` | Ifx | `vc.Gamer.Ifx.Games` | V-13 | Game contract (section 5.2), catalog metadata, result, view, action | IFX AA |
| `suite/component/ifx/cards` | Ifx | `vc.Gamer.Ifx.Cards` | V-12 | Card, Rank, Suit, Deck, Pile | IFX AA |
| `suite/component/ifx/grids` | Ifx | `vc.Gamer.Ifx.Grids` | V-12 | Square (column letter, row number), board geometry | IFX AA |
| `suite/component/hosting/composition` | Hosting | `vc.Gamer.Hosting.Composition` | V-15 | One composition root registering every component module for both clients and tests | DevOps AA |
| `suite/component/hosting/apphost` | Hosting | `vc.Gamer.Hosting.AppHost` | V-15 | Aspire AppHost for the local environment | DevOps AA |
| `suite/component/hosting/servicedefaults` | Hosting | `vc.Gamer.Hosting.ServiceDefaults` | V-15 | Telemetry, health and resilience defaults for the web host | DevOps AA |

Application Architect owners are roles, not named agents: the PM assigns them. Each component has exactly one durable AA for Detailed Design.

The system has **no Resource Access to external resources** (no accounts, network or storage per CEO decisions). `Access.Sessions` is the only Access component and uses process memory. It is kept so that persistence, later scope, stays contained (V-04).

### 4.2 Engine rules

1. **One pure rules engine per game.** Pure means: no I/O, clock, random source, static mutable state, logging side effects that change results, or UI types. Output depends only on inputs. State is immutable.
2. Engines never call other Engines and call no Access (they need none). Cards and grids come from Ifx.
3. A new game is a new Engine with a catalog entry, plus client presentation, and changes no other game's rules (shell document, ontology `shell/game`).
4. Shared logic across games lives in Ifx only after an SA extraction decision ([decisions](decisions.md) ADR-004); developers do not share engine internals.

## 5. Structure

### 5.1 Allowed dependency direction (closed hierarchy)

| Caller | May call |
| --- | --- |
| Client (MAUI, Blazor, Presentation) | Manager contracts (`ICatalogManager`, `ISessionManager`) |
| Manager.Catalog | Ifx only (catalog metadata and the registered game descriptors) |
| Manager.Session | Engines through the Ifx game contract `IGameRules`; `ISessionsAccess`; Util.Randomness |
| Engine | Ifx.Cards, Ifx.Grids, Ifx.Games, Ifx.Responses |
| Access.Sessions | Ifx |
| Any | Ifx, any Util |

No Client to Engine or Access. No Engine to Engine. No Manager to Manager (none is needed). Handler details are Detailed Design.

### 5.2 Suite-local Ifx contracts

All Ifx projects are created in this suite under `src/ifx`; upstream vc.Ifx stays read-only and its pinned shapes inform the response types. Contract content (Detailed Design fixes members):

| Contract | Content |
| --- | --- |
| `vc.Gamer.Ifx.Responses` | `Response`, `Response<T>` with `Success`, `ErrorsCollection`, `FaultsCollection`. `Success` is the operation outcome, never inferred from collections. A **rejected move** is `Success = false` with an error carrying a stable reason code and display text (ontology `game/reject-move`). |
| `vc.Gamer.Ifx.Games.GameKey`, `GameDescriptor` | Stable key, display name, `GameCategory` (Board, Card, Strategy), planned sequence number, player roles, whether it uses a deck. |
| `vc.Gamer.Ifx.Games.IGameRules` | The one contract every Engine implements (section 5.3). |
| `vc.Gamer.Ifx.Games.GameState` | Opaque immutable base owned by each engine. Never inspected by Manager, Access or Client. |
| `vc.Gamer.Ifx.Games.GameAction` | Verb (ontology verb such as `place-mark`, `move`, `draw-card`, `knock`, `gin`, `confirm-hand-over`, `new-game`), the acting `PlayerRole` and operands made only of `Square`, `CardReference`, `PileReference` and `Choice`. |
| `vc.Gamer.Ifx.Games.GameView` | Presentation snapshot: named regions (grid, pile, hand, counter) of cells with token, side, accessible name; active role; status (not started, active, finished); `GameResult`; messages (turn and rejection); winning lines or highlights. Contains only what the viewer may see. |
| `vc.Gamer.Ifx.Games.GameResult` | Outcome kind `Win`, `Draw` or `Stuck`; winning `PlayerRole` when Win; game-specific reason code and detail (ADR-008). |
| `vc.Gamer.Ifx.Cards` | `Card`, `Rank`, `Suit`, `Deck` (ordered 52 cards), `CardReference`. |
| `vc.Gamer.Ifx.Grids` | `Square` (column letter, row number) with per-game orientation owned by the engine. |
| `vc.Gamer.Ifx.Games.CatalogMetadata` | The planned game list with category and sequence, so unavailable games stay visible (SHELL-FR-001). |

Contract rules: public members exist for a defined consumer need; nouns and verbs come from the ontology; no framework runtime types or internal exceptions cross a boundary. Publish each contract before its service (standard `contracts-and-public-surface`).

### 5.3 The `IGameRules` contract

Engine operations are synchronous and pure (CPU-bound, no I/O, so no `Async` suffix applies). They take no cancellation token because they are bounded; chess perft verification is a test concern. Shape, in ontology terms:

| Operation | Inputs | Output |
| --- | --- | --- |
| `Describe` | none | `GameDescriptor` |
| `Start` | start options, optional `Deck` | `Response<GameState>` (fresh game, no inherited state) |
| `Apply` | `GameState`, `GameAction`, optional fresh `Deck` | `Response<GameState>`; a rejection preserves the supplied state and reports the reason |
| `ViewOf` | `GameState` | `GameView` |

The Manager passes a `Deck` only when `GameDescriptor` says the game uses one (new deal, Gin Rummy next hand). The engine never shuffles.

### 5.4 Project layout and exceptions

Default .NET suite layout applies with `vc.Gamer.slnx` at the root and solution folders matching physical paths.

```text
docs/docs.csproj
src/client/desktop/vc.Gamer.Client.Maui
src/client/web/vc.Gamer.Client.Blazor
src/client/shared/vc.Gamer.Client.Presentation         (exception E-1)
src/component/manager/vc.Gamer.Manager.{Catalog,Session}.{Contract,Service}
src/component/engine/vc.Gamer.Engine.<Game>Refereeing.{Contract,Service}   six games
src/component/access/vc.Gamer.Access.Sessions.{Contract,Service}
src/hosting/vc.Gamer.Hosting.{Composition,AppHost,ServiceDefaults}
src/ifx/vc.Gamer.Ifx.{Responses,Games,Cards,Grids}
src/util/vc.Gamer.Util.Randomness                       (exception E-2)
tests/unit/{client,component,hosting,ifx}
tests/integration
```

Exceptions, recorded for SA approval: **E-1** shared client-neutral presentation project (ADR-007); **E-2** `src/util` folder because the default layout has no Util location. Each Engine `.Contract` is a thin project holding `I<Game>RefereeingEngine : IGameRules` (ADR-003). One namespace per project root, file-scoped, one top-level type per file, `vc.` prefix.

### 5.5 Language and code constraints

.NET per `global.json` (SDK 11.0.100); libraries target `net11.0`; C# 14 pinned (`LangVersion` 14); nullable enabled. No underscore-prefixed private fields. Every asynchronous method ends in `Async` and takes a `CancellationToken` as the last parameter (Managers and Access are the asynchronous boundaries; Engines and Ifx values are synchronous). Constructor order: logger first, component dependencies, then framework dependencies. Handler placement under `Internal/Handlers`. Component responses use the Ifx response shape.

## 6. Composition (summary)

Full ordered sequences are in [interactions](interactions.md). In outline:

1. The composition root registers the modules (`<Capability><Type>Module`) and all six engines as `IGameRules` under their `GameKey`.
2. A client calls `ICatalogManager`, then `ISessionManager`. The Session Manager looks up the engine, obtains a deck from Util.Randomness when needed, calls the engine, stores the new state through `ISessionsAccess` and returns a `GameView`.
3. The client renders only the returned `GameView`. Both clients use the same Managers, engines and `Client.Presentation`, so parity (SHELL-AC-07) is a property of the shared view rather than of two implementations.

### 6.1 Client composition

| Client | Composition |
| --- | --- |
| MAUI (Windows first) | In-process: references the Composition root and runs Managers and engines locally. No server. |
| Blazor | Blazor Web App with interactive server rendering, composed in the web host. Session state is held per user circuit in `Access.Sessions`; a closed circuit discards it. This keeps engines pure and in one place (ADR-009, EA to confirm). |
| Aspire AppHost | Starts the web host with `ServiceDefaults`. No backing services exist today (GAM-TR-003). The MAUI target launch path is documented in the host README by DevOps AA. |

## 7. System-level constraints and quality requirements

Proposed by the SA for EA and PO confirmation (inventory U-1 is otherwise unstated). Measures are verified by TA-designed tests.

| ID | Constraint | Measure |
| --- | --- | --- |
| Q-01 Determinism | Same inputs yield the same state, view and result on every client | Property and fixture tests; identical `GameView` for identical action sequences (SHELL-AC-07) |
| Q-02 Purity | Engines have no I/O, clock, random, global state | Static dependency checks and tests with no fakes beyond Ifx values |
| Q-03 Performance | Any non-Chess `Apply` and `ViewOf` complete in 50 ms at the 95th percentile on the reference Windows desktop; Chess in 200 ms; a client reflects a move within 250 ms | Benchmarks and client timing checks. Targets to be confirmed by EA and PO |
| Q-04 Chess generation | Perft depth 4 (197,281 nodes) within 5 s in a unit test run; depth 5 (4,865,609) within 120 s when the test budget allows | CHS-AC-02 |
| Q-05 Accessibility | Every cell, piece, card and control has a name, role and state; focus is visible; every outcome is announced; color is never the only cue (WCAG 2.2 AA intent) | SHELL-AC-05, TTT-AC-13; OQ-20 |
| Q-06 Privacy of hidden information | `GameView` never contains a card the viewer may not see; Blazor never sends a hidden hand over the circuit | Gin Rummy hand-over tests |
| Q-07 Discard on leave | Leaving or closing discards state and records no result; nothing is written to disk | OQ-01, OQ-02 |
| Q-08 Offline | No network required for any game in MAUI; Blazor needs only its own host | OQ-02 (not a requirement; stated as the behavior) |
| Q-09 Security | No accounts, secrets, telemetry content beyond operational data, or third-party calls. Session identifiers are opaque and unguessable. Dependencies pinned in central package management | Security Architect review (inventory U-3, U-4) |
| Q-10 Observability | Structured logging and OpenTelemetry through `ServiceDefaults` for the web host; no game state beyond key and outcome in logs | DevOps AA |
| Q-11 Build | Warnings as errors, nullable, central package management, deterministic builds, `Test-CSharpLayout` layout check | Standards |
| Q-12 Extensibility | Adding a game changes only a new Engine, a catalog entry and client presentation, plus the composition registration | V-02, shell document |

## 8. Technology decisions and choices needed from the EA

| Item | SA choice | EA action |
| --- | --- | --- |
| .NET | SDK 11.0.100 per `global.json` | Confirm |
| MAUI target | Windows only first; Android, iOS, macOS deferred (shell document) | Confirm and record MAUI version |
| Blazor hosting model | Blazor Web App, interactive server (ADR-009) | Confirm or select WebAssembly |
| Aspire | AppHost with ServiceDefaults; version aligned to SDK | Record version |
| Supported browsers | Evergreen desktop browsers | Record |
| Test frameworks | As recorded by TA | TA |

## 9. Impacted components and downstream information

Impacted components: all new. The PM needs: component list (section 4.1), contract publication order (Ifx first, then Engine and Access contracts, then Services; standard `contracts-and-public-surface`), engine delivery sequence from GAM-IN-002 (Tic-Tac-Toe, Checkers, Solitaire, Gin Rummy, Five-Card Stud, Chess, where Tic-Tac-Toe also proves the full chain through both clients), and the open items in [validation](validation.md). Test Architect impact: fixture decks, perft, parity harness comparing `GameView` snapshots, keyboard and screen-reader scenarios per client.
