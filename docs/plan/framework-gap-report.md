---
title: Framework gap report 2
address: suite/plan/framework-gap-report-2
owner: agent/pm
status: draft
version: 0.2.0
---

# Framework gap report 2

Guidance misses found while designing Gamer. Checked against Governance `origin/main` at `d9c4c1a` (#38) and Ifx `13faad7` (#55). Each gap gives what happened, what the text says now, why that was not enough, a proposed fix and a check that proves the fix.

Ownership terms below: *CEO ruling* means a direction given in the Gamer session on 2026-12-07 that the Governance text does not yet state.

## Already covered by #38 (verify only)

| Item | Where it is now covered |
| --- | --- |
| Shared business contracts and god-objects banned | `contracts-and-public-surface.md`, Rules, third bullet |
| Business types may not live in IFX or Util | `architecture-and-vbd-boundaries.md`, "IFX scope"; `contracts-and-public-surface.md` fourth bullet |
| Conflicting placement or sharing directives in requirements, ontology or prompts | `design-validation.md`, Validate, sixth bullet |
| Ownership verification at design validation | `design-validation.md`, Validate, fifth bullet |
| Response shape is the Ifx shape (`Success`, `ErrorsCollection`, `FaultsCollection`) | `contracts-and-public-surface.md`, Rules. This makes the Gamer ADR-034 question already decided by Governance. |

## A. Conflicts between CEO rulings and the current text

### A1. Abstract domain-shaped shells in IFX

- **What happened.** The CEO ruled: IFX may hold an abstract generic card with no suit, color or value. The design agent proposed a `Pile<TItem>` in the suite-local Ifx to remove duplication across three card Engines (ADR-035).
- **Current text.** "Business rules, component service contracts, and domain-bearing types belong to the owning component… Generic parameters, common naming, or multiple consumers do not make a business capability technical." (`architecture-and-vbd-boundaries.md`, IFX scope)
- **Why a gap.** A "card" or "pile" is a domain noun even when its members are generic. The text cannot say whether it is allowed. An agent reading it strictly rejects the CEO ruling. An agent reading it loosely can put a whole business type in IFX behind a generic parameter.
- **Proposed fix.** State the test. For example: IFX may hold a generic container only when its name and members are domain-neutral (for example `Pile<T>`, not `Card`, `Deck`, `Hand`) and it carries no domain constraint, rule or invariant. Name the rejected cases.
- **Check.** A reviewer can classify `Pile<T>`, `Deck<T>`, `Card<TValue>`, and `Board<TCell>` as allowed or rejected from the text alone.

### A2. Providers

- **What happened.** The CEO ruled that Ifx may hold provider interfaces and a null provider default, but never a real provider implementation. The first design put a randomness provider in Ifx.
- **Current text.** No definition of "provider" in Governance. IFX scope lists "telemetry, serialization, clock abstractions and transport" as examples, which reads as permitting implementations.
- **Why a gap.** "Clock abstraction" in IFX can be an interface or a working implementation. Nothing says which.
- **Proposed fix.** Define provider: an interface that a component calls for a technical capability. IFX holds the interface and a null (no-op) default. A provider with behavior or storage is implemented in a Util or an Access component.
- **Check.** A time, random and storage provider each map to a clear owner.

### A3. Generic engine interface

- **What happened.** To remove a 1:1 Manager-to-Engine mapping, the design proposed one generic engine interface in Ifx, generic over each game's state, move and outcome types, so one Session Manager drives every Engine (ADR-033). The CEO also ruled "Ifx cannot be an engine".
- **Current text.** "IFX may expose technical interfaces… independent of suite business domains." Also "component service contracts… cannot be relocated" into IFX.
- **Why a gap.** A Manager-to-Engine abstraction is a contract between two components, which is a component service contract. It is also generic and behavior-free. The text does not say which wins.
- **Proposed fix.** Rule explicitly whether an abstraction over a component boundary is technical or a service contract. If the answer is "service contract", the owning Manager publishes it and Engines adapt to it.
- **Check.** The Gamer ADR-033 fallback (Manager-owned contract) and the Ifx-interface option each classify unambiguously.

## B. Missing rules

### B1. Every data store is an Access component

- **What happened.** The first design placed the game list and rules in an Access component, and an in-memory store alone in a shell. The CEO ruled that every store is an Access component, even in memory.
- **Current text.** Access is "query and persistence patterns; lowest expected rate of change." No sentence covers in-memory or cache stores.
- **Why a gap.** An in-memory dictionary can be written anywhere. Also, `util-components.md` says a Util "may hide a complete VBD stack (Manager, Engine, Access) behind a single entry library", which lets storage hide inside a Util.
- **Proposed fix.** Add to the Access definition: any component state that outlives a call, including in-memory, is held by an Access component. Add to Util: a hidden Access stack must still be named and owned as an Access, or restrict the allowance.
- **Check.** A reviewer can reject an in-memory store inside a Util or Engine from the text.

### B2. Util forms

- **What happened.** The CEO ruled that Utils may be wrappers for subsystems or simple static helpers; randomness was a candidate.
- **Current text.** "Utilities are usually static helpers." and the hidden-stack allowance.
- **Why a gap.** "Usually" gives no limits, and a wrapper for an external subsystem is not named.
- **Proposed fix.** List the forms: static helper, subsystem wrapper, hidden VBD stack for technical capabilities. Restate that business content is prohibited.
- **Check.** A randomness Util, a JSON wrapper and a clock helper each fit a named form.

### B3. Two-layer Ifx

- **What happened.** The CEO directed: use upstream `vc.Ifx` as a helper library, and create a suite-local Ifx for needs specific to this suite.
- **Current text.** "IFX – the suite-local software framework…" in Governance. Ifx #55 defines the infrastructure scope but not how a suite consumes it.
- **Why a gap.** Two things carry the name IFX: the upstream repository pinned in `framework-lock.json`, and a suite-local project. Nothing separates their rules, how the suite consumes the upstream package (package, source, or project reference), how the pin is checked, or who owns the local one.
- **Proposed fix.** Add a "Consuming upstream Ifx" section to `framework-adoption.md`: package-only consumption at the pinned revision, no source copying, and the local Ifx lists what it adds and why upstream could not host it.
- **Check.** A suite can answer "which Ifx does this type belong to" for any shared type.

### B4. Data-driven rules

- **What happened.** The CEO asked whether game rules could be stored in JSON. The honest answer is split: parameters yes, control flow no. The design recorded this as ADR-036.
- **Current text.** None. Access is described as persistence patterns, Engine as behavior.
- **Why a gap.** Without guidance, agents either embed rules in data and build an interpreter, or ignore data-driven parameters.
- **Proposed fix.** State: parameters and configuration (tables, thresholds, layouts) may live in data owned by an Access component and be read by an Engine. Rule logic stays in the Engine. A rules interpreter is its own volatility and needs an SA decision.
- **Check.** A scoring constant and a capture rule classify differently.

### B5. Decomposition by feature list

- **What happened.** The first design had one Engine per game and one Manager per game. The 1:1 Manager-to-Engine map and the "category" taxonomy (board, card, strategy) were not caught until the CEO challenged them.
- **Current text.** `decomposition.md` asks "is this boundary based on volatility or merely on a feature/function name?" `design-validation.md` asks for "a stated volatility rationale".
- **Why a gap.** A stated rationale is easy to write after the fact. Nothing lists the known smells.
- **Proposed fix.** Add a smell list: a Manager that only forwards to one Engine, components that mirror the requirements list, category used as a volatility boundary, duplicated stable concepts forced by a boundary.
- **Check.** Each smell produces a required rationale or a redesign.

## C. Process and tooling gaps

### C1. Ontology baking in architecture

- **What happened.** The draft ontology defined "Suite-local Ifx: the shared library inside this suite holding game contracts, primitives and catalog metadata." The design inherited it. The ontology is approved before design.
- **Current text.** The ontology is "the PO's business terminology". Nothing bars architecture terms.
- **Proposed fix.** Ontology entries describe business concepts only. Component names, project layout and sharing decisions belong to System Design.
- **Check.** PO checklist has the item; `design-validation.md` rejects a design that cites the ontology for placement.

### C2. Requirements that prescribe structure

- **What happened.** Requirement GAM-SH-003 specified a shared Ifx for contracts. The SA copied it.
- **Current text.** Covered by `design-validation.md` (sixth bullet) at validation time, after the design exists.
- **Remaining gap.** Intake does not screen. The conflict surfaces late.
- **Proposed fix.** Add the same screen to requirements intake: flag any requirement that dictates component placement or sharing.

### C3. Detecting a type owned by nobody

- **What happened.** Types such as game result and card were defined in a shared project used by two or more components, with no single owner.
- **Current text.** `design-validation.md` verifies ownership "for each affected business contract and object", but starts from objects already assigned an owner.
- **Remaining gap.** It does not require listing every type used across a boundary.
- **Proposed fix.** Require a table of every type that crosses a component boundary with its owner. Any type with two definers or no owner fails.

### C4. Solo-CEO waiver

- **What happened.** Step 2 of project delivery needs a Scribe, an independent auditor and a supervisor. None existed. The CEO waived the independent steps in session, and readiness was recorded in `status.md` with no Scribe receipt.
- **Current text.** "Before the Scribe exists the CEO retains the signed launch decision and installer receipts outside worker control."
- **Why a gap.** That covers installation, not a long-running waiver. Nothing defines what a waiver allows, its expiry, or how agents mark records written under it.
- **Proposed fix.** Define a recorded waiver mode: scope, which gates stay mandatory, how it is marked in records, and how to leave it.

### C5. Restart

- **What happened.** The CEO asked to "restart the development process" and then authorized deleting `src/` and `tests/`. The workflow offered no procedure.
- **Current text.** The suite ID and CEO launch revision are the "restart key", with recovery rules in `framework-adoption.md`.
- **Why a gap.** Nothing says what is preserved (intake, requirements, receipts), what may be discarded (code, designs), or which gate resets.
- **Proposed fix.** Add a restart section: what is kept, what is deleted, and that the gate falls back to `ready` until design is reapproved.

### C6. Pinned revisions unavailable locally

- **What happened.** Worktrees for the pinned Governance and Agentic revisions failed with "invalid reference" until `git fetch` ran. The pin guidance exists but no tooling materializes it.
- **Proposed fix.** Add a `framework.py` command that fetches a pin read-only into a scratch directory.

### C7. Validator depth

- **What happened.** `framework.py validate` returned `structure: valid` and `readiness: unchecked` throughout, including while the design violated the ownership rule.
- **Proposed fix.** Add a design lint: flag business-type declarations in IFX, Util or shared projects, and flag a type defined by more than one project.

## D. Agent behavior

### D1. No pre-publish self-check

- **What happened.** The SA agent repeated the requirement wording, then its own earlier plan, without testing them against the ownership rule. The CEO caught three architecture errors in review.
- **Current text.** `design-validation.md` lists checks but states nobody runs them before the SA submits.
- **Proposed fix.** In the SA procedure (Agentic), require the SA to run the validation list against the draft and record the result with the submission.
