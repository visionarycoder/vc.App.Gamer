---
title: Gamer system design
address: suite/design/system-design
owner: agent/sa
status: draft
version: 0.6.4
last_updated: 2026-12-13
tags: [gamer, design, system-design, vbd]
---

# Gamer system design

SA System Design for the seven-game Gamer suite, following the pinned Governance method (`method/system-design`: requirements-analysis, volatility-analysis, decomposition, structure, composition, design-validation) and the implementation standards `architecture-and-vbd-boundaries`, `contracts-and-public-surface`, `solution-and-project-organization` and `util-components`. Draft. The CEO waived independent SA approval and acts as Scribe and auditor for this repository ([[status|status]]); no Scribe receipt exists.

**Revision 0.5.0 (CEO-directed refactor, ADR-038) supersedes the per-game decomposition of ADR-023 and the generic-Manager baseline of ADR-033 where they differ.** The Manager capability is one GameSession Manager for every game; the six Engines are grouped into the families Engine.BoardGames and Engine.CardGames; the common engine port IGameEngine is owned by Manager.GameSession.Contract; and every component sits in a capability folder (src/component/<type>/<capability>/<project>). Sections below that name Manager.Session, per-game Managers or the old paths are historical; ADR-038 and [[../plan/gamesession-refactor-plan|the refactor plan]] are authoritative. The Governance a829ee5 conflict for the engine port is an open item to escalate upstream; no approval or evidence record exists and the host remains unqualified.

**Revision 0.6.0 (2026-12-13) applies Governance a28c9b7 and the UI and Backgammon intake.** The CEO accepted [[decisions|ADR-040]]: each Engine family owns its public contract (Option B), the suite-local Ifx stays empty (ADR-033 as a Manager-owned port, ADR-035 and the Ifx part of ADR-036 are rejected), and the Manager normalizes the families behind a private adapter. The statement above that `IGameEngine` is owned by `Manager.GameSession.Contract` is superseded by section 10. Section 10 also adds the presentation, deck and board art, rules and how-to-play (ADR-039) and the later Backgammon phase. Sections 5.0 to 5.5 keep their historical wording and are authoritative only where section 10 does not change them.

**Revision 0.2.0 applies the CEO ruling of 2026-12-07:** each component owns its own contracts and its own objects. God-objects and global or shared contracts are banned. Revision 0.1.0 had a suite-local Ifx (`Ifx.Games`, `Ifx.Cards`, `Ifx.Grids`, `Ifx.Responses`) and a common `IGameRules` contract; both are removed (ADR-022 to ADR-029 supersede ADR-001, 003 to 008, 017, 019, 020 as marked in [[decisions|decisions]]).

**Revision 0.4.0 (2026-12-08) rechecks this design against the re-pinned Governance a829ee5 (Ifx c1cc15a, Agentic 8e1c9e9):** IFX scope and component ownership (`architecture-and-vbd-boundaries#ifx-scope`, `contracts-and-public-surface#rules`), the boundary type inventory (`structure#boundary-type-inventory`), design evidence and boundary review (`design-validation`, `decomposition#review-boundary-choices`), conflicting-directive disposition (`requirements-analysis`), and Markdown metadata and Mermaid diagrams (`system-design#diagramming`, `documentation-standards`). It adds the input disposition (2.1), the Governance conflicts (5.0.3), the boundary type inventory (5.7) and Mermaid diagrams (5.8). **No CEO ruling was changed.** Where Governance wording conflicts with a ruling (ADR-033 generic engine interface, ADR-036 provider interface and null default) the ADR is marked `conflicts with Governance` with a conforming fallback, and the design is not approvable until the CEO decides (5.0.3).

**Revision 0.3.0 applies further CEO rulings of 2026-12-07 on the Ifx.** Global interfaces are allowed; business instances and objects in Ifx are not. Ifx is two layers: the universal upstream `vc.Ifx` (pinned, read-only, consumed as a helper library) and a suite-local Ifx (`vc.Gamer.Ifx.*` under `src/ifx`) for needs specific to this suite. The suite-local Ifx may hold only interfaces, abstract generic types with no business information, technical helpers and envelopes, provider interfaces and null (no-op or empty) provider defaults; it holds no business information (suits, colors, values, rules, outcomes, results), no engine behavior and no real provider implementation, which live in Access or Util components (ADR-030). Every data store is a Resource Access component, in memory by default (ADR-031). Randomness stays a Util alone (ADR-032). Four evaluations are recorded for CEO decision, and this revision's baseline adopts the SA recommendation of each so the documents stay consistent: one generic Session Manager driving every Engine through a generic Ifx engine interface (ADR-033, replaces six per-game Managers), the Ifx response envelope (ADR-034, resolves ADR-028), a minimal abstract generic pile shape for card games (ADR-035), and Engine parameters read from catalog JSON (ADR-036). Each ADR gives the fallback if the CEO decides otherwise. Per-game Engines still own their state, move, view, outcome and card types.

Companion documents: [[interactions|interactions]] (composition), [[decisions|decisions]] (ADR-nnn), [[validation|validation]] (design validation and requirement traceability), [[verification-design|verification design]] (TA).

**Approval:** CEO approved revision 0.6.0 on 2026-12-13 ("Approved except writing anything to vc.Ifx"), with one constraint: the universal `vc.Ifx` package is read-only and nothing is ever written to it. Changes to a suite-local Ifx are allowed, although ADR-040 does not create one. No Scribe receipt exists (waiver in [[../plan/status|status]]); the other three approvals are still pending.

## 1. Inputs and ontology status

| Input | Revision | State |
| --- | --- | --- |
| [[ontology|Ontology]] (domains shell, game, cards, tic-tac-toe, checkers, chess, solitaire, gin-rummy, five-card-stud) | 0.6.0, entries at revision 1 | **Draft, not approved.** No digest exists. This design cites entries by address and revision 1 and is not approvable until the CEO approves the ontology. |
| [[requirements-inventory|Requirements inventory]] and seven requirement documents | 0.2.3 and drafts 0.1.x | Draft; originals preserved. |
| CEO decisions of 2026-12-07 | Ontology Resolutions, plus the ownership ruling | Applied (OQ-01, 02, 08, 10, 14, 16, 17, 18, 19; component ownership). |
| PO proposed resolutions | Ontology Resolutions | Applied provisionally (OQ-03 to 07, 09, 11 to 13, 15, 20). |
| Technology | `global.json` SDK 11.0.100, `rollForward: latestFeature`, no prerelease | Applied. C# language version 14 is pinned explicitly in the build props. |
| Pinned upstream | Governance a829ee5, Ifx c1cc15a, Agentic 8e1c9e9 (framework-lock.json) | Read-only. The suite-local Ifx may consume the universal `vc.Ifx` (Governance `ifx-reuse-escalation#scope`). Ifx c1cc15a was fetched and read: it changes documentation only relative to d93da50 (version prefix 5.0.6 and the `ComponentResponse` types are unchanged), and adds the Ifx infrastructure scope that matches Governance (5.0.3). |

## 2. Requirements analysis

Behavior is the seven requirement documents. No requirement is edited here. Architectural pressure found:

