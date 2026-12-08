---
title: Gamer project plan
address: suite/plan/project-plan
owner: agent/pm
status: draft
version: 0.2.0
---

# Gamer project plan

PM plan for the seven-game suite under the CEO launch decision of 2026-12-07 ([status](status.md)). The CEO acts as Scribe, auditor and approver under the waiver. The gate remains `ready` until every item in section 9 is recorded. Nothing here authorizes implementation. **Revision 0.2.0** applies the CEO ruling that each component owns its contracts and objects (no suite-local Ifx, no shared primitives; ADR-022) and the two Resource Access components `Access.Catalog` and `Access.GameState` (ADR-029): the plan has one Session Manager per game and per-component contract publication.

## 1. Inputs

| Input | Revision | State |
| --- | --- | --- |
| [Ontology](../business/ontology.md) | 0.4.0, entries at revision 1 | Draft, unapproved, no digest |
| [Requirements inventory](../business/requirements-inventory.md) | 0.2.2 | Draft |
| [System design](../design/system-design.md), [interactions](../design/interactions.md), [decisions](../design/decisions.md), [validation](../design/validation.md) | 0.2.0 each | Draft |
| [Verification design](../design/verification-design.md) | 0.2.0 | Draft |

## 2. Delivery sequence

Order follows the CEO instruction: foundation (build, `Util.Randomness`, `Access.Catalog`, `Access.GameState`; no shared primitives), shell, Tic-Tac-Toe as the earliest complete use case, then Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud, then the clients. Two PM refinements need CEO confirmation (section 9, items 9 and 10): (a) a **client walking skeleton** (increment 3) puts Tic-Tac-Toe through a real entry point early, because project delivery requires the earliest complete use case to reach a real entry point and a Manager-only run is not one; (b) system design section 9 cited the order Checkers, Solitaire, Gin Rummy, Five-Card Stud, Chess from GAM-IN-002, and this plan moves Chess second as instructed. No dependency prevents it; all engines and game Managers are independent of each other.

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
| Foundation with no shared primitives: component ownership (GAM-SH-003, GAM-IN-001..003 direction), the two Resource Access components for the catalog JSON and game state, and the randomness source (OQ-07) | `ontology/shell/component-ownership`, `ontology/shell/catalog`, `ontology/game/rules-engine`, `ontology/cards/deck` (the notion only; each card Engine owns its own deck object) |

