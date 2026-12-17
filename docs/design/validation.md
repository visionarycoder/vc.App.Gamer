---
title: Gamer design validation and traceability
address: suite/design/validation
owner: agent/sa
status: draft
version: 0.5.3
last_updated: 2026-12-17
tags: [gamer, design, validation, traceability]
---

# Gamer design validation and traceability

Design validation per `method/system-design/design-validation` for the [[system-design|system design]] revision 0.4.0, with the [[interactions|interactions]] and [[decisions|decisions]]. Component abbreviations: **Cl** the two clients (each with its own presentation); **Cat** `Manager.Catalog`; **Ses-X** the generic `Manager.Session` closed over game X's Engine types (one component, ADR-033); **Eng-X** the Engine of game X (TTT, CHK, CHS, SOL, GIN, FCS); **AccC** `Access.Catalog` (catalog JSON); **AccG** `Access.GameState`; **Rnd** `Util.Randomness`; **Ifx** the suite-local Ifx (`Ifx.Engines`, `Ifx.Piles`); **vcIfx** the universal upstream `vc.Ifx`; **Host** hosting and composition. Revision 0.3.0 replaces the per-game Managers and the no-Ifx rule with one generic Manager and two Ifx layers (ADR-030 to ADR-036). Revision 0.4.0 rechecks against Governance a829ee5 (ADR-037).

## Revision 0.5.0 validation (2026-12-13)

