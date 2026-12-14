---
title: Gamer project plan
address: suite/plan/project-plan
owner: agent/pm
status: draft
version: 0.5.13
last_updated: 2026-12-13
tags: [gamer, plan, schedule]
---

# Gamer project plan

PM plan for the seven-game suite under the CEO launch decision of 2026-12-07 ([[status|status]]). The CEO acts as Scribe, auditor and approver under the waiver. The gate is `planned` (CEO approvals 1 to 4 recorded 2026-12-13 as visionarycoder); items 5 to 12 of section 9 remain open and are confirmed before the increments that depend on them. **Revision 0.5.0 (2026-12-13)** resolves the three Governance conflicts as the CEO accepted in ADR-040 (engine-family contracts, per-Engine piles, parameters as constants or through `Access.Catalog`; the suite-local Ifx receives none of the candidates; per the CEO it is still created, with no business content, as C2-00, and the old I1 Ifx work items for those candidates are removed) and adds section 4.1, the UI and Backgammon cycle. The universal `vc.Ifx` package is read-only: no work item writes to it (CEO, 2026-12-13). The per-game Manager items of the older revisions do not return; ADR-038 and ADR-040 govern. **Revision 0.4.0 (2026-12-08)** follows the re-pin (Governance a829ee5, Ifx c1cc15a, Agentic 8e1c9e9). Design approval is held for the CEO decision on three Governance conflicts: ADR-033 (generic engine interface in Ifx), ADR-036 (parameters provider and null default in Ifx) and ADR-035 (neutral rename), see [[system-design|system design]] 5.0.3. If the CEO adopts the conforming fallbacks (F-1 per-game Managers, F-3 parameters through `Access.Catalog`, per-Engine piles), the suite-local Ifx is not created and the I1 Ifx work items are removed while the per-game Manager work items return in I2 and I4 to I8. Any earlier design approval is reset by this revision. ADR-034's response shape is mandated by Governance. **Revision 0.3.0** applies the CEO rulings on two Ifx layers (universal `vc.Ifx` consumed as a package, plus a restricted suite-local Ifx with null provider defaults only; ADR-030), Access-only storage (ADR-031), Util-only randomness (ADR-032), and records for CEO decision one generic Session Manager (ADR-033), the `vc.Ifx` envelope (ADR-034), `Pile<TItem>` (ADR-035) and catalog parameters (ADR-036). The plan has one Session Manager, a foundation increment that publishes the suite-local Ifx first, and per-component contract publication. If the CEO rejects ADR-033 the per-game Manager work items of revision 0.2.0 return in I2 and I4 to I8.

## 1. Inputs

| Input | Revision | State |
| --- | --- | --- |
| [[ontology|Ontology]] | 0.6.0, entries at revision 1 | Draft, unapproved, no digest |
| [[requirements-inventory|Requirements inventory]] | 0.2.3 | Draft |
| [[system-design|System design]], [[interactions|interactions]], [[decisions|decisions]], [[validation|validation]] | 0.4.0 each | Draft |
| [[verification-design|Verification design]] | 0.4.0 | Draft |

## 2. Delivery sequence

Order follows the CEO instruction: foundation (build, suite-local Ifx, `vc.Ifx` consumption check, `Util.Randomness`, `Access.Catalog`, `Access.GameState`), shell, Tic-Tac-Toe as the earliest complete use case, then Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud, then the clients. Two PM refinements need CEO confirmation (section 9, items 9 and 10): (a) a **client walking skeleton** (increment 3) puts Tic-Tac-Toe through a real entry point early, because project delivery requires the earliest complete use case to reach a real entry point and a Manager-only run is not one; (b) system design section 9 cited the order Checkers, Solitaire, Gin Rummy, Five-Card Stud, Chess from GAM-IN-002, and this plan moves Chess second as instructed. No dependency prevents it; all engines are independent of each other and the single Session Manager serves every game.

```
I1 Foundation -> I2 Shell + Tic-Tac-Toe -> I3 Client walking skeleton (TTT) -> I4 Checkers -> I5 Chess
   -> I6 Solitaire -> I7 Gin Rummy -> I8 Five-Card Stud -> I9 Client completion and release
```