1. **Six unrelated rule sets and a shell.** Each game's rules, interaction vocabulary and view differ; the catalog must show them all (SHELL-FR-001 to 003, GAM-IN-002).
2. **Two clients, one behavior.** Identical results, boards, piles and rejection reasons on MAUI and Blazor (GAM-TR-001, GAM-TR-002, every `*-AC` parity scenario).
3. **Chance and hidden information.** Shuffling repeatable in tests (OQ-07). Gin Rummy hands private on a shared device (OQ-08).
4. **Discard on leaving, no persistence, no offline requirement** (OQ-01, OQ-02).
5. **Accessibility for every game** by keyboard and screen reader without color alone (SHELL-FR-005, TTT-BR-008, OQ-20).
6. **Traceability** (GAM-IN-001): every requirement ID resolves to a component and an interaction ([[validation|validation]]).
7. **Chess move generation cost** (CHS-AC-02 perft) is the one real performance pressure (U-1).
8. **Ownership ruling:** every component owns its business objects; no business object is shared. Global interfaces and business-free generic types are allowed in Ifx (ADR-030).
9. **Six engines behind one session workflow.** Every game runs the same lifecycle (start, apply an action, view, start again, leave, save and load state). A one-to-one Manager per Engine was judged a smell, so the lifecycle is one generic Manager and the game differences are in the Engines (ADR-033).

The design does not decompose by feature, screen or use case. A rule set is decomposed because it is an independent volatility (section 3), not because it is a feature.

### 2.1 Input disposition (conflicting placement directives)

Governance `requirements-analysis` steps 7 and 8 require proposed placement and sharing directives to be separated from required behavior and recorded with a disposition. Original inputs stay unchanged in the requirement documents and the [[requirements-inventory|inventory]].

| Input (source) | Behavior it supports | Disposition |
| --- | --- | --- |
| GAM-SH-003 "CEO direction: suite-local Ifx for shared libraries" (shell requirements) | Avoid duplicated technical code | Placement directive, reviewed here. Accepted only as a restricted suite-local Ifx for domain-neutral technical capabilities (ADR-030); business contracts and objects stay with their owners. PO and CEO confirm the inventory wording |
| GAM-IN-001..003, TTT-IN-001 (direction items) | Ordering, traceability, a later game list | Behavior and sequencing constraints; no placement implied |
| CEO ruling: each component owns its contracts and objects (ADR-022) | Business ownership | Conforms to `contracts-and-public-surface` |
| CEO ruling: global interfaces allowed; abstract generic card shape; one generic engine interface; null provider (ADR-030, 033, 035, 036) | Less duplication, one session workflow | Placement directives. Partly conform; two conflict with Governance wording and need CEO decision (5.0.3) |
| CEO input: Access components store the catalog and game state (ADR-029, ADR-031) | Resource ownership | Conforms to `data-access-standards#rules` |
| Ontology term `component-ownership` (ontology 0.5.0, trimmed in 0.6.0) | Business meaning | The 0.5.0 entry recorded placement and Ifx layering. Governance says placement belongs in System Design; 0.6.0 keeps business meaning only and this design now holds the placement. PO confirms (open item V-8) |

Affected design and work stay held until the CEO records the decisions in 5.0.3.

## 3. Volatility analysis

Volatility ordering: Client > Manager > Engine > Access. Similar vocabulary is not a shared volatility. Card games all say rank and suit but Ace is low in Solitaire foundations, low in Gin Rummy runs, and high or low only in a Five-Card Stud straight; a shared card type carrying rank, suit or value would couple three independent rule sets, so each Engine owns its card type. Only the business-free shape of a pile of items is common (ADR-035).

| ID | Volatility (what may change) | Why independent | Existing boundary? | Containing boundary |
| --- | --- | --- | --- | --- |
| V-01 | UI toolkit, form factor and rendering: MAUI, Blazor, future Android, iOS, macOS, theming, localization | Highest rate of change | None | **Clients** (each owns its view models; ADR-027) |
| V-02 | The set of games, their category, order and availability (additive per shell document) | Games are added without changing other games | None | **Manager.Catalog**, with **Access.Catalog** hiding where the listing comes from |
| V-03 | How a player's session progresses, independent of which game: start, apply an action, view, start again, leave, save and load state, deal arrangement. Game-specific flow (Gin hand-over, chain captures, pass counting) is a rule and sits in V-05 to V-10 | The lifecycle is the same for every game; the 1:1 Manager per Engine was judged a smell | None | One **Manager.Session**, generic over the game's own types and driving any Engine through the Ifx engine interface (ADR-033) |
| V-04 | Where and how game state (board, players, piles, hands) is stored: process memory today, durable store later (explicitly deferred scope). Every data store is a Resource Access, even in memory (ADR-031) | OQ-01 and OQ-02 may be revisited | None | **Access.GameState** (CEO input: a separate Resource Access for game state) |
| V-05 to V-10 | Rules of one game each: Tic-Tac-Toe, Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud (including pending variants: pass counting, scoring, promotion, betting) | Each rule set changes independently | None | One **Engine** per game (`<Game>Refereeing`), each pure, each with its own contract and objects |
| V-11 | Randomness source: random in production, seeded or fixture in tests, a future audited shuffler | Determinism needed by tests on both clients (OQ-07) | None | **Util.Randomness** alone, a Util with no business content and no Ifx abstraction (ADR-032) |
| V-12 | Hidden-information policy per game (what a viewer may see) | Private-hand rules belong to the game rules | None | The owning **Engine**'s view; the **Manager** passes only what the engine returns |
| V-13 | Hosting and orchestration: Aspire AppHost, Blazor hosting model, MAUI targets | Infrastructure choices vary independently of behavior | None | **Hosting** projects |
| V-14 | Accessibility presentation: announcement wording, focus order, non-color cues | Changes with assistive technology and platform | None | Each **Client** (verified against TA-owned wording patterns) |
| V-15 | Storage and format of the catalog: the list of games and their rules, held as JSON documents (CEO input); optionally each game's rule parameters (scoring values, pass limits, initial layouts) as opaque text per game (ADR-036) | The list, the rules text and tunable values change at every game release | None | **Access.Catalog** |
| V-16 | The shape of the game-engine seam and the response envelope: generic interfaces declared once, with no business content | A technical, slow-moving seam; business types stay with their owner | None | **Ifx** (interfaces, abstract generic types, envelopes only; ADR-030, ADR-033, ADR-034, ADR-035) |

Rejected boundaries: a boundary per use case or per screen; a shared "game rules" or "card" library carrying suits, ranks, values, rules or outcomes (a similarity, not a volatility; couples games; ADR-022, ADR-030); an Ifx that evaluates rules or implements a provider (an engine in disguise; ADR-030); a shared presentation project for the two clients (ADR-027); a generic rules Util (business content); a rules interpreter driven by catalog JSON (ADR-036).

## 4. Decomposition

### 4.1 Component inventory

Component types follow `architecture-and-vbd-boundaries`. Engine capabilities are gerunds and no other type is. Project names follow `<Type>.<Capability>.Contract` and `.Service` under the root namespace `vc.Gamer`. Interfaces follow `I<Capability><Type>`. **Every component owns the contract and objects listed for it in section 5.**