Re-validates [[system-design|system design]] 0.6.2 (CEO approved system design 0.6.1 on 2026-12-13; 0.6.2 adds the suite-local Ifx as a default component at the CEO's direction), [[interactions|interactions]] 0.5.0 and [[decisions|decisions]] ADR-038 to ADR-040. This section supersedes the older checklist wherever they differ; the older tables are history.

| Check | Result | Evidence |
| --- | --- | --- |
| Ifx content obeys the scope rules | **Pass by design** | The three failing candidates (`IRefereeingEngine`, `IEngineParametersProvider`, `Pile<TItem>`) are out of the Ifx (ADR-040). The suite-local Ifx is created empty (system design 10.5, plan C2-00), so no content can fail; VT-S-04 scans it from creation. Resolves C-1, C-2, C-3 |
| Engine contract ownership | Pass by design | Each Engine family owns its contract; the Manager normalizes privately (system design 10.1; `contracts-and-public-surface`). Existing code still has the old shape until C2-0, so evidence is design-only |
| Closed hierarchy and no upward references | Pass by design | Engines reference only their family contract and `vc.Ifx`; Clients reference Manager contracts only; C-8 and IX-09 are withdrawn. Tests VT-F-01, VT-F-04 |
| `vc.Ifx` read-only | Pass | CEO constraint 2026-12-13; VT-F-05 |
| Boundary type inventory | **Pass** | System design 5.7 (0.6.3) updated in C2-0: no competing owners. `LayeringTests` (VT-F-01 to VT-F-05) enforce no Engine-to-Manager reference, Clients on Contracts only, and `IGameEngine` internal to the Manager |
| Presentation and help requirements (UI-FR-001 to 006) traced to components and interactions | Pass | See the traceability addendum below; INT-10 to INT-12 |
| Ontology resolution | **Open** | Ontology 0.7.0 is draft; no digest. Entries are cited at revision 1 |
| Backgammon | Intent only | Designed when its phase starts (system design 10.3, plan C3-0); BG IDs are traced then |
| Approvals | System design 0.6.1 approved; the rest pending | Plan section 9 |

### Traceability addendum (UI and help)

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| UI-IN-001, UI-FR-001, UI-FR-004 | Cl (each); GSesMgr supplies legal targets and reasons from the Engine view | INT-03, INT-12, ADR-039 | UI-AC-01, 04, 05, 06 |
| UI-IN-002, UI-FR-002 | Cl (each) | INT-12, ADR-039 | UI-AC-02 |
| UI-IN-003, UI-FR-003 | Cl (each) | ADR-039 | UI-AC-03 |
| UI-IN-004, UI-FR-005 | Cl (each) | INT-07, INT-08 | UI-AC-07, 08, 09 |
| UI-IN-005, UI-FR-006 | CatMgr, CatAcc (rules text); Cl (controls text, coach marks, prompt flag) | INT-01a, INT-10, INT-11, ADR-039 | UI-AC-10, 11, 12 |
| BG-BR-001 to 010 | Later phase: Eng-BG in `Engine.BoardGames`, Rnd, CatAcc | INT-03 pattern | BG-AC-01 to 11 (designed then) |

## Validation checklist (revision 0.4.0, history)

| Check | Result | Evidence |
| --- | --- | --- |
| Every component boundary has a stated volatility rationale | Pass | System design section 3 and 4.1 (V-01 to V-16) |
| No component shares a business contract or object with another; each owns its own; Ifx holds none | Pass | System design 5.0, 5.2 and 5.3; ADR-022, ADR-024, ADR-030; Q-13; VT-S-04, VT-S-05 |
| Ifx content obeys the rules (domain-neutral technical APIs and generics only; no business operation interface, engine behavior, business type or real provider) | **Fail pending CEO decision** | `IRefereeingEngine` (C-1) and `IEngineParametersProvider` with its null default (C-2) conflict with `architecture-and-vbd-boundaries#ifx-scope`; `Pile<TItem>` (C-3) conditionally conforms. System design 5.0.3; ADR-033, 035, 036, 037 |
| Ownership evidence: every cross-boundary type has one named owner, an approved interaction per consumer and a contract revision (`structure#boundary-type-inventory`) | **Partial** | System design 5.7: all types have a single owner except `IRefereeingEngine` and `IEngineParametersProvider` (competing owners, C-1, C-2) and the Client-to-Engine type reference (C-8) |
| Boundary review (`decomposition#review-boundary-choices`) | Pass with note | A Manager forwarding to one Engine arises only under fallback F-1 and must then show its volatility; Catalog category is display data; repeated card types are accepted duplication (ADR-025, 037) |
| Conflicting placement directives dispositioned (`requirements-analysis`) | Recorded; affected design held | System design 2.1; GAM-SH-003 wording and the ontology `component-ownership` entry (V-8) |
| Mermaid diagrams match the design (`system-design#diagramming`) | Pass | System design 5.8: component flow and start-session activity (labelled decisions, failure paths) |
| Satisfies approved requirements without rewriting them | Pass, with ontology approval pending | Traceability below; no requirement document was edited |
| Nouns, verbs and rules resolve to the exact published ontology entries | **Open** | The ontology 0.6.0 is draft and unpublished; no digest. Entries are cited at revision 1. Approval is a separate CEO step |
| Changed responsibilities have deterministic owners | Pass | One AA per component (system design 4.1) |
| Cross-component interactions are explicit | Pass | INT-01 to INT-09, INT-S1 and per-game sequences |
| Contract impacts identified | Pass | Section 5.0 to 5.3; all contracts are new, owned by their component and published before services; Ifx publishes first |
| Engines are pure | Pass | Engines call nothing (5.1); persistence is the Manager's use of `Snapshot` and `Restore` text (5.4.1); parameters arrive as an argument (ADR-036) |
| Every data store is a Resource Access | Pass | `Access.GameState`, `Access.Catalog`; ADR-031 |
| Test Architect impact identified | Pass | Contract tests per owning component, Ifx content scan, fixture arrangements, perft, pass-through tests, parity harness, accessibility scenarios |
| Existing Surface entries considered | Pass (none exist) | New suite; the pinned `vc.Ifx` was read at d93da50 and c1cc15a (ADR-034); its verified and assumed items are recorded |
| Ripple minimized | Pass | Adding a game adds an Engine, a catalog JSON entry, a registration and one screen per client; no existing contract and no Manager changes (Q-12) |
| Required Change Sets and decision records exist | Partial | ADR-001 to ADR-037 exist (supersessions marked); no Change Set because the suite is new and the CEO waived the process |

Closed-hierarchy check: Clients call only `Manager.Catalog` and `Manager.Session` (with a type-only reference to each Engine's contract). `Manager.Catalog` calls `Access.Catalog`. `Manager.Session` calls Engines through the Ifx interface, `Access.GameState`, `Util.Randomness` and `IEngineParametersProvider`. Engines and Access call nothing in the suite. No Engine calls an Engine, no Manager calls a Manager, no Client calls an Engine or Access. No business contract or object is shared, except the two Ifx interfaces under C-1 and C-2. Passes only after the CEO decides ADR-033, ADR-035 and ADR-036 (the ADR-034 shape is Governance-mandated).

## Design evidence (revision 0.4.0, Governance a829ee5)

The SA ran these checks on system design 0.4.0 (`design-validation`); the independent approver (the CEO) repeats them. Evidence is the cited sections and ADRs at that revision.

| Check | Finding |
| --- | --- |
| Business types or rules in Ifx or Util | None in Util. Ifx: C-1, C-2 conflict; C-3 conditional |
| Component service contracts in Ifx | `IRefereeingEngine`, `IEngineParametersProvider` (C-1, C-2) |
| Hidden stack, static helper and resource ownership in Util | `Util.Randomness` static helper, no business content, no hidden Access (C-5) |
| Store ownership | In-memory and JSON stores are Access (C-6) |
| Closed hierarchy | Conforms; Client-to-Engine type reference needs an approved interaction (C-8) |
| Boundary type inventory reconciled to 5.3 | Done (5.7); two competing-owner rows |
| Diagrams | Present, names match 4.1 and 5.1 |
| Prior approvals | None were recorded. Any approval of an earlier revision is reset by 0.4.0 and must be re-obtained |

## Traceability

Every requirement ID of the seven documents appears below. AC IDs are the verification measures. TTT acceptance IDs AC-01 to AC-15 are aliased TTT-AC-01 to TTT-AC-15 (OQ-05).

### Direction and shell

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| GAM-SH-001 | Cat, AccC, Cl | INT-01, ADR-023, ADR-029 | SHELL-AC-01 |
| GAM-SH-002 | All; Eng-TTT and Ses-TTT first | Delivery sequence (system design 9) | SHELL-AC-02 |
| GAM-SH-003 | Component ownership (each component's `.Contract`), Util.Randomness | ADR-022, ADR-025, ADR-026 | none stated; layout and reference review (Q-13) |
| GAM-IN-001 | This traceability, standards conformance | ADR-019 | none stated; document review |
| GAM-IN-002 | PM plan from section 9 of the system design | n/a | none stated |
| GAM-IN-003 | Cl, Host | ADR-009, ADR-027 | SHELL-AC-06 to 08, AC-14, AC-15 |
| TTT-IN-001 | Eng-TTT | per-game sequence | none stated |
| SHELL-FR-001 | Cat, AccC, Cl | INT-01, INT-01a, INT-S1 | SHELL-AC-01 |
| SHELL-FR-002 | Ses-X, Eng-X, AccG | INT-02, INT-03, ADR-002, ADR-033 | SHELL-AC-02 |
| SHELL-FR-003 | Ses-X (outcome passed through unchanged; Engine owns the outcome type) | INT-04, ADR-024, ADR-033 | SHELL-AC-03 |
| SHELL-FR-004 | Ses-X, AccG | INT-06, ADR-011, ADR-029 | SHELL-AC-04 |
| SHELL-FR-005 | Cl (each), Ses-X and Eng-X (accessible names in the view) | INT-07, Q-05, ADR-027 | SHELL-AC-05 |
| GAM-TR-001 | Client.Maui, Host | ADR-009, INT-08 | SHELL-AC-06, AC-01 to 14 |
| GAM-TR-002 | Client.Blazor, Host | ADR-009, INT-08 | SHELL-AC-07, AC-01 to 14 |
| GAM-TR-003 | Host (AppHost, ServiceDefaults) | INT-09 | SHELL-AC-08, AC-15 |

### Tic-Tac-Toe

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| TTT-FR-001 | Ses-TTT, Eng-TTT | INT-02 | AC-01 |
| TTT-FR-002 | Ses-TTT, Eng-TTT | INT-03 | AC-02 to 06 |
| TTT-FR-003 | Eng-TTT | INT-04 | AC-07 to 11 |
| TTT-FR-004 | Eng-TTT | INT-05 | AC-12 |
| TTT-FR-005 | Cl, Eng-TTT | INT-07 | AC-13 |
| TTT-BR-001 | Eng-TTT | INT-03, ADR-017 | AC-03, AC-04 |
| TTT-BR-002 | Eng-TTT | INT-03 | AC-01, AC-02, AC-05 |
| TTT-BR-003 | Eng-TTT | INT-04 | AC-07 to 09 |
| TTT-BR-004 | Eng-TTT | INT-04 | AC-08 to 10 |
| TTT-BR-005 | Eng-TTT, Ses-TTT | INT-02, INT-05 | AC-01, AC-12 |
| TTT-BR-006 | Eng-TTT, Ses-TTT | INT-03 (rejection stores nothing) | AC-02 to 06, AC-11, AC-12 |
| TTT-BR-007 | Eng-TTT, Cl | INT-04 | AC-07 to 11 |
| TTT-BR-008 | Cl, Eng-TTT | INT-07 | AC-13 |

### Checkers

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| CHK-BR-001 | Eng-CHK | INT-02, ADR-013, ADR-017 | CHK-AC-01 |
| CHK-BR-002 | Eng-CHK | INT-03 | CHK-AC-02 |
| CHK-BR-003 | Eng-CHK | INT-03 | CHK-AC-03 |
| CHK-BR-004 | Eng-CHK | INT-03 chain steps | CHK-AC-04 |
| CHK-BR-005 | Eng-CHK | ADR-013 (crowning ends the chain) | CHK-AC-05 |
| CHK-BR-006 | Eng-CHK | INT-04, ADR-013 | CHK-AC-06, AC-07 |
| CHK-BR-007 | Eng-CHK, Ses-CHK | INT-03 | CHK-AC-02, AC-03 |

### Solitaire

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| SOL-BR-001 | Eng-SOL, Ses-SOL, Rnd | INT-02, ADR-010, ADR-026 | SOL-AC-01 |
| SOL-BR-002 | Eng-SOL | `DrawCard`, ADR-021 (three passes) | SOL-AC-02 |
| SOL-BR-003 | Eng-SOL | INT-03 | SOL-AC-03 |
| SOL-BR-004 | Eng-SOL | INT-03 | SOL-AC-05 |
| SOL-BR-005 | Eng-SOL | INT-03 | SOL-AC-04 |
| SOL-BR-006 | Eng-SOL, Ses-SOL | INT-03 | SOL-AC-03 |
| SOL-BR-007 | Eng-SOL | INT-04, INT-05, ADR-021 | SOL-AC-06 |

### Gin Rummy

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| GIN-BR-001 | Eng-GIN, Ses-GIN, Rnd | INT-02, ADR-012, ADR-016, ADR-026 | GIN-AC-01 |
| GIN-BR-002 | Eng-GIN | per-game sequence | GIN-AC-02, AC-03 |
| GIN-BR-003 | Eng-GIN | meld evaluation | GIN-AC-04 |
| GIN-BR-004 | Eng-GIN | ADR-016 | GIN-AC-04, AC-05 |
| GIN-BR-005 | Eng-GIN | ADR-016 | GIN-AC-05, AC-06 |
| GIN-BR-006 | Eng-GIN | ADR-016 | GIN-AC-06 |
| GIN-BR-007 | Eng-GIN | ADR-016 (no layoff, no exposed melds) | none stated |

### Five-Card Stud

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| FCS-BR-001 | Eng-FCS, Ses-FCS, Rnd | INT-02, ADR-010, ADR-026 | FCS-AC-01 |
| FCS-BR-002 | Eng-FCS | hand ranking | FCS-AC-02 |
| FCS-BR-003 | Eng-FCS | INT-04, ADR-018 | FCS-AC-03, AC-04 |
| FCS-BR-004 | Eng-FCS | ADR-018 (no betting) | none stated |
| FCS-BR-005 | Eng-FCS | INT-05 | FCS-AC-05 |

### Chess

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| CHS-BR-001 | Eng-CHS | INT-02, ADR-017 | CHS-AC-01 |
| CHS-BR-002 | Eng-CHS | INT-03 | CHS-AC-02 |
| CHS-BR-003 | Eng-CHS | INT-03, INT-04 | CHS-AC-02, AC-03 |
| CHS-BR-004 | Eng-CHS | INT-03 | CHS-AC-04 |
| CHS-BR-005 | Eng-CHS | INT-03 | CHS-AC-05 |
| CHS-BR-006 | Eng-CHS | ADR-015 | CHS-AC-06 |
| CHS-BR-007 | Eng-CHS | INT-04, ADR-015 | CHS-AC-06 |
| CHS-BR-008 | Eng-CHS, Ses-CHS | INT-03 | CHS-AC-03, AC-04 |

Parity acceptance for every game (CHK-AC-08, SOL-AC-07, GIN-AC-07, FCS-AC-05, CHS-AC-07, TTT-AC-14) is verified by INT-08. Gin Rummy parity depends on fixture deck orders (ADR-026).

## Open items blocking or affecting approval

| ID | Item | Owner |
| --- | --- | --- |
| V-1 | CEO approves the ontology; the design then cites entry digests and the validation check on ontology resolution closes | CEO and PO |
| V-2 | CEO reviews the SA choices marked **CEO review** or **CEO decision needed** in [[decisions|decisions]]: ADR-009, 016 (Gin and undercut totals, empty-stock timing), 021 (Solitaire three-pass interpretation), 027 (no shared presentation), 029 (opaque JSON board in one `Access.GameState` or one state Access per game), 033 (one generic Session Manager and Ifx engine interface, or per-game Managers; **conflicts with Governance, C-1**), 034 (use of the `vc.Ifx` package; the shape is Governance-mandated), 035 (abstract pile in Ifx; conditional, rename, C-3), 036 (engine parameters from catalog JSON; the Ifx provider and null default conflict, C-2); ADR-032 (Util-only randomness) is an SA choice to confirm | CEO |
| V-3 | EA confirms .NET, MAUI platforms and version, Blazor hosting, Aspire version, browsers, and the assumed `vc.Ifx` items at pin c1cc15a (net10.0 package from net11.0 projects, feed, analyzer false positives; record the artifact actually used per `framework-adoption`; verified items are in ADR-034) | EA |
| V-4 | EA and PO confirm quality targets Q-03 and Q-04 (inventory U-1) | EA, PO |
| V-5 | Security Architect review of shared-device and Blazor circuit privacy, and of the stored board JSON which holds hidden hands in memory (inventory U-3, U-4) | Security Architect |
| V-6 | TA designs fixture deck orders per Engine, perft, mapping and parity tests; confirms the insufficient-material set | TA |
| V-7 | Layout exception E-2 accepted (ADR-020); E-1 is withdrawn (ADR-027) | SA, CEO |
| V-8 | PO confirms the ontology `component-ownership` entry states business meaning only (placement belongs in the design) and dispositions the GAM-SH-003 wording | PO |
| V-9 | CEO decides C-1, C-2, C-3 (system design 5.0.3); the SA then revises the design; approvals are re-obtained | CEO, SA |

Revision 0.5.0 status of these items: V-2 and V-9 are resolved by the CEO's acceptance of ADR-040 on 2026-12-13 (ADR-033, 035 and 036 rejected in their Ifx form). V-1 remains open (ontology 0.7.0). V-3 remains open (record the `vc.Ifx` 0.5.1 artifact version, source revision and digest and the local feed). Other items are unchanged.

Design approval: the CEO approved system design 0.6.1 on 2026-12-13 with the read-only `vc.Ifx` constraint. Approval of this document, the interactions and the decisions is pending: CEO: ______ Date: ______

## Cycle 2 verification evidence and residual risks (2026-12-13)

Evidence for C2-3 to C2-6 (full build with 0 warnings, all tests pass, `framework validate` valid).

| Requirement | Evidence |
| --- | --- |
| UI-FR-004 legal-move support | `LegalActionTests` (all six games); Solitaire and Gin bUnit tests; Playwright `SolitaireUiTests` (highlighting, drag to a legal pile, rejected drop); MAUI view-model parity tests (`MauiParityTests`) |
| UI-FR-001 board and piece art | `BoardArtUiTests` (Playwright, both themes); `EveryBoardAndPieceIsCompleteInBothClients` |
| UI-FR-006 rules and how-to-play | `HelpTests`, `HelpParityTests`, `HelpUiTests` |
| UI-FR-005 parity and accessibility (UI-6) | `AccessibilityUiTests`: axe WCAG 2 A, AA and 2.1 AA with no violations on the home page, six game pages and a help page, in light and dark colour schemes, plus a keyboard Tab check; reduced-motion tests in `MotionUiTests`; keyboard play in `BoardArtUiTests` and `SolitaireUiTests`; MAUI view-model parity tests |
| Security condition SEC-06 | Partly verified: `src` has no logging or telemetry tags, and session keys do not appear in routes or URLs. Not verified: that one circuit cannot read another circuit''s session (no test exists) |

Residual risks, accepted or open:

| ID | Risk | Status |
| --- | --- | --- |
| R-C2-1 | The MAUI window, deck, board and help pages, and MAUI motion have never been launched. MAUI window automation is out of scope (CEO 2026-12-13, plan item 11) | Accepted by the CEO |
| R-C2-2 | Web accessibility is checked with axe only (automated checks catch part of WCAG); no screen-reader or manual contrast review | Open |
| R-C2-3 | Drag of a `<button>` is tested in Chromium only (Firefox and WebKit not run) | Open |
| R-C2-4 | Solitaire drop handler has no bUnit test; covered by Playwright only | Open |
| R-C2-5 | One Playwright test failed once in a full parallel run and passed in three isolated runs. Identified as `SolitaireUiTests.DraggingACardMovesItOnlyToALegalPile`: under load the browser intermittently drops the synthetic HTML5 dragstart, so no drop fires and the rejection alert never appears; the drag/drop server path is deterministic. | Resolved 2026-12-17: the test repeats the synthetic drag until the expected outcome appears (bounded retries, safe against double-action); the full UI suite passes 24/24 |
| R-C2-6 | SEC-06 cross-circuit isolation not tested (see above) | Open |
| R-C2-7 | Black Checkers pieces use the "light" art pieces; the AI-generated art has not been reviewed for fit by the CEO | Open |