Each increment is complete only when its integration gate (section 7) passes. I4 to I8 each depend only on I1 to I3 and may run in parallel when capacity allows; the table keeps them sequential by default so the clients absorb one new game at a time.

Delivery pattern per component (standard `contracts-and-public-surface`): the AA publishes the contract; Production Developer implements the service while an independent Test Developer writes tests from the contract and verification design; the TA accepts evidence.

## 3. Roles

| Role | Work |
| --- | --- |
| PO | Ontology and requirement dispositions, acceptance of each journey (UAT), terminology review at closure |
| SA | System design changes, conformance, interaction approval |
| TA | Verification design, fixtures, test-plan approval, evidence acceptance |
| EA | Technology confirmations (section 9) |
| Engine AA, Manager AA, Access AA, Util AA, Client AA, DevOps AA | Detailed Design and contracts for their components; each AA publishes only its own component's contract (component table in the system design) |
| Production Developer (PD) | Service and client implementation |
| Test Developer (TD) | Tests, fixtures and harnesses; independent of the PD of the same component |
| Infrastructure AA and Developer | Workspace and CI capacity; the Windows runner for MAUI UI automation |
| Governance Auditor and Scribe | Waived by the CEO |

## 4. Increments

Work item IDs are `WI-<increment>-<nn>`. Dependencies are within the increment unless stated. Each production item has a paired test item by an independent TD.

### I1 Foundation

| Outcome | Entry addresses (revision 1) |
| --- | --- |
| Foundation with two Ifx layers and no business sharing: component ownership (GAM-SH-003, GAM-IN-001..003 direction), the suite-local Ifx (engine interface, null parameters provider, optional `Pile<TItem>`), the two Resource Access components for the catalog JSON and game state, and the randomness source (OQ-07) | `ontology/shell/component-ownership`, `ontology/shell/catalog`, `ontology/game/rules-engine`, `ontology/cards/deck` (the notion only; each card Engine owns its own deck object) |