| Address | Type | Capability | Volatility | Responsibility | Owner |
| --- | --- | --- | --- | --- | --- |
| `suite/component/client/maui` | Client | `vc.Gamer.Client.Maui` | V-01, V-14 | MAUI desktop client (Windows first): catalog and a screen per game | Client AA |
| `suite/component/client/blazor` | Client | `vc.Gamer.Client.Blazor` | V-01, V-14 | Blazor Web App client: catalog and a screen per game | Client AA |
| `suite/component/manager/catalog` | Manager | Catalog | V-02 | Lists games with category and availability | Manager AA |
| `suite/component/manager/session` | Manager | Session | V-03 | One generic Session Manager. `SessionManager<TState, TMove, TView, TOutcome>` runs the session lifecycle for any Engine through the Ifx engine interface and persists through `Access.GameState`. Composition registers one closed instance per game (ADR-033) | Manager AA |
| `suite/component/engine/tic-tac-toe-refereeing` | Engine | TicTacToeRefereeing | V-05 | Tic-Tac-Toe rules | Engine AA |
| `suite/component/engine/checkers-refereeing` | Engine | CheckersRefereeing | V-06 | American checkers rules | Engine AA |
| `suite/component/engine/chess-refereeing` | Engine | ChessRefereeing | V-07 | Standard chess rules | Engine AA |
| `suite/component/engine/solitaire-refereeing` | Engine | SolitaireRefereeing | V-08 | Klondike draw-one rules, three-pass stock (ADR-021) | Engine AA |
| `suite/component/engine/gin-rummy-refereeing` | Engine | GinRummyRefereeing | V-09, V-12 | Gin Rummy rules, scoring, hand-over redaction | Engine AA |
| `suite/component/engine/five-card-stud-refereeing` | Engine | FiveCardStudRefereeing | V-10 | Deal, hand ranking, showdown | Engine AA |
| `suite/component/access/catalog` | Access | Catalog | V-15 | Resource Access that stores the catalog as JSON: the list of games and their rules (display text). Read-only at run time | Access AA |
| `suite/component/access/game-state` | Access | GameState | V-04 | Separate Resource Access that stores game state (board, players and so on) per session as JSON; in memory today | Access AA |
| `suite/component/util/randomness` | Util | `vc.Gamer.Util.Randomness` | V-11 | Seeded, fixture and random arrangements (permutations of 0 to count minus 1) | Util AA |
| `suite/component/ifx/engines` | Ifx | `vc.Gamer.Ifx.Engines` | V-16 | Declaration only: the generic engine interface `IRefereeingEngine<TState, TMove, TView, TOutcome>` (ADR-033) and `IEngineParametersProvider` with a null default (ADR-036) | Ifx AA |
| `suite/component/ifx/piles` | Ifx | `vc.Gamer.Ifx.Piles` | V-16 | Abstract generic `Pile<TItem>` with no business information (ADR-035). Present only if the CEO accepts ADR-035 | Ifx AA |
| `suite/component/hosting/composition` | Hosting | `vc.Gamer.Hosting.Composition` | V-13 | The composition root: registers every component module for both clients and tests | DevOps AA |
| `suite/component/hosting/apphost` | Hosting | `vc.Gamer.Hosting.AppHost` | V-13 | Aspire AppHost | DevOps AA |
| `suite/component/hosting/servicedefaults` | Hosting | `vc.Gamer.Hosting.ServiceDefaults` | V-13 | Telemetry, health and resilience defaults for the web host | DevOps AA |

Application Architect owners are roles; the PM assigns them. Each component has exactly one durable AA for Detailed Design and publishes its own contract.

