---
title: Gamer design validation and traceability
address: suite/design/validation
owner: agent/sa
status: draft
version: 0.1.1
last_updated: 2026-12-07
tags: [gamer, design, validation, traceability]
---

# Gamer design validation and traceability

Design validation per `method/system-design/design-validation` for the [system design](system-design.md) revision 0.1.0, with the [interactions](interactions.md) and [decisions](decisions.md). Component abbreviations: Cl clients and Pres; CatM; SesM; Eng-X the engine for game X (TTT, CHK, CHS, SOL, GIN, FCS); Acc; Rnd; Ifx; Host.

## Validation checklist

| Check | Result | Evidence |
| --- | --- | --- |
| Every component boundary has a stated volatility rationale | Pass | System design section 3 and 4.1 (V-01 to V-16) |
| Satisfies approved requirements without rewriting them | Pass, with ontology approval pending | Traceability below; no requirement document was edited |
| Nouns, verbs and rules resolve to the exact published ontology entries | **Open** | The ontology 0.3.0 is draft and unpublished; no digest. Entries are cited at revision 1. Approval is a separate CEO step |
| Changed responsibilities have deterministic owners | Pass | One AA per component (system design 4.1) |
| Cross-component interactions are explicit | Pass | INT-01 to INT-09 and per-game sequences |
| Contract impacts identified | Pass | Section 5.2 and 5.3; all contracts are new and published before services |
| Test Architect impact identified | Pass | Fixture decks, perft, parity harness on `GameView`, accessibility scenarios per client |
| Existing Surface entries considered | Pass (none exist) | New suite; upstream vc.Ifx is read-only and was not extended |
| Ripple minimized | Pass | Adding a game or changing one game's rules touches one Engine plus metadata and presentation |
| Required Change Sets and decision records exist | Partial | ADR-001 to ADR-020 exist; no Change Set because the suite is new and the CEO waived the process |

Closed-hierarchy check: Client calls only Managers; Managers call Engines (through `IGameRules`), Access and Util; Engines call only Ifx; no Engine calls an Engine; no Manager calls a Manager. Passes.

## Traceability

Every requirement ID of the seven documents appears below. AC IDs are the verification measures. TTT acceptance IDs AC-01 to AC-15 are aliased TTT-AC-01 to TTT-AC-15 (OQ-05).

### Direction and shell

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| GAM-SH-001 | CatM, Ifx.Games, Cl | INT-01, ADR-001 | SHELL-AC-01 |
| GAM-SH-002 | All; Eng-TTT first | Delivery sequence (system design 9) | SHELL-AC-02 |
| GAM-SH-003 | Ifx.Responses, Games, Cards, Grids | ADR-003, ADR-004 | none stated; layout and reference review |
| GAM-IN-001 | This traceability, standards conformance | ADR-019 | none stated; document review |
| GAM-IN-002 | PM plan from section 9 of the system design | n/a | none stated |
| GAM-IN-003 | Cl, Host | ADR-009 | SHELL-AC-06 to 08, AC-14, AC-15 |
| TTT-IN-001 | Eng-TTT | per-game sequence | none stated |
| SHELL-FR-001 | CatM, Cl | INT-01 | SHELL-AC-01 |
| SHELL-FR-002 | SesM, Eng, Acc | INT-02, INT-03, ADR-002 | SHELL-AC-02 |
| SHELL-FR-003 | SesM, Ifx.Games | INT-04, ADR-008 | SHELL-AC-03 |
| SHELL-FR-004 | SesM, Acc | INT-06, ADR-011 | SHELL-AC-04 |
| SHELL-FR-005 | Pres, Eng (accessible names) | INT-07, Q-05 | SHELL-AC-05 |
| GAM-TR-001 | Maui, Pres, Host | ADR-009, INT-08 | SHELL-AC-06, AC-01 to 14 |
| GAM-TR-002 | Blazor, Pres, Host | ADR-009, INT-08 | SHELL-AC-07, AC-01 to 14 |
| GAM-TR-003 | Host (AppHost, ServiceDefaults) | INT-09 | SHELL-AC-08, AC-15 |

### Tic-Tac-Toe

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| TTT-FR-001 | SesM, Eng-TTT | INT-02 | AC-01 |
| TTT-FR-002 | SesM, Eng-TTT | INT-03 | AC-02 to 06 |
| TTT-FR-003 | Eng-TTT | INT-04 | AC-07 to 11 |
| TTT-FR-004 | Eng-TTT | INT-05 | AC-12 |
| TTT-FR-005 | Pres, Eng-TTT | INT-07 | AC-13 |
| TTT-BR-001 | Eng-TTT | INT-03, ADR-017 | AC-03, AC-04 |
| TTT-BR-002 | Eng-TTT | INT-03 | AC-01, AC-02, AC-05 |
| TTT-BR-003 | Eng-TTT | INT-04 | AC-07 to 09 |
| TTT-BR-004 | Eng-TTT | INT-04 | AC-08 to 10 |
| TTT-BR-005 | Eng-TTT, SesM | INT-02, INT-05 | AC-01, AC-12 |
| TTT-BR-006 | Eng-TTT, SesM | INT-03 (rejection stores nothing) | AC-02 to 06, AC-11, AC-12 |
| TTT-BR-007 | Eng-TTT, Pres | INT-04 | AC-07 to 11 |
| TTT-BR-008 | Pres, Eng-TTT | INT-07 | AC-13 |

