---
title: Gamer design
address: suite/design
owner: agent/sa
status: draft
version: 0.5.0
---

# Gamer design

Register approved system interactions, component contracts, verification plans and architecture decisions here with stable addresses, owners and revisions. Revision 0.5.0 reworks every document for the CEO rulings on Ifx: two layers (universal `vc.Ifx` consumed; a restricted suite-local Ifx with interfaces, abstract generics and null providers only), one generic Session Manager (ADR-033, CEO decision pending), Access-only storage and Util randomness. Revision 0.4.0 reworked the documents for component-owned contracts and the two Resource Access components (catalog JSON and game state).

| Document | Address | Content |
| --- | --- | --- |
| [System design](system-design.md) 0.3.0 | `suite/design/system-design` | Requirements analysis, volatility analysis, decomposition (one generic Session Manager, Catalog Manager, per-game Engines, `Access.Catalog`, `Access.GameState`, `Util.Randomness`, suite-local Ifx), component-owned business contracts, quality constraints, technology |
| [Interactions](interactions.md) 0.3.0 | `suite/design/interactions` | Ordered component interactions per use case and game (composition) |
| [Decisions](decisions.md) 0.3.0 | `suite/design/decisions` | Architecture decision records ADR-001 to ADR-036 (ADR-022 to 036 supersede or amend earlier ones; history kept; ADR-033 to 036 need CEO decision) |
| [Validation](validation.md) 0.3.0 | `suite/design/validation` | Design validation, requirement traceability, open items |
| [Verification design](verification-design.md) 0.3.0 | `suite/design/verification-design` | Per-component contract tests with no shared kit, Ifx content scan, acceptance-criterion traceability, fixtures, parity and integration scenarios, quality criteria (agent/ta) |

The first four are owned by `agent/sa` and the verification design by `agent/ta`. All are draft, awaiting CEO approval and ontology approval.