The system has two Resource Access components and they are separate (ADR-029): `Access.Catalog` stores the catalog (games, their rules and, if ADR-036 is accepted, each game's opaque parameter text) as JSON, and `Access.GameState` stores game state. Every data store is a Resource Access component even when it is in memory; the in-memory implementation is a valid default and no storage implementation lives in Ifx (ADR-031). Neither reaches an external service (no accounts or network per CEO decisions): the catalog JSON ships with the application as an embedded resource, and game state is held in process memory and discarded on leaving (OQ-01, OQ-02). Each exists to contain its own volatility (V-15, V-04). **Engines remain pure:** they never call Access; the Manager passes a game's opaque parameter text to the Engine when it starts a game (ADR-036), and the rules text held in the catalog is display content only. No rule is executed from JSON.

Ifx components are not Engines. The suite-local Ifx holds declarations, null defaults and business-free generic types only (section 5.0), and sits outside the Manager, Engine, Access and Util hierarchy; the universal `vc.Ifx` is an upstream package.

### 4.2 Engine rules

1. **One pure rules engine per game**: no I/O, clock, random source, static mutable state or UI types. Output depends only on inputs; state is immutable.
2. An Engine calls no other component. It depends on the language runtime, the Ifx engine interface it implements, the Ifx response envelope (ADR-034) and, if adopted, `Ifx.Piles` (ADR-035).
3. Every Engine owns its own state, move, view, outcome, rejection reasons, and its own card, rank, suit, square and similar business types. Two engines never share a business type.
4. A new game is a new Engine, a catalog row, one closed registration and client screens. No other game's contract changes and no Manager changes.

## 5. Structure

### 5.0 Ifx: two layers (ADR-030, ADR-034)

**Layer 1, universal `vc.Ifx` (upstream, read-only).** The suite consumes the pinned `vc.Ifx` package (revision c1cc15a, framework-lock.json) as a helper library: it never modifies it and a suite ticket cannot authorize upstream changes. What the suite uses from it:

| Use | Verified at the pin | Assumed, to be confirmed |
| --- | --- | --- |
| Response envelope: `ComponentResponse<T>` in `vc.Ifx.Component` with `Success`, `ErrorsCollection`, `FaultsCollection`, and `Value`; `Error` (name, code, description, recoverability) and `Fault` in `vc.Ifx.Errors` | Types and members read from git at the pin | Using the response inside pure Engines without side effects; mapping stable rejection reason codes to `Error` names |
| Other helpers where they fit (text codes in `vc.Ifx.Text`, pagination, temporal) | Namespaces listed in the README | None needed today; the Engines use no clock (`IClock` exists in `vc.Ifx.Temporal` but is not used) |
| Not used: `ICache`, `IRepository`, providers, proxies, hosting, messaging, secrets | Present at the pin | They would put a storage or I/O capability outside an Access component (ADR-031) |

Verified from git at c1cc15a (and unchanged from d93da50 in code): package id `vc.Ifx`, version prefix 5.0.6, targets `net10.0` (plus windows and android variants), and the packaged Roslyn analyzers (Engine, Manager, Access and dependency-direction rules). Assumed, not tested: that the `net10.0` package restores and runs from `net11.0` projects, the package feed, and that the analyzers raise no false positive against this design. The EA confirms these.

**Layer 2, suite-local Ifx (`src/ifx`, projects `vc.Gamer.Ifx.*`, owned by the Ifx AA).** For needs specific to this suite that the universal package does not cover. It may consume layer 1.

| May hold | Must not hold |
| --- | --- |
| Interfaces, including provider interfaces (declarations only), and a **null provider** as a default (no-op or empty behavior, no business content, no real storage) | Any business information or instance: suits, colors, ranks, values, rules, outcomes, results, scores |
| Abstract generic types parameterised on a component's own types, with no suit, color, rank or value information | Engine behavior or rule evaluation: Ifx cannot be an Engine |
| Technical, non-business helpers and envelopes (arrangement lists) | Any real provider implementation (in-memory, JSON, file, database, random): those live in Access or Util components |

Current suite-local content, each subject to the CEO decision in its ADR: `Ifx.Engines` holds the generic engine interface (ADR-033) and `IEngineParametersProvider` with its `NullEngineParametersProvider` default that returns empty text, which means the Engine's code defaults (ADR-036; the real provider is implemented in the `Access.Catalog` service, never in Ifx); `Ifx.Piles` holds the abstract pile (ADR-035). Storage and randomness have no Ifx provider interface: `Access.GameState` and `Util.Randomness` publish their own contracts (ADR-031, ADR-032). A candidate that fails the table goes through Governance `cross-component-reuse` and `ifx-reuse-escalation` as a separate ADR.

### 5.0.1 The generic engine interface (declaration only)

**Governance status: conflicts with `architecture-and-vbd-boundaries#ifx-scope` (see 5.0.3, C-1).** The text below is the CEO-ruled baseline; its conforming fallback is in 5.0.3.

Declared in `Ifx.Engines`; every Engine implements it with its own types. Members, fixed in Detailed Design by the Ifx AA:

| Member | Meaning |
| --- | --- |
| `ArrangementSize` | Count of items the Engine needs ordered for a deal (0 for board games, 52 for card games). A plain integer, no business meaning |
| `Start(parameters, arrangement)` | Returns a new `TState` or a rejection. `parameters` is opaque text (empty means the Engine's defaults; ADR-036); `arrangement` is a list of distinct integers 0 to `ArrangementSize` minus 1 that the Engine maps to its own cards |
| `StartAgain(state, arrangement)` | New game or, for Gin Rummy, the next hand; rejected while play is in progress |
| `Apply(state, move)` | The Engine's own `TMove` returns a new state or a rejection with a stable reason code; the old state is untouched |
| `ViewOf(state, seat)` | The Engine's own `TView` for a seat number (0, 1); hidden-information redaction is the Engine's (ADR-012) |
| `OutcomeOf(state)` | The Engine's own `TOutcome`, or none while play continues |
| `Snapshot(state)` and `Restore(text)` | The Engine's own text form of its state and a validating reverse; the Manager stores the text opaquely |

All members are pure and synchronous. Game-specific verbs (place a mark, move a piece, draw, discard, knock, gin, confirm hand-over) are values of the Engine's own `TMove`, not members of the interface.

### 5.0.2 Which Ifx content passes

Each suite-local Ifx candidate is tested by responsibility, public API, invariants and dependencies (Governance `ifx-scope`), not by name. `Ifx.Engines` and `Ifx.Piles` are assessed in 5.0.3 (C-1 to C-3).

### 5.0.3 Governance conflicts and conformance (a829ee5)

Checked against `architecture-and-vbd-boundaries#ifx-scope`, `contracts-and-public-surface#rules`, `data-access-standards#rules`, `util-components`, `decomposition` and the Ifx infrastructure scope (`vc.Ifx` `docs/architecture/root-library-consolidation.md`, c1cc15a). The CEO rulings are unchanged; conflicts are listed for CEO decision.

| ID | Item | Result | Governance text and fallback |
| --- | --- | --- | --- |
| C-1 | `IRefereeingEngine<TState,TMove,TView,TOutcome>` in `Ifx.Engines` (ADR-033) | **Conflicts** | `architecture-and-vbd-boundaries#ifx-scope`: "An interface that defines a business operation or a Manager-to-Engine interaction remains a component contract even when every input and output is generic." Ifx `root-library-consolidation`: "An interface that invokes a component's business operation belongs to that component's contract, even if all payload types are generic and the interface contains no implementation." **Fallback F-1 (conforming):** each Engine publishes its own contract in its `.Contract` project and the Manager is per game (restores ADR-023: one Manager per Engine, each translating at the boundary). `decomposition#review-boundary-choices` warns about "a Manager that only forwards to one Engine", so each per-game Manager must show an independent volatility (its session record, Gin Rummy hand-over flow, Solitaire stock passes) in its Detailed Design, or the SA revises. **Alternative F-2 (SA proposal, needs CEO and EA decision):** keep one generic `Manager.Session` whose own contract declares the Engine port it needs, with per-game adapters in `Hosting.Composition`; this avoids Ifx but puts translation code in Hosting and is not described by Governance |
| C-2 | `IEngineParametersProvider` and `NullEngineParametersProvider` in `Ifx.Engines` (ADR-036) | **Conflicts** | Same quote as C-1: the interface carries a business operation (decision parameters for a game) between the Manager and an Engine. A null default is permitted only for a technical provider ("A no-op implementation can be a default where the contract explicitly permits that behavior", Ifx scope). **Fallback F-3 (conforming):** `Access.Catalog` publishes the parameter text through its own contract (`GetGameAsync` already returns `ParametersText`); `Manager.Session` reads it from `Access.Catalog` (Manager to Access is allowed) and passes the text to the Engine's start operation. No provider interface or null default exists. This agrees with `data-access-standards#rules` ("An Access component may own storage and retrieval of versioned decision parameters ... The responsible Engine applies the business rules and validates the business meaning") and with `architecture-and-vbd-boundaries` ("Obtain approved stored parameters through Access contracts"); no rules interpreter is introduced |
| C-3 | `Pile<TItem>` in `Ifx.Piles` (ADR-035) | **Conditionally conforms** | Ifx scope: "A bounded buffer can have capacity and ordering rules that apply to any element type" and "Use neutral names for technical types and test whether the same API and rules apply in an unrelated business domain." An immutable ordered sequence passes only if its API and invariants are generic. The names `Pile`, `draw` and `top`, and an operation that builds from a "canonical list and an arrangement" are card-shaped. **Condition:** the IFX AA renames it neutrally (an immutable ordered sequence with `Count`, `First`, `RemoveFirst`, `Append` and `Reorder(arrangement)`) and states its invariants in its Detailed Design, and the SA records the independent technical reason it changes. **Fallback:** each card Engine writes its own pile (ADR-025) |
| C-4 | Null providers in the suite-local Ifx (CEO clarification) | Conforms when technical | A null default of a technical provider interface is allowed. C-2 is the only null default planned and is business-bearing; with F-3 the suite-local Ifx has no null provider, and the ruling stays available for a later technical need |
| C-5 | `Util.Randomness` as a static helper (ADR-032) | Conforms | `util-components`: "Choose a static helper, a wrapper around an external subsystem, or a single entry library backed by a private VBD stack". It holds no business content (integer arrangements). No hidden stack is used |
| C-6 | Access owns the catalog and game state; in-memory default (ADR-031) | Conforms | `data-access-standards#rules`: "Assign each authoritative suite data store to an Access component, including in-memory stores that retain records across calls" |
| C-7 | Response shape and `vc.Ifx` envelope (ADR-034) | **Mandated** | `architecture-and-vbd-boundaries`: "Component responses carry `Success`, `ErrorsCollection`, and `FaultsCollection`." The shape is no longer a CEO choice. Using `vc.Ifx` `ComponentResponse<T>` is the means: Ifx `Contracts.md`: "Ifx supplies the generic `ComponentResponse<T>` envelope and the component defines the business meaning of `T`" |
| C-8 | A Client references Engine `.Contract` types (type-only) | Needs an approved interaction | `contracts-and-public-surface#rules`: "Consumers reference the published owner contract through an approved interaction." This design records IX-09 for it (5.7); the closed hierarchy says "A Client must never call an Engine", so the SA confirms a type-only reference is allowed. Under F-1 the Client references the per-game Manager contract only and this question disappears |
| C-9 | Engines call no component although the hierarchy permits Engine to Access | Conforms (stricter) | Purity is a design choice (ADR-024); `Engine -> Access` stays available if the CEO prefers Engines to read parameters themselves |

**Decisions needed from the CEO:** C-1 (ADR-033), C-2 (ADR-036), C-3 (ADR-035, conditional). The CEO may also keep a ruling over Governance wording only through an approved Governance exception or change; the SA cannot approve that.

> [!warning] Pending CEO decisions
> C-1 (generic engine interface in Ifx), C-2 (parameter provider in Ifx) and C-3 (Pile naming, conditional) conflict with Governance text or need an IFX AA rename. Conforming fallbacks F-1, F-3 and the C-3 rename are recorded above. Until the CEO decides, the documents keep the ruled baseline so each choice stays visible.

### 5.0.4 Decisions pending and design impact

If the CEO accepts F-1, F-3 and the C-3 fallback, the suite-local Ifx is empty and `src/ifx` is not created; sections 4.1, 5.0 to 5.3, 5.5 and the interactions change as ADR-033, ADR-035 and ADR-036 state. The documents keep the ruled baseline until the decision so each choice stays visible.

### 5.0.5 Dependency note for Clients

A Client must construct an Engine's `TMove` and read its `TView`, so it references each game's Engine `.Contract` for those types only; it never calls an Engine. The Manager is the only caller of an Engine (ADR-033). If the CEO prefers no Client-to-Engine type reference, the fallback is per-game Managers (ADR-033).

### 5.1 Allowed dependency direction (closed hierarchy)

| Caller | May call |
| --- | --- |
| Client (MAUI, Blazor) | `Manager.Catalog` and `Manager.Session` (closed per game). Type-only reference to each game's Engine `.Contract` (5.0.5) |
| Manager.Catalog | `Access.Catalog` |
| Manager.Session | Any Engine through the Ifx engine interface only; `Access.GameState`; `Util.Randomness` (when `ArrangementSize` is above 0); `IEngineParametersProvider` (a null default or the `Access.Catalog` service; ADR-036) |
| Engine | Nothing in the suite; implements the Ifx engine interface and uses Ifx types |
| Access | Nothing in the suite |
| Any | Any Util; the universal `vc.Ifx` and the suite-local Ifx declarations and generic types |

No Client calls an Engine or Access. No Engine calls an Engine. No Manager calls a Manager. A consumer references only the owning component's `.Contract` project, never its `.Service`, and never copies its types. Ifx is referenced by everyone that implements or consumes its interfaces and calls nothing.

### 5.2 Ownership and translation

- Each component's `.Contract` project holds its interface, requests, responses, objects, enumerations and reason codes. Nothing else is public.
- **Business objects are never shared and never in Ifx.** Not shared: result, move, view, card, rank, suit, deck order, hand, square, player or role, rejection and outcome types. Each Engine owns its own; duplication across Engines is accepted over coupling.
- **Manager to Engine** passes the Engine's own types through the generic Manager (`TMove`, `TView`, `TOutcome`), so no translation of game objects happens there; the Manager treats them as opaque. **Manager to Access** translates: the Manager maps its own session record to `Access.GameState` objects (the Engine's snapshot text travels as the opaque board text) and maps `Access.Catalog` objects to its own. **Client to Manager**: the Client maps the Manager's session view to its own view models.
- Unaltered results (SHELL-FR-003): the Manager returns the Engine's view and outcome unchanged; a test proves it never changes or hides a result.
- The response envelope (`Success`, `ErrorsCollection`, `FaultsCollection`, from `contracts-and-public-surface`) is the universal `vc.Ifx` `ComponentResponse<T>` (ADR-034).

### 5.3 Contracts by component

Members are fixed in each component's Detailed Design by its AA. This is the owned vocabulary. Names use ontology terms at revision 1.

| Component | Contract (own operations) | Owned objects |
| --- | --- | --- |
| Manager.Catalog | `ListGamesAsync(ct)`, `GetRulesAsync(gameKey, ct)` | `CatalogEntry` (game key, name, category, availability, planned sequence), `GameCategory`, `RulesSection` |
| Manager.Session | `ISessionManager<TMove, TView, TOutcome>`: `StartSessionAsync(playerNames, ct)`, `ApplyAsync(sessionId, move, ct)`, `GetViewAsync(sessionId, seat, ct)`, `StartAgainAsync(sessionId, ct)`, `LeaveSessionAsync(sessionId, ct)`. The implementation `SessionManager<TState, TMove, TView, TOutcome>` is closed per game by composition | `SessionView<TView, TOutcome>` (session id, the Engine's own view, the Engine's own outcome or none, revision), `SessionRecord` (its own record that it maps to `Access.GameState`); the game types are the Engines', passed through |
| Access.Catalog | `ListGamesAsync(ct)`, `GetGameAsync(gameKey, ct)` (the JSON catalog document is parsed inside Access) | `CatalogGame` (key, name, category, sequence, shipped flag, `RulesText` sections, `ParametersText` opaque JSON text per game, never interpreted by Access; ADR-036), `CatalogRulesSection` |
| Access.GameState | `CreateAsync(gameKey, state, ct)`, `ReadAsync(sessionKey, ct)`, `ReplaceAsync(sessionKey, state, ct)`, `RemoveAsync(sessionKey, ct)`; the default implementation is in memory (ADR-031) | `GameStateRecord` (`SessionKey`, `GameKey`, `Players` list of `StatePlayer` name and seat, `Board` text written and read by the owning Manager and never interpreted by Access, `Revision` counter for stale-write rejection), `StatePlayer`, `SessionKey` |
| Util.Randomness | `CreatePermutation(count)`, `CreateSeededPermutation(count, seed)` (ADR-032) | `Permutation` (a list of distinct integers 0 to count minus 1) |
| Ifx.Engines | `IRefereeingEngine<TState, TMove, TView, TOutcome>` (section 5.0.1) and `IEngineParametersProvider` (`GetParametersText(gameKey)`; `NullEngineParametersProvider` returns empty text); declarations and the null default only | none (no business object) |
| Ifx.Piles | `Pile<TItem>`: abstract, immutable, ordered; count, top, draw, add, build from a canonical list and an arrangement; no card information (ADR-035) | none |
| Engine `TicTacToeRefereeing` | The interface members; `TMove` carries place mark (mark, cell) | `TicTacToeState`, `TicTacToeMark`, `TicTacToeCell`, `TicTacToeMove`, `TicTacToeView`, `TicTacToeOutcome` |
| Engine `CheckersRefereeing` | The interface members; `TMove` carries move piece (from, to) | `CheckersState`, `CheckersSquare`, `CheckersPiece` (man or king), `CheckersSide`, `CheckersMove`, `CheckersView`, `CheckersOutcome` |
| Engine `ChessRefereeing` | The interface members; `TMove` carries move piece (from, to; queen promotion automatic) | `ChessState`, `ChessSquare`, `ChessPiece`, `ChessSide`, `ChessMove`, `ChessView`, `ChessOutcome` |
| Engine `SolitaireRefereeing` | The interface members; `TMove` carries draw card or move cards (source, destination) | `SolitaireState`, `SolitaireCard`, `SolitaireMove`, `SolitaireView`, `SolitaireOutcome` |
| Engine `GinRummyRefereeing` | The interface members; `TMove` carries draw card (source), discard, knock, gin and confirm hand-over; `StartAgain` is the next hand or a new game | `GinRummyState`, `GinRummyCard`, `GinRummyHand`, `GinRummyMove`, `GinRummyView` (redacted per seat), `GinRummyOutcome` |
| Engine `FiveCardStudRefereeing` | The interface members; `TMove` is empty (the deal is the start) | `FiveCardStudState`, `FiveCardStudCard`, `FiveCardStudHand`, `FiveCardStudRank`, `FiveCardStudMove`, `FiveCardStudView`, `FiveCardStudOutcome` |

Operation conventions: Engines are synchronous and pure (CPU-bound, no I/O, no cancellation token); Manager and Access operations are asynchronous, end in `Async` and take `CancellationToken` last. Every operation returns the response envelope. A rejected action is `Success = false` with an error holding a stable reason code and display text (ontology `game/reject-move`), the session unchanged, and the Manager returns the unchanged view with it. Each Engine's canonical card order is defined in its Detailed Design (rank within suit within suit order); the arrangement is a list of integers it maps to that order. The Engine never shuffles.

### 5.4 How the shell discovers games without a god interface

1. **Catalog** is data owned by `Access.Catalog`: a JSON document of games (key, display name, category, planned sequence, shipped flag), their rules text and, if ADR-036 is accepted, opaque parameter text, parsed inside Access into its own `CatalogGame` objects. `Manager.Catalog` turns the list into its own `CatalogEntry` list, marking unshipped games unavailable, and serves the rules text. It knows nothing about Engines or `Manager.Session`.
2. Each **Client** owns a screen per game keyed by the catalog game key. The screen resolves the `ISessionManager<TMove, TView, TOutcome>` closed over that game's own Engine types. A catalog entry that is available but has no screen in a client is shown as unavailable by that client (INT-S1).
3. **Manager.Session** drives the Engine through the Ifx engine interface only; it does not know which game it runs beyond its closed type arguments and game key. It persists and reloads state through `Access.GameState`.
4. **Hosting.Composition** registers each Engine as `IRefereeingEngine<...>`, closes `SessionManager<...>` per game, and registers Access and Util. It adds no contract.
5. Adding a game: its Engine (new component), one entry in the catalog JSON, one closed registration, one screen per client. No existing contract changes and the Manager does not change.

### 5.4.1 Game state persistence and Engine purity

Engines stay pure and never call Access. The Manager is the only caller of `Access.GameState` and:

1. **Save.** After `Apply`, `Start` or `StartAgain` succeeds, the Manager calls the Engine's `Snapshot(state)` (text, owned and versioned by the Engine) and sends it as `GameStateRecord.Board` with the player names to `Access.GameState` (`CreateAsync` or `ReplaceAsync`). It stores nothing for a rejection.
2. **Load.** The Manager reads the record and calls the Engine's `Restore(text)`, which validates it and returns a state or a rejection. Access never interprets the text, so it needs no game type.
3. The record `Revision` rises on each replace; a stale replace is rejected by Access (second window, double submit).
4. Discard on leaving (OQ-01) is `Access.GameState.RemoveAsync`; nothing outlives the process (OQ-02). A future durable store changes only `Access.GameState` (ADR-031).

### 5.5 Project layout

Default .NET suite layout applies with `vc.Gamer.slnx` at the root and solution folders matching physical paths.

```text
docs/docs.csproj
src/client/desktop/vc.Gamer.Client.Maui
src/client/web/vc.Gamer.Client.Blazor
src/component/access/catalog/vc.Gamer.Access.Catalog.{Contract,Service}   (embeds its JSON document)
src/component/access/gamestate/vc.Gamer.Access.GameState.{Contract,Service}
src/component/engine/boardgames/vc.Gamer.Engine.BoardGames.{Contract,Service}   Tic-Tac-Toe, Checkers, Chess (ADR-038)
src/component/engine/cardgames/vc.Gamer.Engine.CardGames.{Contract,Service}     Solitaire, Gin Rummy, Five-Card Stud
src/component/manager/catalog/vc.Gamer.Manager.Catalog.{Contract,Service}
src/component/manager/gamesession/vc.Gamer.Manager.GameSession.{Contract,Service}   one Manager for every game (ADR-038)
src/component/util/randomness/vc.Gamer.Util.Randomness.{Contract,Service}
src/hosting/vc.Gamer.Hosting.{Composition,AppHost,ServiceDefaults}
src/ifx/vc.Gamer.Ifx.Engines                                        suite-local Ifx, declarations and null defaults
src/ifx/vc.Gamer.Ifx.Piles                                          only if ADR-035 is accepted
tests/unit/{client,component,ifx,hosting}
tests/integration
```

There is no shared client folder. `src/ifx` is the default layout's suite-local Ifx location; it holds only the two layers' suite-local part (section 5.0). The single layout exception is **E-2** (Util sits under `src/component/util`, because the default layout has no Util location), recorded in ADR-020. Each unit test project mirrors one component and references only that component's `.Contract` and `.Service`. The universal `vc.Ifx` is a NuGet package, not a project in the solution.

### 5.6 Language and code constraints

.NET per `global.json` (SDK 11.0.100); libraries target `net11.0`; C# 14 pinned (`LangVersion` 14); nullable enabled. No underscore-prefixed private fields. Every asynchronous method ends in `Async` and takes a `CancellationToken` as its last parameter. Constructor order: logger first, component dependencies, then framework dependencies. Handler placement under `Internal/Handlers`. Component responses use the Ifx response shape from the universal `vc.Ifx` (`ComponentResponse<T>` with `Success`, `ErrorsCollection`, `FaultsCollection`; ADR-034). One namespace per project root, file-scoped, one top-level type per file, `vc.` prefix.

### 5.7 Boundary type inventory (`structure#boundary-type-inventory`)

Every public type that crosses a component boundary, with its single owner. Contract revision is 1 (draft) for all. Technical wrappers have a technical owner. A row marked **pending** depends on a CEO decision in 5.0.3 and blocks approval until decided.

| Type (including generic arguments) | Interaction | Defining project | Single owner | Approved consumers | Rev |
| --- | --- | --- | --- | --- | --- |
| `ComponentResponse<T>`, `Error`, `Fault` (technical envelope) | every operation | upstream `vc.Ifx` package (c1cc15a) | Ifx (technical) | all components | pkg 5.0.6 |
| `CatalogGame`, `CatalogRulesSection` | IX-Catalog: `Manager.Catalog` and `Manager.Session` to `Access.Catalog` | `Access.Catalog.Contract` | Access.Catalog | `Manager.Catalog`, `Manager.Session` (F-3) | 1 |
| `CatalogEntry`, `GameCategory`, `RulesSection` | Client to `Manager.Catalog` | `Manager.Catalog.Contract` | Manager.Catalog | MAUI client, Blazor client | 1 |
| `GameStateRecord`, `StatePlayer`, `SessionKey` | `Manager.Session` to `Access.GameState` | `Access.GameState.Contract` | Access.GameState | `Manager.Session` | 1 |
| `Permutation` | `Manager.Session` to `Util.Randomness` | `Util.Randomness.Contract` | Util.Randomness | `Manager.Session` | 1 |
| `ISessionManager<TMove,TView,TOutcome>`, `SessionView<TView,TOutcome>` | Client to `Manager.Session` | `Manager.Session.Contract` | Manager.Session | MAUI client, Blazor client | 1 |
| `SessionRecord` | internal to `Manager.Session` | `Manager.Session.Service` (not public) | Manager.Session | none | 1 |
| Per-game `<Game>State`, `<Game>Move`, `<Game>View`, `<Game>Outcome`, cards, squares, hands (as `TState`, `TMove`, `TView`, `TOutcome` arguments) | `Manager.Session` to Engine; Client reads `TView` and builds `TMove` | `<Game>Refereeing.Contract` | the one Engine | `Manager.Session` (opaque), Clients (type-only, IX-09, C-8) | 1 |
| `I<Game>RefereeingEngine` (per-game Engine contract, ADR-040) | `Manager.GameSession` to Engine | `Engine.BoardGames.Contract`, `Engine.CardGames.Contract` | the owning Engine family | `Manager.GameSession` (through private adapters; `IGameEngine` is internal to the Manager) | 1 |
| Engine parameters | none: constants in each Engine (ADR-040); no provider type exists | n/a | n/a | n/a | n/a |
| Card piles | internal to each card Engine (ADR-040); not shared | each card Engine `.Service` | the card Engine | none | n/a |

No type has two owners (ADR-040 resolves C-1 to C-3; built in C2-0 on 2026-12-13, with VT-F-01 to VT-F-05 in `LayeringTests`). The reconciliation against 5.3 shows no 5.3 type missing here.

**Legal moves (C2-3, CEO request 2026-12-13).** `IGameSessionManager` gains `GetLegalActionsAsync(sessionId)`, the list of `GameAction`s the players may take now, and `ValidateActionAsync(sessionId, action)`, a success or the rules' own rejection, neither changing the session. Each `I<Game>RefereeingEngine` owns legality through a `LegalMoves(state)` operation (Chess already had one); every engine builds the list by trying candidate moves against its own `Apply`, so playing and listing cannot disagree. The private adapters map engine moves to the typed session actions, and `ValidateActionAsync` runs the same `Apply` and discards the result. Five-Card Stud has one action, the showdown, decided by `Showdown`; dealing the next Gin hand is listed as `GinNextHandAction` when a hand is over. A finished game rejects the request with the engine's no-active-game reason.

### 5.8 Diagrams

Names and directions match sections 4.1 and 5.1 (baseline design, before the CEO decisions in 5.0.3).

```mermaid
flowchart TD
    Client[Client: MAUI / Blazor] --> MC[Manager.Catalog]
    Client --> MS[Manager.Session]
    MC --> AC[Access.Catalog]
    MS --> AC
    MS --> AG[Access.GameState]
    MS --> UR[Util.Randomness]
    MS --> E[Engines: TicTacToe / Checkers / Chess / Solitaire / GinRummy / FiveCardStud Refereeing]
    E -. technical types .-> IFX[Ifx: vc.Ifx + suite-local]
    MS -. technical types .-> IFX
```

Start-session activity (use case: start a game; one flow):

```mermaid
flowchart TD
    S([Start]) --> G[Client requests start with player names]
    G --> P[Manager.Session reads parameter text from Access.Catalog]
    P --> Q{Parameters found?}
    Q -- no --> F1[Return failure response: unknown game]
    Q -- yes --> R{Engine needs arrangement?}
    R -- yes --> U[Util.Randomness creates permutation]
    R -- no --> N[Continue]
    U --> N
    N --> T[Engine starts game from parameters, players, arrangement]
    T --> V{Engine accepted start?}
    V -- no --> F2[Return rejection with reason code]
    V -- yes --> W[Access.GameState creates record]
    W --> X{Stored?}
    X -- no --> F3[Return fault response, nothing started]
    X -- yes --> Y[Return session view]
    F1 --> E1([End])
    F2 --> E1
    F3 --> E1
    Y --> E1
```

The closed dependency hierarchy (section 5.1) drawn as layers; an arrow points only at an allowed dependency:

```mermaid
flowchart TD
  subgraph L_CLIENT["Client (MAUI, Blazor)"]
    MAUI[Client.Maui]
    BLAZOR[Client.Blazor]
  end
  subgraph L_MANAGER["Manager"]
    CAT[Manager.Catalog]
    SES[Manager.Session]
  end
  subgraph L_ENGINE["Engines, pure rules"]
    TTT[TicTacToe Refereeing]
    CHK[Checkers Refereeing]
    CHS[Chess Refereeing]
    SOL[Solitaire Refereeing]
    GIN[Gin Rummy Refereeing]
    FCS[Five Card Stud Refereeing]
  end
  subgraph L_SUPPORT["Support: Ifx, Access, Util"]
    IFX[Ifx.Engines + Ifx.Piles + vc.Ifx]
    ACC[Access.Catalog + Access.GameState]
    UTIL[Util.Randomness]
  end
  MAUI --> CAT
  MAUI --> SES
  BLAZOR --> CAT
  BLAZOR --> SES
  SES --> TTT
  SES --> CHK
  SES --> CHS
  SES --> SOL
  SES --> GIN
  SES --> FCS
  CAT --> ACC
  SES --> ACC
  SES --> UTIL
  TTT -. technical types .-> IFX
  SES -. technical types .-> IFX
```

Local environment launch (GAM-TR-003):

```mermaid
flowchart LR
  DEV[Developer] --> HOST
  subgraph ASPIRE["Aspire AppHost"]
    HOST[Blazor web host + ServiceDefaults]
    DASH[Aspire dashboard]
  end
  BROWSER[Browser] --> HOST
  subgraph MAUIPROC["MAUI app process"]
    COMP[Hosting.Composition: Managers, Engines and Access in-process]
  end
  DEV --> COMP
```

## 6. Composition (summary)

Full ordered sequences are in [[interactions|interactions]]. In outline:

1. A client calls `Manager.Catalog.ListGamesAsync`, shows each game once, and opens the selected game's screen.
2. The screen resolves its game's closed `ISessionManager`. The Manager creates or loads the game-state record through `Access.GameState` (the Engine's `Snapshot` text and `Restore`), asks `Util.Randomness` for an arrangement when the Engine needs one, calls the Engine through the Ifx interface, saves the new state, and returns the session view with the Engine's own view.
3. The client renders only the Manager's session view. Parity (SHELL-AC-07) is verified by the harness comparing what each client shows with that session view; it is not a property of shared presentation code.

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
| Q-13 Ownership | No project references a `.Service` of another component, and no two components share a business type; the suite-local Ifx holds no business type, engine behavior or real provider; each component's contract compiles in isolation | Reference-graph test, Ifx content scan and contract-isolation build (verification design VT-S-01, VT-S-04, VT-S-05) |