| WI | Work | Role | Depends on |
| --- | --- | --- | --- |
| WI-1-01 | Solution skeleton: `global.json`, build props (C# 14, nullable, warnings as errors, central packages), layout per system design section 5 including exception E-2 only, `src/ifx` for the suite-local Ifx | DevOps AA design; PD | none |
| WI-1-02 | Detailed Design and contract: Access.Catalog (JSON document schema, rules text, opaque parameter text, embedded resource, parameters provider service), Access.GameState (record envelope, revision, opaque board JSON), each by its own AA with its own objects | Access AA | design gate |
| WI-1-03 | Publish the suite-local Ifx (`Ifx.Engines`, and `Ifx.Piles` if ADR-035 is approved) by the Ifx AA, then the two Access contracts and the Util.Randomness contract, each separately | Ifx AA, Access AA, Util AA | WI-1-02, WI-1-06 design, WI-1-09 |
| WI-1-04 | Implement Access.Catalog and Access.GameState (in memory and embedded JSON) and the null parameters provider and, if approved, `Pile<TItem>` in Ifx | PD | WI-1-03 |
| WI-1-05 | Access tests (FX-CATALOG, FX-STATE), Ifx tests with a non-business item type and null provider, per component in its own test project; no shared test kit | TD, TA | WI-1-03 |
| WI-1-06 | Util.Randomness design (specified seeded algorithm, fixture variant), implementation and tests | Util AA, PD, TD | none |
| WI-1-07 | CI pipeline: build, unit tests, coverage, layout, reference-graph, no-shared-type and Ifx content scan (VT-S-01..05) | DevOps AA, DevOps | WI-1-01 |
| WI-1-08 | Verification infrastructure: Windows runner capable of MAUI UI automation, Playwright browsers | Infrastructure AA and Developer, TA acceptance | WI-1-07 |
| WI-1-09 | Confirm consumption of the pinned universal `vc.Ifx` (c1cc15a, ADR-034): restore the `net10.0` package from `net11.0` projects, package feed, analyzers produce no false positives against this design | EA, SA | CEO decision |

Exit: Ifx, Util and the two Access components built and tested; CI green including the reference-graph, no-shared-type and Ifx content checks; TA accepts infrastructure.

### I2 Shell and Tic-Tac-Toe (components)

Outcomes: SHELL-FR-001..004, TTT-FR-001..004, TTT-BR-001..007 and the Manager, Access and Engine behavior of the earliest use case.

| Entries (revision 1) | |
| --- | --- |
| Shell | `ontology/shell/shell`, `catalog`, `category`, `game`, `session`, `start-session`, `leave-session`, `result` |
| Tic-Tac-Toe | `ontology/tic-tac-toe/mark`, `board`, `cell`, `place-mark`, `winning-line`, `result` |

| WI | Work | Role | Depends on |
| --- | --- | --- | --- |
| WI-2-01 | Detailed Design and contracts, each owned by its own AA: Manager.Catalog, Manager.Session (generic, closed over the Tic-Tac-Toe Engine types), Engine TicTacToeRefereeing (implements the Ifx engine interface; `Snapshot` and `Restore`) | Manager AA, Engine AA | I1 |
| WI-2-02 | Publish the three contracts, each separately | AAs | WI-2-01 |
| WI-2-03 | Implement Manager.Catalog and Manager.Session (including its record translation to Access and pass-through of Engine objects) | PD | WI-2-02 |
| WI-2-04 | Implement TicTacToeRefereeing | PD | WI-2-02 |
| WI-2-05 | Unit, contract and mapping tests per component in each own test project: VT-SH, VT-TTT-01..12, exhaustive VT-TTT-X, Engine C-01..C-08 and interface conformance, Manager.Session C-09 pass-through | TD | WI-2-02 |
| WI-2-06 | Hosting.Composition with all components registered; catalog consistency check INT-S1 | DevOps AA, PD | WI-2-03, WI-2-04 |
| WI-2-07 | Integration at the composition root: INT-S1, INT-S3, INT-S4 (Manager entry) | TD | WI-2-06 |

Exit: all above pass with TA acceptance. The earliest complete use case is **not** closed until I3.

### I3 Client walking skeleton: Tic-Tac-Toe through both clients

Outcomes: TTT-FR-005; GAM-TR-001, GAM-TR-002, GAM-TR-003 for Tic-Tac-Toe (TTT-AC-13..15); SHELL-AC-05..08 for this game.

| Entries (revision 1) | `ontology/shell/client`, `ontology/shell/aspire-apphost`, plus all I2 entries |
| --- | --- |

| WI | Work | Role | Depends on |
| --- | --- | --- | --- |
| WI-3-01 | Detailed Design: Client.Blazor, Client.Maui (each with its own view models, focus and announcement logic and game screen map), AppHost, ServiceDefaults | Client AA, DevOps AA | I2 contracts |
| WI-3-02 | Implement the Blazor Web App client (TTT screen) | PD | WI-3-01 |
| WI-3-03 | Implement MAUI client (Windows target first, TTT screen) | PD | WI-3-01 |
| WI-3-04 | AppHost, ServiceDefaults, launch documentation | DevOps | WI-3-02 |
| WI-3-05 | Per-client view-model unit tests in each client's own test project; accessibility tests VT-A11Y-01..04 for TTT | TD | WI-3-01 |
| WI-3-06 | Parity harness against both clients (VT-TTT-IP); INT-S2, S4, S5, S6, S9 | TD, TA | WI-3-03, WI-3-04 |
| WI-3-07 | PO UAT of the Tic-Tac-Toe journey (TTT-UC-001..005) on the actual candidate | PO | WI-3-06 |

Exit: **earliest complete use case integrated**: Tic-Tac-Toe played to a result and restarted on Blazor and MAUI, parity identical, AppHost clean start passes.

### I4 Checkers

Outcome: CHK-BR-001..007. Entries: `ontology/checkers/board`, `man`, `king`, `piece`, `capture`, `capture-chain`, `crown`, `result` (revision 1). Resolutions OQ-09, 10, 11.

| WI | Work | Role |
| --- | --- | --- |
| WI-4-01 | Detailed Design and contract: CheckersRefereeing (own square and piece objects; implements the Ifx engine interface; parameter text for the king-only count) | Engine AA |
| WI-4-02 | Implement engine; register it with the Session Manager composition | PD |
| WI-4-03 | VT-CHK-01..07 and property test, Engine contract and conformance tests, Session Manager run over this Engine | TD |
| WI-4-04 | Each client's Checkers screen (own view models); VT-CHK-IP, accessibility VT-A11Y for Checkers on both clients | PD (clients), TD |
| WI-4-05 | PO UAT | PO |

### I5 Chess

Outcome: CHS-BR-001..008. Entries: `ontology/chess/board`, `piece`, `check`, `checkmate`, `stalemate`, `castling`, `en-passant`, `promotion`, `draw-conditions`, `perft` (revision 1). Resolutions OQ-12..14, 15.

| WI | Work | Role |
| --- | --- | --- |
| WI-5-01 | Detailed Design and contract: ChessRefereeing (performance approach per ADR-015; implements the Ifx engine interface) | Engine AA |
| WI-5-02 | Implement engine; register with the Session Manager composition | PD |
| WI-5-03 | VT-CHS-01..06, perft, playout property test, VT-PERF-01, Engine contract and conformance tests | TD |
| WI-5-04 | Each client's Chess screen, VT-CHS-IP, accessibility | PD, TD |
| WI-5-05 | PO UAT | PO |

### I6 Solitaire

Outcome: SOL-BR-001..007. Entries: `ontology/solitaire/tableau`, `foundation`, `waste`, `result`, plus cards entries (revision 1). Resolution OQ-16 (ADR-021, pass counting **PO interpretation, CEO to confirm**).

| WI | Work | Role |
| --- | --- | --- |
| WI-6-01 | Detailed Design and contract: SolitaireRefereeing (own card and pile objects; implements the Ifx engine interface; pass limit parameter) | Engine AA |
| WI-6-02 | Implement engine; register with the Session Manager composition | PD |
| WI-6-03 | VT-SOL-01..07 with fixture arrangements, Engine contract and conformance tests | TD, TA |
| WI-6-04 | Each client's Solitaire screen (piles, pass counter), VT-SOL-IP, accessibility | PD, TD |
| WI-6-05 | PO UAT | PO |

### I7 Gin Rummy

Outcome: GIN-BR-001..007. Entries: `ontology/gin-rummy/meld`, `deadwood`, `discard-pile`, `turn-sequence`, `knock`, `gin`, `undercut`, `target-score` (revision 1). Resolutions OQ-08, 17, 18; ADR-012, ADR-016 (**CEO review**).

| WI | Work | Role |
| --- | --- | --- |
| WI-7-01 | Detailed Design and contract: GinRummyRefereeing including view redaction and its own card and hand objects (hand-over is a move value; stored board holds both hands, never returned by the Manager) | Engine AA |
| WI-7-02 | Implement engine; register with the Session Manager composition | PD |
| WI-7-03 | VT-GIN-01..08, tables; VT-GIN-09 Blazor payload inspection; Engine contract and conformance tests | TD |
| WI-7-04 | Hand-over screen on both clients (own view models), VT-GIN-IP, accessibility | PD, TD |
| WI-7-05 | Security Architect review of hidden-information handling (U-3, U-4) | Security Architect |
| WI-7-06 | PO UAT | PO |

### I8 Five-Card Stud

Outcome: FCS-BR-001..005. Entries: `ontology/five-card-stud/deal`, `hand-rank`, `showdown` (revision 1). Resolution OQ-19; ADR-018.

| WI | Work | Role |
| --- | --- | --- |
| WI-8-01 | Detailed Design and contract: FiveCardStudRefereeing (own card, hand and rank objects; implements the Ifx engine interface) | Engine AA |
| WI-8-02 | Implement engine; register with the Session Manager composition | PD |
| WI-8-03 | VT-FCS-01..05 with ranking tables, Engine contract and conformance tests | TD |
| WI-8-04 | Each client's Stud screen, VT-FCS-IP, accessibility | PD, TD |
| WI-8-05 | PO UAT | PO |

### I9 Client completion and release

Outcomes: GAM-TR-001..003 for every game; SHELL-AC-01..08 across the full catalog; project closure.

| WI | Work | Role |
| --- | --- | --- |
| WI-9-01 | Catalog JSON and shipped flags updated for all seven games; catalog consistency INT-S1 across the catalog, Managers and both clients' screens | PD, TD |
| WI-9-02 | Full parity run on every game, both clients; full accessibility pass (VT-A11Y, NVDA) | TD, TA |
| WI-9-03 | Performance runs VT-PERF-01/02; Q-03, Q-04 thresholds applied | TD, TA |
| WI-9-04 | Release decision, runbooks, launch documentation for MAUI against the AppHost | DevOps AA, DevOps |
| WI-9-05 | Reconcile the full requirement inventory in both directions (delivered versus required IDs, deferrals) | PM, PO |
| WI-9-06 | Closure: PO, SA and TA acceptance | PO, SA, TA |

### 4.1 Cycle 2: engine-family contracts, UI and Backgammon (2026-12-13)

Increments I1 to I9 above describe the first delivery cycle. Cycle 2 follows; it starts only after the `planned` gate is recorded for it. Detailed increments, risks and gates for the UI work are in [[ui-look-and-feel-plan|the UI plan]].

| Increment | Scope | Requirements | Depends on |
| --- | --- | --- | --- |
| C2-00 Suite-local Ifx | Create the suite-local Ifx project (Ifx AA), with no business content and the VT-S-04 content scan; consumes `vc.Ifx` read-only (system design 10.5) | CEO 2026-12-13 | planned gate |
| C2-0 Engine-family contracts (**done 2026-12-13**) | Move the engine port into `Engine.BoardGames.Contract` and `Engine.CardGames.Contract`; add the Manager adapter; remove the upward references and `IGameEngine` from `Manager.GameSession.Contract`; update the architecture and contract tests (VT-F-01 to VT-F-05) | ADR-040 | C2-00 |
| C2-1 Theme and icons (**done 2026-12-13**) | UI-1 | UI-FR-002, UI-FR-003 | C2-0 |
| C2-2 Card decks (**done 2026-12-13**) | UI-2, with vendored Heritage and Midnight decks and a provenance record | UI-FR-001 | C2-1 |
| C2-3 Card interaction and other card games (**done 2026-12-13**: Manager legal moves, legal-target highlighting and Gin legal actions in both clients, Solitaire drag and drop in Blazor, per-family animation model) | UI-3 and UI-4 | UI-FR-004 | C2-2 |
| C2-4 Board art and pieces (**done 2026-12-13**) | UI-5 for Tic-Tac-Toe, Checkers and Chess | UI-FR-001 | C2-1 |
| C2-5 Rules and how-to-play (**done 2026-12-13**) | UI-7: Catalog help content, help page, first-play prompt and coach marks in both clients | UI-FR-006 | C2-1 |
| C2-6 Parity and accessibility (**done 2026-12-13**: axe WCAG 2 A/AA checks on every web page in both colour schemes, keyboard journeys, MAUI view-model parity tests) | UI-6 | UI-FR-005 | C2-2 to C2-5 |
| C3-0 Backgammon (next new requirement) | New engine, Catalog row, help content, client screens with the supplied art. Needs its own system-design, ontology and verification detail before it starts | `backgammon.md` | C2-0, C2-5 |

Cycle 2 stays inside the closed hierarchy and adds no component to any other game's contract (Q-12).
## 5. Quality criteria review per increment

The eleven categories are reviewed per increment as in [[verification-design|verification design]] section 9. Unresolved items block dependent work: performance thresholds (EA, PO), security shared-device review (Security Architect), regulatory not-applicable confirmation (PO).

## 6. Integration plan

| Scenario | Increment | Entry point | Participants |
| --- | --- | --- | --- |
| INT-S1 catalog and consistency | I2 (Manager), I9 (all games) | `ICatalogManager`, then both clients | Manager.Catalog, Access.Catalog, registered Engines, client screens | 
| INT-S2 to INT-S6 Tic-Tac-Toe | I3 | Blazor browser, MAUI window | Clients, Manager.Session, Access.GameState, TTT Engine, Composition |
| INT-S7 deck games | I6 to I8 | Composition root with seeded arrangements, then clients | Manager.Session, Util.Randomness, Engine |
| INT-S8 Gin hand-over | I7 | Both clients | Manager.Session, Gin Engine, clients |
| INT-S9 local environment | I3, rerun in I9 | AppHost | AppHost, ServiceDefaults, web host |

Substitutes are limited to unit tests (per-component doubles, fixture arrangements). Each integration run records the contract versions, builds, seeds, results and TA decision. A dependency change invalidates affected results; they are rerun before the gate resumes.

## 7. Gates

| Gate | Condition | Current |
| --- | --- | --- |
| `ready` | Launch recorded; discovery and scheduling only | **Holds** |
| `design` | Approved ontology (published bytes, version and digest per domain), system design and verification design approved | Not met: ontology and designs are draft |
| `planned` | This plan approved; each outcome plan cites reviewed ontology entry addresses, revisions and digests; quality review dispositions recorded; no unresolved blocking item | Not met |
| contract publication | Per component before dependent implementation | Per work item |
| `integrated` | Per increment: scenarios in section 6 pass on the actual candidate, TA accepts evidence, PO accepts UAT, SA conformance | Not met |
| `closed` | I9 reconciliation, handoff, release decisions | Not met |

## 8. Risks

| ID | Risk | Mitigation | Owner |
| --- | --- | --- | --- |
| R-1 | Approvals slip, so no implementation can start | Section 9 checklist; CEO acts as approver | CEO, PM |
| R-2 | MAUI UI automation on Windows is slow or flaky and blocks parity evidence | Infrastructure work item WI-1-08 early; presentation parity via each client's own view-model unit tests as a fallback with TA agreement | TA, Infrastructure AA |
| R-3 | Blazor hosting model (ADR-009) changes after the EA review | EA confirms before I3 | EA |
| R-4 | Rule interpretations change (Gin scoring ADR-016, Solitaire passes ADR-021, undercut reading) | Test impact table limits rework to named tests; CEO confirms before I6 and I7 | CEO, PO |
| R-5 | Chess move generation is too slow for Q-03 | Perft-driven test early in I5; ADR-015 allows optimization inside the engine | Engine AA |
| R-6 | Hidden hand leaks over the Blazor circuit | VT-GIN-09, Security review WI-7-05 | Security Architect |
| R-7 | Seeded shuffle drifts across runtimes | Specified algorithm in the Util design, golden arrangements (verification design 3) | Util AA, TA |
| R-8 | Layout exception E-2 (`src/util`) rejected | SA and CEO decide before WI-1-01 | SA |
| R-9 | Universal `vc.Ifx` (c1cc15a, verified by reading; ADR-034) may not restore from `net11.0` projects, may need a feed, or its analyzers may false-positive against this design | EA confirms before WI-1-03; fallback is per-component response types (ADR-034 alternative) | SA, EA |
| R-10 | Seven games with a thin team serialize delivery | I4 to I8 parallelizable after I3; the PM may reorder with CEO consent | PM |
| R-11 | Duplicated vocabulary (cards, squares), double client presentation, and Engine contract references from the Clients (type-only, ADR-033) raise cost and drift risk | Accepted by CEO ruling (ADR-022, 025, 027); pass-through and mapping tests C-09 and parity tests contain drift | PM, TA |
| R-12 | Opaque JSON board in `Access.GameState` hides schema drift between Engine versions | Engine-owned snapshot version field; Restore validates; per-game Access alternative in ADR-029 | SA |
| R-13 | Suite-local Ifx grows into a hub (business types, behavior, real providers) | VT-S-05 Ifx content scan; new candidates through ADR-030 and Governance reuse rules | SA, Ifx AA |
| R-14 | ADR-033 to 036 rejected after work starts | Each ADR names a fallback; decide before I1 publication (WI-1-03) | CEO, SA |

## 9. Approvals required (CEO)

Record each approval with date; the gate stays `ready` until items 1 to 4 are complete. Items 1 to 4 were completed 2026-12-13; the gate is `planned`.

- [x] 1. **Ontology approval.** Approve [[ontology|ontology]] 0.7.0 (PO owns; CEO confirms). Includes the PO proposed resolutions OQ-03 to 07, 09, 11 to 13, 15, 20, and the Solitaire pass interpretation, and the trimmed `component-ownership` definition (business meaning only). CEO: visionarycoder Date: 2026-12-13 (reported in session)
- [x] 2. **Design approval.** System design 0.6.1 was approved by the CEO on 2026-12-13 (with the read-only `vc.Ifx` constraint). Still to approve: [[interactions|interactions]], [[decisions|decisions]] (ADR-039 and ADR-040 included) and [[validation|validation]], now revised to 0.5.0 for ADR-040 and the UI cycle; formerly: including the ownership and Ifx ADRs (022 to 027, 030 to 032), the **CEO review** ADRs (009, 016, 021, 027, 029), the **CEO decision** items on Governance conflicts (033 generic engine interface, 036 parameters provider and null default, 035 neutral `Pile` rename; fallbacks F-1, F-3 and per-Engine piles in system design 5.0.3), ADR-034 (shape mandated by Governance; confirm use of the `vc.Ifx` package) and layout exception E-2 (ADR-020). Approval of any earlier revision is reset. CEO: visionarycoder Date: 2026-12-13 (reported in session)
- [x] 3. **Verification design approval.** Approve [[verification-design|verification design]] 0.4.0 (adds section 12) (SA conformance and TA plan approval waived). CEO: visionarycoder Date: 2026-12-13 (reported in session)
- [x] 4. **Plan approval.** Approve this plan, including the sequence and the two refinements in section 2. CEO: visionarycoder Date: 2026-12-13 (reported in session)
- [x] 5. EA confirms technology choices (system design section 8): .NET and MAUI versions and targets, Blazor hosting, Aspire version, browsers and UI-automation tooling. EA decision 2026-12-13 (visionarycoder): .NET SDK 11.0.100, Aspire 17.0.1, MAUI Windows only (net11.0-windows10.0.19041.0), Blazor Web App interactive server, evergreen desktop browsers confirmed. Fluent UI Blazor: latest stable compatible with net11.0, version recorded when added (C2-1). vc.Ifx rebuilt as 0.5.2 from upstream df1f7d0 (the adopted lock pin; upstream untouched, built from a copy at E:\dev\wt\ifx-src-df1f7d0) into the local feed; nupkg sha256 8958DCE1836B1593353CE1712AD630344AEC18E5274CCF2F5725F5848EB40809; the suite builds with 0 warnings and all 11 test projects pass. UI-automation tooling: Playwright for the web client (chosen by the CEO 2026-12-13); MAUI window automation is out of scope (CEO 2026-12-13).
- [x] 6. EA and PO confirm performance thresholds Q-03 and Q-04. Confirmed as written in system design 8 (50 ms p95 non-Chess, 200 ms Chess, 250 ms client, perft depth 4 under 5 s). CEO (visionarycoder), 2026-12-13.
- [x] 7. (Approved by the CEO (visionarycoder), 2026-12-13, as [[security-review|security review]] 0.1.1; its conditions are checked in C2-1.) Security Architect reviews shared-device and circuit privacy (inventory U-3, U-4); PO confirms the regulatory category is not applicable.
- [x] 8. (Covered by the design approval of item 2, which lists ADR-016 and ADR-021. CEO (visionarycoder), 2026-12-13.) CEO confirms the Gin scoring readings (ADR-016) and the Solitaire pass-counting interpretation (ADR-021).
- [x] 9. (Superseded: the skeleton and all games were built in cycle 1. CEO (visionarycoder), 2026-12-13.) CEO confirms the client walking skeleton (I3) before the other games.
- [x] 10. (Superseded: built in cycle 1. CEO (visionarycoder), 2026-12-13.) CEO confirms the game order Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud (differs from GAM-IN-002 and system design section 9).
- [x] 11. Closed 2026-12-13 (visionarycoder): MAUI visual and window-level UI testing is out of scope, so no Windows runner is funded. MAUI parity stays at the view-model level (risk R-2 fallback, accepted by the CEO). C2-6 covers the web client with Playwright (keyboard play, accessibility checks) plus view-model parity tests for MAUI.
- [x] 12. (Decided by ADR-040 and the design approval of item 2. CEO (visionarycoder), 2026-12-13.) CEO decides ADR-033 to 036 (one generic Session Manager, `vc.Ifx` envelope, `Pile<TItem>`, catalog parameters), ADR-029 (one `Access.GameState` with an opaque JSON board, or one state Access per game) and confirms ADR-032 (Util-only randomness).
