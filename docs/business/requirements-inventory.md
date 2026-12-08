---
title: Gamer requirements inventory
address: suite/business/requirements-inventory
owner: agent/po
status: draft
version: 0.2.4
last_updated: 2026-12-08
tags: [gamer, requirements, inventory]
---

# Gamer requirements inventory

PO inventory of every original outcome and requirement ID in the seven documents indexed by [intake.json](intake.json), prepared for the requirements review in the project-delivery workflow. Originals are preserved unchanged; nothing is revised, removed or deferred here. Terms are defined in the draft [ontology](ontology.md) and its open questions (OQ-nn). The dispositions below are PO proposals; none is a decision until the owner records it. On 2026-12-07 the CEO decided OQ-01, OQ-02, OQ-08, OQ-10, OQ-14, OQ-16, OQ-17, OQ-18 and OQ-19, and the PO proposed a resolution for every other open question; all are recorded in the ontology Resolutions section (version 0.6.0). The later OQ-16 decision limits Solitaire to 3 passes through the stock (SOL-BR-002 recycle limit, SOL-AC-02, SOL-AC-06 stuck). The CEO rulings on component ownership and Ifx restrict the suite-local Ifx direction of GAM-SH-003 to a suite-local Ifx with no business content plus the universal `vc.Ifx` helper library. CEO approval of the ontology is pending. No target is inferred: a missing target is `unresolved`.

Application: **Gamer** (one application, the shell). Features: Shell, Tic-Tac-Toe, Checkers, Solitaire, Gin Rummy, Five-Card Stud, Chess. Acceptance IDs (AC) verify the rules in the same row. Two defects in the originals are recorded in OQ-05: TTT acceptance IDs are unprefixed, and GAM-TR-001 to GAM-TR-003 are defined in both the shell and Tic-Tac-Toe documents.

## Inventory

| ID | Source | Feature | Use case | Acceptance |
| --- | --- | --- | --- | --- |
| GAM-SH-001 | shell | Shell | CEO direction: catalog of board, card and strategy games | SHELL-AC-01 |
| GAM-SH-002 | shell | Shell | CEO direction: Tic-Tac-Toe proves the framework, then a full suite | SHELL-AC-02 |
| GAM-SH-003 | shell | Shell | CEO direction: suite-local Ifx for shared libraries (original wording preserved; **partly restored by the CEO rulings of 2026-12-07**: a restricted suite-local Ifx (interfaces, abstract generics, non-business helpers, null providers; no business objects, engine behavior or real providers) plus the universal `vc.Ifx` as a helper library; each component still owns its own business contracts and objects; **placement directive, not required behavior (Governance a829ee5 `requirements-analysis`): the SA dispositions it in system design 2.1 and the PO is asked to confirm or amend**; see ontology `component-ownership`, ADR-022 and ADR-030) | none stated |
| GAM-IN-001 | shell, TTT | Shell | CEO direction: exemplar for vc.Framework, traceable | none stated |
| GAM-IN-002 | shell, TTT | Shell | CEO direction: delivery sequence TTT, Checkers, Solitaire, Gin Rummy, Stud, Chess | none stated |
| GAM-IN-003 | shell, TTT | Shell | CEO direction: MAUI and Blazor clients, Aspire | SHELL-AC-06 to 08, AC-14, AC-15 |
| TTT-IN-001 | shell, TTT | Tic-Tac-Toe | CEO request: Tic-Tac-Toe requirements | none stated |
| SHELL-FR-001 | shell | Catalog | Player lists and selects a game | SHELL-AC-01 |
| SHELL-FR-002 | shell | Session | Player starts a game; the rules engine governs | SHELL-AC-02 |
| SHELL-FR-003 | shell | Result | Player sees the engine's result unchanged | SHELL-AC-03 |
| SHELL-FR-004 | shell | Navigation | Player leaves a game and returns to the catalog | SHELL-AC-04 |
| SHELL-FR-005 | shell | Accessible play | Keyboard or screen-reader player plays every game | SHELL-AC-05 |
| GAM-TR-001 | shell, TTT | MAUI client | Player plays the complete catalog on MAUI | SHELL-AC-06, AC-01 to 14 |
| GAM-TR-002 | shell, TTT | Blazor client | Player plays the same journeys in a browser | SHELL-AC-07, AC-01 to 14 |
| GAM-TR-003 | shell, TTT | Aspire orchestration | Developer starts the local environment from a clean machine | SHELL-AC-08, AC-15 |
| TTT-FR-001 | TTT | Start | TTT-UC-001 two players start a game | AC-01 |
| TTT-FR-002 | TTT | Play | TTT-UC-002 active player selects an empty cell | AC-02 to 06 |
| TTT-FR-003 | TTT | Finish | TTT-UC-003 a legal choice completes a line or fills the board | AC-07 to 11 |
| TTT-FR-004 | TTT | Play again | TTT-UC-004 players start another game after review | AC-12 |
| TTT-FR-005 | TTT | Accessible play | TTT-UC-005 keyboard or screen-reader play | AC-13 |
| TTT-BR-001 to TTT-BR-008 | TTT | Play, Finish, Play again, Accessible play | TTT-UC-001 to 005 | AC-01 to 13 as mapped in the source |
| CHK-BR-001 to CHK-BR-007 | checkers | Checkers | Two players play American checkers on one device | CHK-AC-01 to 08 |
| SOL-BR-001 to SOL-BR-007 | solitaire | Solitaire | One player plays Klondike draw-one | SOL-AC-01 to 07 |
| GIN-BR-001 to GIN-BR-007 | gin-rummy | Gin Rummy | Two players play Gin Rummy on one device | GIN-AC-01 to 07 |
| FCS-BR-001 to FCS-BR-005 | five-card-stud | Five-Card Stud | Two players deal and show down five cards | FCS-AC-01 to 05 |
| CHS-BR-001 to CHS-BR-008 | chess | Chess | Two players play standard chess on one device | CHS-AC-01 to 07 |