## 8. Technology decisions and choices needed from the EA

| Item | SA choice | EA action |
| --- | --- | --- |
| .NET | SDK 11.0.100 per `global.json` | Confirm |
| MAUI target | Windows only first; Android, iOS, macOS deferred (shell document) | Confirm and record MAUI version |
| Blazor hosting model | Blazor Web App, interactive server (ADR-009) | Confirm or select WebAssembly |
| Response shape and helpers | Universal upstream `vc.Ifx` consumed as a helper library (ADR-034). Verified at pin c1cc15a: package `vc.Ifx`, version prefix 5.0.6, targets `net10.0` (consumable from `net11.0`) | Confirm the package source and the net10.0-to-net11.0 consumption, and that the packaged analyzers' Engine, Manager and Access rules agree with this design |
| Aspire | AppHost with ServiceDefaults; version aligned to SDK | Record version |
| Supported browsers | Evergreen desktop browsers | Record |
| Test frameworks | As recorded by TA | TA |

## 9. Impacted components and downstream information

Impacted components: all new. The PM needs: the component list (section 4.1), contract publication order per component (the suite-local Ifx declarations first, since every Engine implements them; then each component publishes its own contract before its service, and a consumer waits only for the contracts it calls: Engine and Access and Util contracts, then the Manager that calls them, then the clients), and the open items in [[validation|validation]]. Delivery order is in the [[project-plan|project plan]]. Test Architect impact: contract tests per owning component, fixture permutations, perft, the parity harness comparing each client with its Manager's session view, keyboard and screen-reader scenarios per client.

