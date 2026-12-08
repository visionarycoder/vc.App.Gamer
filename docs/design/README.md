---
title: Gamer design
address: suite/design
owner: agent/sa
status: draft
version: 0.4.0
---

# Gamer design

Register approved system interactions, component contracts, verification plans and architecture decisions here with stable addresses, owners and revisions. Revision 0.4.0 reworks every document for the CEO ruling that each component owns its own contracts and objects (no shared Ifx, no god contracts) and the two Resource Access components (catalog JSON and game state).

| Document | Address | Content |
| --- | --- | --- |
| [System design](system-design.md) 0.2.0 | `suite/design/system-design` | Requirements analysis, volatility analysis, decomposition (per-game Session Managers, per-game Engines, `Access.Catalog`, `Access.GameState`, `Util.Randomness`), component-owned contracts, quality constraints, technology |
| [Interactions](interactions.md) 0.2.0 | `suite/design/interactions` | Ordered component interactions per use case and game (composition) |
| [Decisions](decisions.md) 0.2.0 | `suite/design/decisions` | Architecture decision records ADR-001 to ADR-029 (ADR-022 to 029 supersede or amend earlier ones; history kept) |
| [Validation](validation.md) 0.2.0 | `suite/design/validation` | Design validation, requirement traceability, open items |
| [Verification design](verification-design.md) 0.2.0 | `suite/design/verification-design` | Per-component contract tests with no shared kit, acceptance-criterion traceability, fixtures, parity and integration scenarios, quality criteria (agent/ta) |

The first four are owned by `agent/sa` and the verification design by `agent/ta`. All are draft, awaiting CEO approval and ontology approval.
