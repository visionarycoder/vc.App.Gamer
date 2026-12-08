---
title: Framework gap report 2
address: suite/plan/framework-gap-report-2
owner: agent/pm
status: draft
version: 0.3.0
last_updated: 2026-12-08
tags: [gamer, plan, framework, gaps]
---

# Framework gap report 2

Guidance misses found while designing Gamer. Re-checked against Governance `a829ee5` (adds #39 ownership evidence before design approval, #40 design evidence and approval-reset findings, #41 Markdown metadata and Mermaid), Ifx `c1cc15a`, Agentic `8e1c9e9` and Framework `cd06daf` (hydrate command, validation scope). Each open gap gives what happened, what the text says now, why that was not enough, a proposed fix and a check.

*CEO ruling* means a direction given in the Gamer session on 2026-12-07 that the Governance text does not state.

Status key: **Covered** (quote given), **Partially covered** (remainder stated), **Open** (searched, nothing found). Paths are under `vc.Governance` unless noted: `IS` = `docs/implementation-standards`, `SD` = `docs/software-delivery-governance`, `TM` = `docs/the-method`.

## Status summary at a829ee5

| Gap | Title | Status |
| --- | --- | --- |
| A1 | Abstract domain-shaped shells in IFX | Partially covered |
| A2 | Providers and null defaults | Open |
| A3 | Manager-to-Engine abstraction | Partially covered |
| B1 | Every data store is an Access component | Covered |
| B2 | Util forms | Covered |
| B3 | Two-layer Ifx | Partially covered |
| B4 | Data-driven rules | Covered |
| B5 | Decomposition smells | Covered |
| C1 | Ontology baking in architecture | Covered (but see E1) |
| C2 | Requirements that prescribe structure | Covered |
| C3 | Type owned by nobody | Covered |
| C4 | Solo-CEO waiver | Open |
| C5 | Restart | Covered |
| C6 | Pinned revisions unavailable locally | Partially covered |
| C7 | Validator depth | Partially covered |
| D1 | No pre-publish SA self-check | Covered |
| E1-E3 | New gaps | Open |

Totals for A1-D1: 9 covered, 5 partially covered, 2 open. Three new gaps (E1-E3) are open.

## Already covered (verify only)

| Item | Where it is covered |
| --- | --- |
| Shared business contracts and god-objects banned (#38) | `IS/architecture/contracts-and-public-surface.md`, Rules: "Suite-global business contract assemblies, common business object packages, and god-objects that combine independent component responsibilities or invariants are prohibited regardless of project, package, folder or namespace name." |
| Business types may not live in IFX or Util (#38) | `architecture-and-vbd-boundaries.md`, IFX scope: "IFX and Util must never define, host, re-export or depend on them." |
| Conflicting placement directives (#38) | `TM/system-design/design-validation.md`, Validate: "Verify disposition of conflicting placement or sharing directives found in requirements, ontology, prompts or existing implementations." |
| Response shape is the Ifx shape | `contracts-and-public-surface.md`, Rules: "Component responses use the Ifx response shape: `Success: bool`, `ErrorsCollection: ErrorCollection`, and `FaultsCollection: FaultCollection`." |
| **B1** Every store is Access | `IS/data-and-security/data-access-standards.md`, Rules: "Assign each authoritative suite data store to an Access component, including in-memory stores that retain records across calls." Also `architecture-and-vbd-boundaries.md`, Component types: "**Access** – owns query and storage volatility for a resource, including an authoritative in-memory store." Hidden stacks: `IS/architecture/util-components.md`, Rules: "Any hidden Access component owns its resource and follows the Access rules within the Util." Residual wording on caches is E3. |
| **B2** Util forms | `util-components.md`, Definition: "Choose a static helper, a wrapper around an external subsystem, or a single entry library backed by a private VBD stack when the capability needs those internal boundaries." Rules: "A Util must not contain business-related content." |
| **B4** Data-driven rules | `data-access-standards.md`, Rules: "An Access component may own storage and retrieval of versioned decision parameters such as rates, limits and lookup tables. The responsible Engine applies the business rules… If the design introduces executable expressions or a rules interpreter, identify its volatility and obtain the SA's design decision before implementation." Gamer ADR-036 already agrees. |
| **B5** Decomposition smells | `TM/system-design/decomposition.md`, "Review boundary choices": "Examine a Manager that only forwards to one Engine, components that mirror a feature list, category labels used as boundaries and a stable concept repeated solely because of a proposed boundary." Referenced from `design-validation.md`, first bullet. |
| **C1** Ontology holds business meaning only | `TM/ontology.md`, Purpose: "Record component placement, contract ownership and project layout in System Design and Detailed Design. Preserve any proposed placement directive with its original input and route it through intake." Design side: `design-validation.md`: "Resolve placement against approved architecture and use ontology citations for business meaning." The stale `local-ontology.md` is E1. |
| **C2** Intake screens structure directives | `SD/workflows/framework-adoption.md`, "Intake before and after handoff", Proposed requirement row: "Flag component placement, sharing, dependencies and other proposed design choices for accountable review." Also "At intake preserve each proposed architecture directive and the product outcome it was meant to support." |
| **C3** Type owned by nobody | `TM/system-design/structure.md`, "Boundary type inventory": "Trace operation parameters, results, event payloads, and domain-bearing types exposed through wrappers or generic arguments. For each entry record the interaction, defining project or artifact, single owner, approved consumers… A type with competing definitions or no accountable owner blocks approval of the affected interaction." `design-validation.md`: "Reconcile the boundary type inventory with the affected contracts and reject missing owners or competing definitions." |
| **C5** Restart | `SD/workflows/framework-adoption.md`, "Authorized development reset": "A request to restart development starts a scoped change under the existing launch unless the CEO explicitly issues a new launch… Preserve original intake, approved requirements and ontology, decisions, grant history, journal and receipts. Preserve the prior code and design revisions in the recovery record." and "Reapprove affected designs and plans and verify publication prerequisites before issuing fresh dependent assignments." Removal needs "explicit removal or replacement approval from the responsible AA for application code and the TA for test assets". |
| **D1** SA self-check | `design-validation.md`, Validate: "The SA runs these checks on the draft and records findings and evidence with the submitted revision. The independent approver repeats the checks against that exact revision." Searched Agentic `8e1c9e9` (`*.md`) for a matching SA procedure: none; the rule lives only in Governance. |
| Design approval and reset findings (#39, #40) | `design-validation.md`, Completion: "The SA cannot approve its own revision… Silence never approves a design." and "A revision invalidates its approvals and affected downstream evidence." Mermaid: "Review the required System Design Mermaid diagrams against the written boundaries and interaction paths." |
| Engine-to-Engine banned | `architecture-and-vbd-boundaries.md`, Call hierarchy: "Engines must not call other Engines." (context for E2) |

## A. Conflicts between CEO rulings and the current text

### A1. Abstract domain-shaped shells in IFX — Partially covered

- **What happened.** The CEO ruled: IFX may hold an abstract generic card with no suit, color or value. The design agent proposed a `Pile<TItem>` in the suite-local Ifx to remove duplication across three card Engines (ADR-035).
- **Status at a829ee5.** `architecture-and-vbd-boundaries.md`, IFX scope: "Evaluate a proposed IFX type by its responsibility, public API, invariants and dependencies. A bounded buffer can have capacity and ordering rules that apply to any element type… Use neutral names for technical types and test whether the same API and rules apply in an unrelated business domain." This supplies a test and admits a `Pile<T>`-like container.
- **Remaining.** The test rejects a type named `Card`, even an abstract one, so the CEO ruling still conflicts with the text. `Deck<T>`, `Card<TValue>` and `Board<TCell>` are not classified. The text does not say whether a CEO ruling that overrides the neutral-name rule needs a `ceo-override-decision` record.
- **Proposed fix.** Add examples to IFX scope: `Pile<T>` allowed (neutral name, no domain rule); `Card`, `Deck`, `Hand` rejected (domain nouns). Cross-reference the CEO override record for exceptions.
- **Check.** A reviewer classifies `Pile<T>`, `Deck<T>`, `Card<TValue>` and `Board<TCell>` from the text alone.

### A2. Providers and null defaults — Open

- **What happened.** The CEO ruled that Ifx may hold provider interfaces and a null provider default, but never a real provider implementation. The first design put a randomness provider in Ifx.
- **Status at a829ee5.** Searched Governance `a829ee5` (`IS`, `TM/system-design`, `SD`) and Ifx `c1cc15a` `*.md` for `provider`, `null provider`, `no-op`, `NullObject`. Governance uses "provider" only for the contract-publishing component ("A provider owns the published payload for its operation or event.") and lists "clock abstractions" as IFX content. `solution-and-project-organization.md` says "Keep provider SDKs in their implementations" and discourages folders named `Providers`. Ifx docs mention providers only for bus and persistence in agent prompts. No technical definition, no null default rule, no owner for a real implementation.
- **Why a gap.** "Clock abstractions" can be an interface or a working implementation. The word "provider" has two meanings in the same document.
- **Proposed fix.** In IFX scope define a technical provider: an interface a component calls for a technical capability. IFX holds the interface and a null (no-op or fixed) default. A provider with behavior, state or an external dependency is implemented in a Util (wrapper or static helper) or an Access component. Reserve "provider" for the contract-publishing role elsewhere, or rename it.
- **Check.** Time, random and storage providers each map to one owner.

### A3. Manager-to-Engine abstraction — Partially covered

- **What happened.** To remove a 1:1 Manager-to-Engine mapping, the design proposed one generic engine interface in Ifx, generic over each game's state, move and outcome types, so one Session Manager drives every Engine (ADR-033). The CEO also ruled "Ifx cannot be an engine".
- **Status at a829ee5.** `architecture-and-vbd-boundaries.md`, IFX scope: "An interface that defines a business operation or a Manager-to-Engine interaction remains a component contract even when every input and output is generic." This decides the Ifx option: rejected.
- **Remaining.** It does not say who owns a contract that several Engines implement for one Manager. Governance assigns a contract to its provider ("Reuse of a provider contract by multiple authorized consumers leaves ownership with the provider"), but there are many providers and one consumer. Nor does it say whether a polymorphic family of Engines behind one contract counts as a volatility or a smell (see decomposition review).
- **Proposed fix.** In `contracts-and-public-surface.md` state who owns a contract implemented by several Engines (for example the consuming Manager's AA publishes it and each Engine adapts), and that this needs a recorded volatility rationale.
- **Check.** Gamer ADR-033 fallback (Manager-owned contract) classifies from text with a named owner.

## B. Missing rules

### B3. Two-layer Ifx — Partially covered

- **What happened.** The CEO directed: use upstream `vc.Ifx` as a helper library, and create a suite-local Ifx for needs specific to this suite.
- **Status at a829ee5.** `SD/workflows/ifx-reuse-escalation.md`, Scope: "The suite-local IFX under `src/ifx/` may consume the universal `vc.Ifx` library." `framework-adoption.md`, step 1: "Record whether the suite consumes upstream Ifx. When upstream use is approved, record the consumption mode and resolved dependency. Record any local IFX additions under the suite-local IFX AA…"
- **Remaining.** Allowed consumption modes are not listed (package, project reference or source copy). Nothing forbids copying upstream source. Nothing says how a shared type is attributed to upstream or local Ifx, how the pinned revision is checked against the consumed package, or what happens on a name clash.
- **Proposed fix.** In `framework-adoption.md` list modes (package at the pinned revision is the default; no source copying), require the local Ifx to list additions and why upstream could not host them, and require a pin check at validation.
- **Check.** For any shared type a suite can answer "which Ifx, which revision".

## C. Process and tooling gaps

### C4. Solo-CEO waiver — Open

- **What happened.** Step 2 of project delivery needs a Scribe, an independent auditor and a supervisor. None existed. The CEO waived the independent steps in session, and readiness was recorded in `status.md` with no Scribe receipt.
- **Status at a829ee5.** Searched `SD`, `TM`, `IS`, `docs/ONBOARDING.md`, `templates`, `tools/TOOLS.md` for `waiver`, `waive`, `solo`, `single person`, `one-person`. Only hits: the council "cannot… waive a domain review" (`authority/implementation-leadership-council.md`) and `project-delivery.md`, Initialize the suite: "Before the Scribe exists the CEO retains the signed launch decision and installer receipts outside worker control… The temporary grant permits only installation, registration, discovery intake and isolated qualification. No application implementation, production action, self-approval or unobserved write is permitted." That covers installation only. Framework `docs/operations.md` has `ceo pause/resume/restart/stop/start` but no waiver mode.
- **Why a gap.** A one-person suite cannot meet the independence rules, and the text forbids self-approval without a sanctioned alternative.
- **Proposed fix.** Define a recorded waiver mode: which independence checks are waived, which stay mandatory (published ontology, design approval, planned gate), how records written under it are marked, its expiry, and how to leave it.
- **Check.** A reviewer can tell from a record whether it was produced under a waiver.

### C6. Pinned revisions unavailable locally — Partially covered

- **What happened.** Worktrees for the pinned Governance and Agentic revisions failed with "invalid reference" until `git fetch` ran.
- **Status at a829ee5.** Framework `docs/operations.md`: "`hydrate --checkouts PATH` | Materialize the release's exact upstream commits in a dedicated directory. Reuse clean matching checkouts." `docs/distribution.md`: `python tools/framework.py hydrate --checkouts upstream --json`. Framework tests show failures for local changes, wrong commit and "Suite lock differs from this Framework release".
- **Remaining.** Hydrate is bound to the Framework release's pins. A suite pinned to other revisions (as Gamer is during upgrade) cannot hydrate its own lock, and it is documented under the Framework distribution flow, not suite adoption. Not wired into `vc framework validate`.
- **Proposed fix.** Let `hydrate` accept the suite's `framework-lock.json` read-only and document it in `framework-adoption.md`.
- **Check.** Fresh clone, run one command, then `git show <pin>:<path>` works for every pin.

### C7. Validator depth — Partially covered

- **What happened.** `framework.py validate` returned `structure: valid` and `readiness: unchecked` throughout, including while the design violated the ownership rule.
- **Status at a829ee5.** Framework `docs/operations.md`: "`validate` | Check suite scaffold, baseline pins, intake and workflow. Reports design approval and readiness as unchecked." `tools/framework.py` returns `"validationScope": "adoption-structure"`, `"designApproval": "unchecked"`. The scope is now explicit, which removes the misleading reading. Governance `tools/check_instructions.py` checks only that Governance text contains the rules.
- **Remaining.** No design or code lint. Business-type declarations in IFX, Util or shared projects, and a type defined in more than one project, are not detected anywhere. Searched Governance `tools/` for design lint, business type, declaration: only a C# layout check.
- **Proposed fix.** Add an opt-in `vc framework lint design` that flags public type declarations in IFX, Util or `*.Common`-style projects, and one type name defined in more than one project, and reports its findings as evidence for the SA self-check.
- **Check.** A fixture with a game type in the local Ifx fails the lint.

## E. New gaps

### E1. `local-ontology.md` contradicts the ontology rule

- **What happened.** The CEO challenge on ontology (C1) is fixed in `TM/ontology.md`, but a second governing text still invites architecture terms.
- **Current text.** `SD/infrastructure/local-ontology.md` (version 1.3.0, last updated 2026-12-05): "A governed local ontology defines business terms, architecture terms, component names, historical names, aliases, relationship types, domain concepts, and approved terminology." Versus `TM/ontology.md`: "Record component placement, contract ownership and project layout in System Design and Detailed Design."
- **Why a gap.** A PO following the first text puts component names into the ontology, which is the Gamer C1 failure. The two texts disagree on whether component names are ontology content.
- **Proposed fix.** Align `local-ontology.md`: business terms only in the PO ontology, architecture terms and component names in System Design. Name which artifact holds historical component names and aliases.
- **Check.** One rule answers "where does the name of a component go".

### E2. Shared behavior between Engines has no home

- **What happened.** ADR-035 proposed a `Pile<TItem>` in the suite-local Ifx to remove duplication across three card Engines. The alternatives were not weighed against the Governance text.
- **Current text.** `architecture-and-vbd-boundaries.md`, Call hierarchy: "Engines must not call other Engines." IFX scope bans business rules and domain-bearing types. `decomposition.md`, review: "a stable concept repeated solely because of a proposed boundary" is a smell.
- **Why a gap.** The text names the smell and bans every sharing route (Engine call, IFX, Util) without stating the remedy: one Engine owning the shared rule, a Manager composing two Engines, or recorded acceptance of the duplicate.
- **Proposed fix.** In decomposition, add the allowed remedies and when each applies. Also say that a stateless algorithm with no business meaning (such as shuffle) may be a Util or IFX helper, which ties to A1 and A2.
- **Check.** A design with duplicated pile logic in two Engines gets exactly one required rationale or redesign.

### E3. Cache and Util state ownership wording

- **What happened.** The randomness provider (A2) and a session list raised the question of which held state is an Access store and which is Util or cache state.
- **Current text.** `data-access-standards.md`, Rules: "Call-local values, client presentation state and replaceable performance caches retain their existing technical or client ownership. Treat a cache used as the authoritative record source as a store." `util-components.md` allows a hidden stack but gives no state rule.
- **Why a gap.** "Existing technical ownership" has no named owner for a cache, and state held by a Util wrapper (a seeded generator) is not classified as either.
- **Proposed fix.** Add: a replaceable cache is owned by the component that reads it or by a Util. Util state must be derivable, replaceable and non-authoritative. Anything else is an Access store.
- **Check.** A seeded random source, a derived lookup cache and a session list classify differently.