## 10. Revision 0.6.0 design changes (2026-12-13)

Authoritative over sections 4 to 6 where they differ. Source: [[decisions|ADR-038 to ADR-040]], [[../business/requirements/ui-look-and-feel|UI requirements]], [[../business/requirements/backgammon|Backgammon requirements]]. Draft; CEO approval pending.

### 10.1 Engine port ownership (ADR-040, Option B)

| Item | Design |
| --- | --- |
| Owning components | `Engine.BoardGames` owns the board-game engine port in `Engine.BoardGames.Contract`. `Engine.CardGames` owns the card-game engine port in `Engine.CardGames.Contract`. Each family states one shared volatility and why its games can substitute for one another (the lifecycle and action shape of that family); the two families are kept distinct because their rules, hidden information and arrangement needs change independently |
| Manager | `Manager.GameSession.Service` calls each family through its own contract and normalizes the results behind a private adapter into the client-facing session view and action types in `Manager.GameSession.Contract`. Engine contract ownership is unchanged by the adapter |
| Dependencies | The upward reference from `Engine.*.Service` to `Manager.GameSession.Contract` is removed. Engines reference only their own family contract and `vc.Ifx`. `IGameEngine` is removed from `Manager.GameSession.Contract` |
| Ifx | The suite-local Ifx is a standing part of the system design by default (CEO, 2026-12-13, section 10.5); ADR-040 only decides that the three earlier candidates do not go into it. ADR-035 (`Pile`) is rejected: each Engine keeps its own pile type and the duplication is intentional because the rules change independently (`decomposition`). ADR-036 is rejected in Ifx form: parameters are constants in the Engine; `Access.Catalog` publishes tunable parameters only when wanted (F-3) |
| Client references | Clients reference `Manager.GameSession.Contract` and `Manager.Catalog.Contract` only (ADR-027, ADR-038). Conflict C-8 is resolved: no Client-to-Engine type reference exists |
| Impact | `IGameEngine` moves into two family contracts; the adapter is new code in `Manager.GameSession.Service`; the architecture and contract tests change. This is construction work and needs the `planned` gate |