The shell's decisions table (scope and sequence, navigation, persistence, accessibility, technology, verification) and each game's decisions table are owner questions, not requirements. They are carried into the dispositions below and OQ-nn.

## Category dispositions

Applies to every ID of the feature in its column. `A` is applicable: the criterion is in the source IDs or is the review lead's question to answer; revision, measure and test design are recorded when approved. `N` is notApplicable with the rationale note. `U` is unresolved with the question and owner in the notes. `R` is resolved by the CEO or proposed by the PO as noted. Dispositions are proposed.

| Category | Shell | TTT | Checkers | Solitaire | Gin Rummy | Stud | Chess |
| --- | --- | --- | --- | --- | --- | --- | --- |
| behavior | A | A | A | A | A | A | A |
| terminology | A | A | A | A | A | A | A |
| performance | U-1 | U-1 | U-1 | U-1 | U-1 | U-1 | U-1 |
| resilience | R-2 | R-2 | R-2 | R-2 | R-2 | R-2 | R-2 |
| security | U-3 | U-3 | U-3 | U-3 | U-4 | U-3 | U-3 |
| data | R-2 | A, R-2 | A | A, R-5 | A | A, R-5 | A |
| regulatory | U-6 | U-6 | U-6 | U-6 | U-6 | U-7 | U-6 |
| accessibility | A, R-8 | A, R-8 | A, R-8 | A, R-8 | A, R-8 | A, R-8 | A, R-8 |
| operations | A, U-9 | N-1 | N-1 | N-1 | N-1 | N-1 | N-1 |
| verification | U-10 | U-10 | U-10 | U-10 | U-10 | U-10 | U-10 |
| technology | U-11 | N-2 | N-2 | N-2 | N-2 | N-2 | N-2 |

Applicable notes. Behavior: journeys and acceptance in the IDs above. Terminology: mandatory; ontology entries are draft and unpublished, so dependent design work waits for PO approval. Data: game-state invariants are stated (board counts, no card dealt twice, 52 cards on foundations, one result per game). Accessibility: SHELL-FR-005 and TTT-BR-008 require keyboard, screen reader and not color alone for every shipped game. Operations (Shell): GAM-TR-003 requires a documented, clean-machine Aspire launch.

| Note | Disposition detail | Owner | Affected IDs |
| --- | --- | --- | --- |
| U-1 | Target devices, move-response threshold, measurement window, and load for Chess move generation (perft, CHS-AC-02) are not stated. The system design proposes constraints for SA and EA confirmation. | SA | all features, CHS-AC-02 |
| R-2 | Resolved 2026-12-07 (CEO, OQ-01, OQ-02): leaving discards play; nothing persists across restarts; offline operation is not required. | CEO | SHELL-FR-004, SHELL-AC-04, TTT-BR-005 |
| U-3 | Shared-device trust and data collection review; no accounts, network or storage are stated, but no security review is recorded. | Security Architect | shell, TTT, Checkers, Solitaire, Stud, Chess |
| U-4 | As U-3, plus private hands on a shared device. The CEO decided a hand-over screen between turns (OQ-08); Security Architect review remains. | Security Architect and PO | GIN-BR-001, OQ-08 |
| R-5 | PO proposed (OQ-07): injectable shuffle source; seeded or fixture decks in tests. TA designs the fixtures. | PO and TA | SOL-BR-001, FCS-BR-001, OQ-07 |
| U-6 | Applicable obligations for a local game with no accounts or network, if any. | PO with Security Architect | all features |
| U-7 | As U-6; no betting or pot exists (CEO decided, OQ-19), so no wagering obligation arises unless betting is added later (FCS-BR-004). | PO with Security Architect | FCS-BR-003, FCS-BR-004, OQ-19 |
| R-8 | PO proposed (OQ-20): WCAG 2.2 AA intent, keyboard operation, screen-reader names for every cell, piece and card, and non-color cues (letters, piece-type text, rank and suit text). | PO | SHELL-FR-005, TTT-BR-008, OQ-20 |
| U-9 | Supported environments, and how to verify and restore a working installation. | Infrastructure AA and DevOps Architect | GAM-TR-003, SHELL-AC-08 |
| U-10 | Independent checks for reachable positions, rejection behavior, deterministic card fixtures, and accessible play per client. | TA | all features |
| U-11 | MAUI, Blazor and Aspire versions, MAUI target platforms (Android, iOS and macOS are deferred), supported browsers, Blazor hosting model. Offline operation is not required (CEO, OQ-02). | EA | GAM-TR-001 to GAM-TR-003, OQ-06 |
| N-1 | Games ship only inside the Gamer shell application; deployment, monitoring and restoration are specified once for the shell (Shell column). | PO | each game feature |
| N-2 | A game adds no platform of its own; it inherits the shell's technology decisions (U-11). | PO | each game feature |

## Rule-level questions

Conflicts and ambiguities in the originals are tracked in the [ontology](ontology.md) open questions. All are answered in its Resolutions section: CEO decided OQ-01, OQ-02, OQ-08, OQ-10, OQ-14, OQ-16, OQ-17, OQ-18 and OQ-19; PO proposed OQ-03 to OQ-07, OQ-09, OQ-11 to OQ-13, OQ-15 and OQ-20. Dependent design work may proceed on the draft; CEO approval of the ontology is still required before the System Design is approved.