### Checkers

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| CHK-BR-001 | Eng-CHK, Ifx.Grids | INT-02, ADR-013, ADR-017 | CHK-AC-01 |
| CHK-BR-002 | Eng-CHK | INT-03 | CHK-AC-02 |
| CHK-BR-003 | Eng-CHK | INT-03 | CHK-AC-03 |
| CHK-BR-004 | Eng-CHK | INT-03 chain steps | CHK-AC-04 |
| CHK-BR-005 | Eng-CHK | ADR-013 (crowning ends the chain) | CHK-AC-05 |
| CHK-BR-006 | Eng-CHK | INT-04, ADR-013 | CHK-AC-06, AC-07 |
| CHK-BR-007 | Eng-CHK, SesM | INT-03 | CHK-AC-02, AC-03 |

### Solitaire

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| SOL-BR-001 | Eng-SOL, Rnd | INT-02, ADR-010 | SOL-AC-01 |
| SOL-BR-002 | Eng-SOL | `draw-card`, ADR-014 | SOL-AC-02 |
| SOL-BR-003 | Eng-SOL | INT-03 | SOL-AC-03 |
| SOL-BR-004 | Eng-SOL | INT-03 | SOL-AC-05 |
| SOL-BR-005 | Eng-SOL | INT-03 | SOL-AC-04 |
| SOL-BR-006 | Eng-SOL, SesM | INT-03 | SOL-AC-03 |
| SOL-BR-007 | Eng-SOL | INT-04, INT-05, ADR-014 | SOL-AC-06 |

### Gin Rummy

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| GIN-BR-001 | Eng-GIN, Rnd | INT-02, ADR-012, ADR-016, ADR-021 | GIN-AC-01 |
| GIN-BR-002 | Eng-GIN | per-game sequence, ADR-021 (three-pass stock) | GIN-AC-02, AC-03 |
| GIN-BR-003 | Eng-GIN | meld evaluation | GIN-AC-04 |
| GIN-BR-004 | Eng-GIN | ADR-016 | GIN-AC-04, AC-05 |
| GIN-BR-005 | Eng-GIN | ADR-016 | GIN-AC-05, AC-06 |
| GIN-BR-006 | Eng-GIN | ADR-016 | GIN-AC-06 |
| GIN-BR-007 | Eng-GIN | ADR-016 (no layoff, no exposed melds) | none stated |

### Five-Card Stud

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| FCS-BR-001 | Eng-FCS, Rnd | INT-02, ADR-010 | FCS-AC-01 |
| FCS-BR-002 | Eng-FCS | hand ranking | FCS-AC-02 |
| FCS-BR-003 | Eng-FCS | INT-04, ADR-018 | FCS-AC-03, AC-04 |
| FCS-BR-004 | Eng-FCS | ADR-018 (no betting) | none stated |
| FCS-BR-005 | Eng-FCS | INT-05 | FCS-AC-05 |

### Chess

| ID | Components | Interactions and ADR | Verification |
| --- | --- | --- | --- |
| CHS-BR-001 | Eng-CHS, Ifx.Grids | INT-02, ADR-017 | CHS-AC-01 |
| CHS-BR-002 | Eng-CHS | INT-03 | CHS-AC-02 |
| CHS-BR-003 | Eng-CHS | INT-03, INT-04 | CHS-AC-02, AC-03 |
| CHS-BR-004 | Eng-CHS | INT-03 | CHS-AC-04 |
| CHS-BR-005 | Eng-CHS | INT-03 | CHS-AC-05 |
| CHS-BR-006 | Eng-CHS | ADR-015 | CHS-AC-06 |
| CHS-BR-007 | Eng-CHS | INT-04, ADR-015 | CHS-AC-06 |
| CHS-BR-008 | Eng-CHS, SesM | INT-03 | CHS-AC-03, AC-04 |

Parity acceptance for every game (CHK-AC-08, SOL-AC-07, GIN-AC-07, FCS-AC-05, CHS-AC-07, TTT-AC-14) is verified by INT-08. Gin Rummy parity depends on fixture decks (ADR-010).

## Open items blocking or affecting approval

| ID | Item | Owner |
| --- | --- | --- |
| V-1 | CEO approves the ontology; the design then cites entry digests and the validation check on ontology resolution closes | CEO and PO |
| V-2 | CEO reviews the SA refinements marked **CEO review** in [decisions](decisions.md): ADR-007, 009, 014 (Solitaire stuck), 016 (Gin and undercut totals), 021 (three-pass counting interpretation) | CEO |
| V-3 | EA confirms .NET, MAUI platforms and version, Blazor hosting, Aspire version and browsers (system design section 8) | EA |
| V-4 | EA and PO confirm quality targets Q-03 and Q-04 (inventory U-1) | EA, PO |
| V-5 | Security Architect review of shared-device and Blazor circuit privacy (inventory U-3, U-4) | Security Architect |
| V-6 | TA designs fixture decks, perft and parity tests; confirms the insufficient-material set | TA |
| V-7 | Layout exceptions E-1 and E-2 accepted (ADR-020) | SA, CEO |

Design approval: the SA cannot approve its own revision; the CEO acts as approver under the waiver. Approval is pending: CEO: ______ Date: ______