### 10.2 Presentation (ADR-039; UI-FR-001 to 006)

Presentation is client-owned (ADR-027); there is no shared presentation project. Each client has its own implementation of the same design.

| Concern | Owner and design |
| --- | --- |
| Fluent 2 theme and icons | Per client: Fluent UI Blazor in Blazor; a Fluent 2 token `ResourceDictionary` and the Fluent System Icons font in MAUI. Tokens cover colour, type, spacing, elevation and motion, with light, dark and high-contrast themes. Every icon has an accessible name equal to its label |
| Art assets | Card decks, boards, piece sets, backgammon checkers, dice and cube faces, each in Heritage and Midnight, are static assets vendored under each client with a provenance record (AI-generated). Manifests (`deck`, `board`, `pieces`) give geometry so the clients draw pieces over boards. None are fetched at run time. The selected deck and theme is a client preference persisted by the client; it never reaches an Engine or the Manager |
| Card and board interaction | Select or drag, legal targets, deal, draw and move animation, reduced-motion support. Legal targets and rejection reasons come from the Engine's view through the Manager; clients never compute rules |
| Rules and how-to-play (UI-FR-006) | Rules text ("how the game works") is business content held in `Access.Catalog`, read through `Manager.Catalog.Contract` (a rules and help section per game, with the existing game row), so both clients show identical words. Controls text and coach marks ("how it is played") name client interactions and are owned by each client. The first-play flag is a client preference. Engines are not involved |
| Parity | SHELL-AC-07 pattern extends to deck, theme, help text and coach-mark state; the harness compares each client with the Manager's views and the Catalog's text |

