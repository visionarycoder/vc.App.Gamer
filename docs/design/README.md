---
title: Gamer design
address: suite/design
owner: agent/sa
status: draft
version: 0.5.1
last_updated: 2026-12-13
tags: [gamer, design, index]
---

# Gamer design

Register approved system interactions, component contracts, verification plans and architecture decisions here with stable addresses, owners and revisions. Revision 0.6.0 (2026-12-08) rechecks every document against re-pinned Governance a829ee5 (Ifx c1cc15a, Agentic 8e1c9e9): input disposition, Governance conflicts C-1 to C-3 for CEO decision, boundary type inventory, Mermaid diagrams and design evidence (ADR-037). Revision 0.5.0 reworks every document for the CEO rulings on Ifx: two layers (universal `vc.Ifx` consumed; a restricted suite-local Ifx with interfaces, abstract generics and null providers only), one generic Session Manager (ADR-033, CEO decision pending), Access-only storage and Util randomness. Revision 0.4.0 reworked the documents for component-owned contracts and the two Resource Access components (catalog JSON and game state).

| Document | Address | Content |
| --- | --- | --- |
| [[system-design|System design]] 0.6.2 | `suite/design/system-design` | Revision 0.6.0 section 10 (ADR-040 engine-family contracts, UI presentation, help, later Backgammon). Requirements analysis, volatility analysis, decomposition (one generic Session Manager, Catalog Manager, per-game Engines, `Access.Catalog`, `Access.GameState`, `Util.Randomness`, suite-local Ifx), component-owned business contracts, quality constraints, technology |
| [[interactions|Interactions]] 0.5.0 | `suite/design/interactions` | Ordered component interactions per use case and game (composition) |
| [[decisions|Decisions]] 0.6.5 | `suite/design/decisions` | Architecture decision records ADR-001 to ADR-040 (history kept; ADR-033 and ADR-036 conflict with Governance, ADR-035 is conditional: CEO decision needed; ADR-038 GameSession Manager; ADR-039 Fluent 2 presentation and card decks, proposed; ADR-040 re-resolution options for ADR-033/035/036 against a28c9b7, CEO accepted 2026-12-13; board art item in ADR-039) |
| [[validation|Validation]] 0.5.0 | `suite/design/validation` | Design validation, requirement traceability, open items |
| [[security-review|Security review]] 0.1.1 | `suite/design/security-review` | Shared-device, privacy and regulatory review (U-3, U-4) |
| [[third-party-components|Third-party components]] 0.2.0 | `suite/design/third-party-components` | Pinned Fluent packages, icon font and provenance |
| [[verification-design|Verification design]] 0.4.0 | `suite/design/verification-design` | Per-component contract tests with no shared kit, Ifx content scan, acceptance-criterion traceability, fixtures, parity and integration scenarios, quality criteria (agent/ta) |

The first four are owned by `agent/sa` and the verification design by `agent/ta`. All are draft, awaiting CEO approval and ontology approval.
