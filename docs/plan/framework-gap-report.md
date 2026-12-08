---
title: Framework gap report 2
address: suite/plan/framework-gap-report-2
owner: agent/pm
status: draft
version: 0.1.0
---

# Framework gap report 2

Guidance misses found while designing Gamer, after Governance `d9c4c1a` (#38, component ownership) and Ifx `13faad7` (#55, Ifx scope). Report 1 covered the Ifx scope, the missing ownership ban and the decomposition guard. Each item names the repository to change.

## A. Conflicts with the current upstream wording

| ID | Gap | Evidence | Proposed fix | Repo |
| --- | --- | --- | --- | --- |
| A1 | CEO rulings allow an abstract generic card, deck or hand shape in Ifx with no suit, color or value. #38 says generic parameters do not make a business capability technical, so the two conflict. | `architecture-and-vbd-boundaries.md`, section "IFX scope" | Decide explicitly whether abstract domain-shaped shells (card, deck, board) are allowed. If yes, define the test, for example no domain nouns in names and no domain constraints. | Governance |
| A2 | Ifx may hold a null provider default and provider interfaces, but providers are never defined. The rule that real implementations belong in Access or Util is unstated. | The CEO had to rule on this in session | Define provider. Interfaces and a null default may live in Ifx. Any implementation with behavior or storage is an Access or Util component. | Governance |
| A3 | Generic engine interface in Ifx. #38 forbids component service contracts in Ifx, so a generic `IEngine<TState,TMove,TOutcome>` is unresolved. | Design ADR under discussion | State whether a Manager-to-Engine abstraction is a technical API or a service contract. | Governance |

## B. Missing rules

| ID | Gap | Proposed fix | Repo |
| --- | --- | --- | --- |
| B1 | No rule that every data store is an Access component, even in memory. Nothing says where the in-memory default lives. | Add to the Access definition and the call hierarchy. | Governance |
| B2 | Util definition does not say it may wrap a subsystem or be a simple static helper. | Add both forms to `util-components.md`. | Governance |
| B3 | Two-layer Ifx: how a suite consumes upstream `vc.Ifx` (package or source, pin, read-only) and what a suite-local Ifx may hold. | Add a section to `framework-adoption.md` and the Ifx README. | Governance, Ifx |
| B4 | No guidance on data-driven rules. When game or business rules may live in JSON, where the schema is owned, and that rule logic stays in code. | Add a standard: parameters in data owned by the Access component, logic in the Engine, no embedded rules interpreter. | Governance |
| B5 | Engine granularity. No check that detects decomposition by feature list: one Engine per requirement, a 1:1 Manager-to-Engine map, or categories used as volatility. | Add design-validation questions and a smell list. | Governance |

## C. Process gaps

| ID | Gap | Proposed fix | Repo |
| --- | --- | --- | --- |
| C1 | The ontology is approved before design, yet a draft ontology defined an architecture term ("Suite-local Ifx holding game contracts") that the design then inherited. | Ontology entries must not define components or architecture. Add that to the PO checklist. | Governance |
| C2 | Requirements can prescribe architecture (GAM-SH-003 shared Ifx contracts) and the SA repeated it. | Input conflict routing must flag requirements that prescribe component structure. Check that #38 covers this. | Governance |
| C3 | No design-validation check that scans for a type used by two or more components but owned by neither. | Add a checklist item to `design-validation.md` and the SA checklist. | Governance |
| C4 | No documented solo-CEO waiver. Step 2 of project delivery needs a Scribe, auditor and supervisor, and none existed. I recorded readiness without a receipt. | Define a recorded waiver mode and its limits. | Governance |
| C5 | No restart procedure for discarding existing code and restarting under the same suite ID. | Add to `framework-adoption.md`: what is preserved, what is deleted, which receipts are retained. | Governance |
| C6 | Pinned revisions were not in local clones, so worktrees failed until `git fetch`. | Add a tool command to materialize pinned upstream revisions read-only. | Framework |
| C7 | `framework.py validate` reports `structure: valid` and `readiness: unchecked`. It cannot detect business types in Ifx or shared projects. | Add a design lint: flag business-type declarations in Ifx or Util projects. | Framework |

## D. Agent-behavior gap

| ID | Gap | Proposed fix |
| --- | --- | --- |
| D1 | The SA agent accepted the requirement wording and its own earlier plan without challenge. Nothing required a self-review against the ownership rule before publishing a design. | Add a required pre-publish check to the SA procedure, in Agentic. |