### 10.3 Backgammon (later phase)

Backgammon is a later construction phase (CEO 2026-12-13). Design intent, to be refined when the phase starts: a new Engine inside the `Engine.BoardGames` family (subject to the family substitutability statement in 10.1, which the SA must confirm because Backgammon adds dice, a bar and a doubling cube); dice come from `Util.Randomness` through the Manager like arrangements, so tests can fix the rolls; the doubling cube, gammon and backgammon scoring are Engine rules (BG-BR-007, BG-BR-010); a catalog row and help text; client screens using the supplied art. No existing contract changes (Q-12). Volatility, ontology entries and the Engine contract are not designed yet.

### 10.5 Suite-local Ifx as a default component (CEO, 2026-12-13)

The CEO directed that the suite-local Ifx library is created once the initial system design is complete, and that it is part of the system design by default. This replaces the statement in ADR-040 and 10.1 that the Ifx "is not created".

| Item | Design |
| --- | --- |
| Status | Standing component of the design, owned by the Ifx AA (`architecture-and-vbd-boundaries`: "The IFX Application Architect owns the suite-local IFX design"). Created as the first construction step of cycle 2 (C2-00), after the `planned` gate, before C2-0. The SA approves any cross-component change it causes |
| Initial content | The project exists with no business content. Nothing is added to it until a candidate passes the Governance Ifx scope test (responsibility, public API, invariants and dependencies, with neutral names and the same API and rules valid in an unrelated domain). ADR-033, ADR-035 and the Ifx form of ADR-036 stay rejected because they fail that test |
| Allowed content | Interfaces for technical capabilities, business-free abstract generic types, technical helpers and envelopes, technical provider interfaces with a null default only where the caller can safely proceed without the provider's effects (`architecture-and-vbd-boundaries`) |
| Not allowed | Business information, Engine behavior, real provider implementations, Manager-to-Engine or other component business-operation interfaces |
| Relation to `vc.Ifx` | The universal `vc.Ifx` package stays read-only and is consumed unmodified. The suite-local Ifx may reference it. Nothing is written to `vc.Ifx` |
| Verification | VT-S-04 (Ifx content scan) runs against it from creation; the project compiles in isolation and no component references it as a business owner |
| Layout | Project name and folder follow the layout rule (ADR-038 capability folders); the Ifx AA fixes the exact capability names in Detailed Design |

### 10.4 Open items

- CEO approved this revision on 2026-12-13 with the vc.Ifx read-only constraint above. Still open: the ontology, verification design and plan also need updating for ADR-040, UI-FR-006 and Backgammon before the four approvals are requested.
- The Ifx artifact record (version, source revision, digest) for `vc.Ifx` 0.5.1 and the local package feed `ifx-local` is an EA action.
- Q-03 timing targets cover animation and drag responsiveness only once the UI increments define them (TA).