| WI | Work | Role | Depends on |
| --- | --- | --- | --- |
| WI-1-01 | Solution skeleton: `global.json`, build props (C# 14, nullable, warnings as errors, central packages), layout per system design section 5 including exception E-2 only | DevOps AA design; PD | none |
| WI-1-02 | Detailed Design and contract: Access.Catalog (JSON document schema, rules text sections, embedded resource), Access.GameState (record envelope, revision, opaque board JSON), each by its own AA with its own objects | Access AA | design gate |
| WI-1-03 | Publish the two Access contracts and the Util.Randomness contract (publication gate, each separately) | Access AA, Util AA | WI-1-02, WI-1-06 design |
| WI-1-04 | Implement Access.Catalog and Access.GameState | PD | WI-1-03 |
| WI-1-05 | Access tests (VT: FX-CATALOG, FX-STATE), per component in its own test project; fixture loader per test project; no shared test kit | TD, TA | WI-1-03 |
| WI-1-06 | Util.Randomness design (specified seeded algorithm, fixture variant), implementation and tests | Util AA, PD, TD | none |
| WI-1-07 | CI pipeline: build, unit tests, coverage, layout and reference-graph and no-shared-type tests (VT-S-01..04) | DevOps AA, DevOps | WI-1-01 |
| WI-1-08 | Verification infrastructure: Windows runner capable of MAUI UI automation, Playwright browsers | Infrastructure AA and Developer, TA acceptance | WI-1-07 |
| WI-1-09 | Decide the response shape source (ADR-028): obtain the pinned universal `vc.Ifx` package, or declare per-component response types | EA, SA | CEO decision |

Exit: Util and the two Access components built and tested; CI green including the reference-graph and no-shared-type checks; TA accepts infrastructure.

### I2 Shell and Tic-Tac-Toe (components)

Outcomes: SHELL-FR-001..004, TTT-FR-001..004, TTT-BR-001..007 and the Manager, Access and Engine behavior of the earliest use case.

| Entries (revision 1) | |
| --- | --- |
| Shell | `ontology/shell/shell`, `catalog`, `category`, `game`, `session`, `start-session`, `leave-session`, `result` |
| Tic-Tac-Toe | `ontology/tic-tac-toe/mark`, `board`, `cell`, `place-mark`, `winning-line`, `result` |

| WI | Work | Role | Depends on |
| --- | --- | --- | --- |
| WI-2-01 | Detailed Design and contracts, each owned by its own AA: Manager.Catalog, Manager TicTacToeSession, Engine TicTacToeRefereeing (with `Snapshot` and `Restore`) | Manager AA, Engine AA | I1 |
| WI-2-02 | Publish the three contracts, each separately | AAs | WI-2-01 |
| WI-2-03 | Implement Manager.Catalog and Manager TicTacToeSession (including its own snapshot JSON and lossless mapping) | PD | WI-2-02 |
| WI-2-04 | Implement TicTacToeRefereeing | PD | WI-2-02 |
| WI-2-05 | Unit, contract and mapping tests per component in each own test project: VT-SH, VT-TTT-01..12, exhaustive VT-TTT-X, Engine C-01..C-08, Manager C-09 | TD | WI-2-02 |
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
| WI-4-01 | Detailed Design and contracts: CheckersRefereeing (own square and piece objects), CheckersSession Manager | Engine AA, Manager AA |
| WI-4-02 | Implement engine and Manager | PD |
| WI-4-03 | VT-CHK-01..07 and property test, Engine and Manager contract and mapping tests | TD |
| WI-4-04 | Each client's Checkers screen (own view models); VT-CHK-IP, accessibility VT-A11Y for Checkers on both clients | PD (clients), TD |
| WI-4-05 | PO UAT | PO |

### I5 Chess

Outcome: CHS-BR-001..008. Entries: `ontology/chess/board`, `piece`, `check`, `checkmate`, `stalemate`, `castling`, `en-passant`, `promotion`, `draw-conditions`, `perft` (revision 1). Resolutions OQ-12..14, 15.

| WI | Work | Role |
| --- | --- | --- |
| WI-5-01 | Detailed Design and contracts: ChessRefereeing (performance approach per ADR-015), ChessSession Manager | Engine AA, Manager AA |
| WI-5-02 | Implement engine and Manager | PD |
| WI-5-03 | VT-CHS-01..06, perft, playout property test, VT-PERF-01, Manager contract and mapping tests | TD |
| WI-5-04 | Each client's Chess screen, VT-CHS-IP, accessibility | PD, TD |
| WI-5-05 | PO UAT | PO |

### I6 Solitaire

Outcome: SOL-BR-001..007. Entries: `ontology/solitaire/tableau`, `foundation`, `waste`, `result`, plus cards entries (revision 1). Resolution OQ-16 (ADR-021, pass counting **PO interpretation, CEO to confirm**).

| WI | Work | Role |
| --- | --- | --- |
| WI-6-01 | Detailed Design and contracts: SolitaireRefereeing (own card and deck order objects), SolitaireSession Manager | Engine AA, Manager AA |
| WI-6-02 | Implement engine and Manager | PD |
| WI-6-03 | VT-SOL-01..07 with fixture deck orders, Manager contract and mapping tests | TD, TA |
| WI-6-04 | Each client's Solitaire screen (piles, pass counter), VT-SOL-IP, accessibility | PD, TD |
| WI-6-05 | PO UAT | PO |

### I7 Gin Rummy

Outcome: GIN-BR-001..007. Entries: `ontology/gin-rummy/meld`, `deadwood`, `discard-pile`, `turn-sequence`, `knock`, `gin`, `undercut`, `target-score` (revision 1). Resolutions OQ-08, 17, 18; ADR-012, ADR-016 (**CEO review**).

| WI | Work | Role |
| --- | --- | --- |
| WI-7-01 | Detailed Design and contracts: GinRummyRefereeing including view redaction and its own card and hand objects, GinRummySession Manager (stored board holds both hands, never returned) | Engine AA, Manager AA |
| WI-7-02 | Implement engine and Manager | PD |
| WI-7-03 | VT-GIN-01..08, tables; VT-GIN-09 Blazor payload inspection; Manager contract and mapping tests | TD |
| WI-7-04 | Hand-over screen on both clients (own view models), VT-GIN-IP, accessibility | PD, TD |
| WI-7-05 | Security Architect review of hidden-information handling (U-3, U-4) | Security Architect |
| WI-7-06 | PO UAT | PO |

### I8 Five-Card Stud

Outcome: FCS-BR-001..005. Entries: `ontology/five-card-stud/deal`, `hand-rank`, `showdown` (revision 1). Resolution OQ-19; ADR-018.

| WI | Work | Role |
| --- | --- | --- |
| WI-8-01 | Detailed Design and contracts: FiveCardStudRefereeing (own card, hand and rank objects), FiveCardStudSession Manager | Engine AA, Manager AA |
| WI-8-02 | Implement engine and Manager | PD |
| WI-8-03 | VT-FCS-01..05 with ranking tables, Manager contract and mapping tests | TD |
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

## 5. Quality criteria review per increment

The eleven categories are reviewed per increment as in [verification design](../design/verification-design.md) section 9. Unresolved items block dependent work: performance thresholds (EA, PO), security shared-device review (Security Architect), regulatory not-applicable confirmation (PO).

## 6. Integration plan

| Scenario | Increment | Entry point | Participants |
| --- | --- | --- | --- |
| INT-S1 catalog and consistency | I2 (Manager), I9 (all games) | `ICatalogManager`, then both clients | Manager.Catalog, Access.Catalog, registered game Managers, client screens |
| INT-S2 to INT-S6 Tic-Tac-Toe | I3 | Blazor browser, MAUI window | Clients, TicTacToeSession, Access.GameState, TTT Engine, Composition |
| INT-S7 deck games | I6 to I8 | Composition root with seeded permutations, then clients | Game Manager, Util.Randomness, Engine |
| INT-S8 Gin hand-over | I7 | Both clients | GinRummySession, Gin Engine, clients |
| INT-S9 local environment | I3, rerun in I9 | AppHost | AppHost, ServiceDefaults, web host |

Substitutes are limited to unit tests (per-component doubles, fixture deck orders). Each integration run records the contract versions, builds, seeds, results and TA decision. A dependency change invalidates affected results; they are rerun before the gate resumes.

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
| R-7 | Seeded shuffle drifts across runtimes | Specified algorithm in the Util design, golden permutations (verification design 3) | Util AA, TA |
| R-8 | Layout exception E-2 (`src/util`) rejected | SA and CEO decide before WI-1-01 | SA |
| R-9 | The pinned universal `vc.Ifx` revision d93da50 is not available locally (ADR-028) | CEO chooses the package or per-component response types; EA confirms before WI-1-03 | SA, EA |
| R-10 | Seven games with a thin team serialize delivery | I4 to I8 parallelizable after I3; the PM may reorder with CEO consent | PM |
| R-11 | Duplicated vocabulary (cards, squares) and per-game Managers and double client presentation raise cost and drift risk | Accepted by CEO ruling (ADR-022, 025, 027); lossless-mapping tests C-09 and parity tests contain drift | PM, TA |
| R-12 | Opaque JSON board in `Access.GameState` hides schema drift between Manager versions | Manager-owned snapshot version field; Restore validates; per-game Access alternative in ADR-029 | SA |

## 9. Approvals required (CEO)

Record each approval with date; the gate stays `ready` until items 1 to 4 are complete.

- [ ] 1. **Ontology approval.** Approve [ontology](../business/ontology.md) 0.4.0 (PO owns; CEO confirms). Includes the PO proposed resolutions OQ-03 to 07, 09, 11 to 13, 15, 20, and the Solitaire pass interpretation, and the `component-ownership` rule. CEO: ______ Date: ______
- [ ] 2. **Design approval.** Approve [system design](../design/system-design.md), [interactions](../design/interactions.md), [decisions](../design/decisions.md) and [validation](../design/validation.md) 0.2.0, including the ownership ADRs (022 to 027), the **CEO review** ADRs (009, 016, 021, 023, 027, 029), the response shape decision (ADR-028) and layout exception E-2 (ADR-020). CEO: ______ Date: ______
- [ ] 3. **Verification design approval.** Approve [verification design](../design/verification-design.md) 0.2.0 (SA conformance and TA plan approval waived). CEO: ______ Date: ______
- [ ] 4. **Plan approval.** Approve this plan, including the sequence and the two refinements in section 2. CEO: ______ Date: ______
- [ ] 5. EA confirms technology choices (system design section 8): .NET and MAUI versions and targets, Blazor hosting, Aspire version, browsers and UI-automation tooling.
- [ ] 6. EA and PO confirm performance thresholds Q-03 and Q-04.
- [ ] 7. Security Architect reviews shared-device and circuit privacy (inventory U-3, U-4); PO confirms the regulatory category is not applicable.
- [ ] 8. CEO confirms the Gin scoring readings (ADR-016) and the Solitaire pass-counting interpretation (ADR-021).
- [ ] 9. CEO confirms the client walking skeleton (I3) before the other games.
- [ ] 10. CEO confirms the game order Checkers, Chess, Solitaire, Gin Rummy, Five-Card Stud (differs from GAM-IN-002 and system design section 9).
- [ ] 11. CEO approves the funding and resource assumption of a Windows runner for MAUI automation.
- [ ] 12. CEO decides ADR-028 (response shape from the universal `vc.Ifx` package, or per-component response types) and ADR-029 (one `Access.GameState` with an opaque JSON board, or one state Access per game).
