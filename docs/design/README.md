---
title: Gamer design
address: suite/design
owner: agent/sa
status: draft
version: 0.6.0
last_updated: 2026-12-08
tags: [gamer, design, index]
---

# Gamer design

Register approved system interactions, component contracts, verification plans and architecture decisions here with stable addresses, owners and revisions. Revision 0.6.0 (2026-12-08) rechecks every document against re-pinned Governance a829ee5 (Ifx c1cc15a, Agentic 8e1c9e9): input disposition, Governance conflicts C-1 to C-3 for CEO decision, boundary type inventory, Mermaid diagrams and design evidence (ADR-037). Revision 0.5.0 reworks every document for the CEO rulings on Ifx: two layers (universal `vc.Ifx` consumed; a restricted suite-local Ifx with interfaces, abstract generics and null providers only), one generic Session Manager (ADR-033, CEO decision pending), Access-only storage and Util randomness. Revision 0.4.0 reworked the documents for component-owned contracts and the two Resource Access components (catalog JSON and game state).

| Document | Address | Content |
| --- | --- | --- |
| [System design](system-design.md) 0.4.0 | `suite/design/system-design` | Requirements analysis, volatility analysis, decomposition (one generic Session Manager, Catalog Manager, per-game Engines, `Access.Catalog`, `Access.GameState`, `Util.Randomness`, suite-local Ifx), component-owned business contracts, quality constraints, technology |
| [Interactions](interactions.md) 0.4.0 | `suite/design/interactions` | Ordered component interactions per use case and game (composition) |
| [Decisions](decisions.md) 0.4.0 | `suite/design/decisions` | Architecture decision records ADR-001 to ADR-037 (history kept; ADR-033 and ADR-036 conflict with Governance, ADR-035 is conditional: CEO decision needed) |
| [Validation](validation.md) 0.4.0 | `suite/design/validation` | Design validation, requirement traceability, open items |
| [Verification design](verification-design.md) 0.4.0 | `suite/design/verification-design` | Per-component contract tests with no shared kit, Ifx content scan, acceptance-criterion traceability, fixtures, parity and integration scenarios, quality criteria (agent/ta) |

The first four are owned by `agent/sa` and the verification design by `agent/ta`. All are draft, awaiting CEO approval and ontology approval.
