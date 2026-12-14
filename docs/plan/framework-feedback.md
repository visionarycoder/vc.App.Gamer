---
title: Framework feedback from the Gamer suite
address: suite/plan/framework-feedback
owner: agent/pm
status: draft
version: 0.2.0
last_updated: 2026-12-13
tags: [gamer, framework, feedback]
---

# Framework feedback from the Gamer suite

Gaps found while using the adopted Framework baseline (Framework `db59305`, Governance `a28c9b7`). Upstream repositories are read-only for this suite, so these are recorded here for submission to vc.Framework and vc.Governance by the CEO or PM. Nothing here changes the adopted baseline.

## FB-01 The suite-local Ifx has no default status or creation point

**Date and source:** 2026-12-13; CEO direction: "Once the initial system design is completed, the Ifx library should be created. The Ifx library should be part of the system design by default."

**What the guidance says now**
- `architecture-and-vbd-boundaries`: "The IFX Application Architect owns the suite-local IFX design."
- `decomposition` step 9: "Assess only domain-neutral technical capabilities for shared IFX extraction."
- Framework `adoption.md`: "Record which capabilities the suite adds and where consumers obtain the approved artifact for each capability."
- The Ifx scope rules limit what may be in it.

**The gap:** nothing says whether a suite-local Ifx exists by default, when it is created, or whether an empty one is valid. The guidance reads as if it is created only when a capability is extracted, and it names an owner for a library that may not exist.

**Effect in Gamer:** the SA, working only from the adopted text, concluded in ADR-040 that rejecting the three Ifx candidates meant the suite-local Ifx "is not created". The CEO had to correct that. The same ambiguity let ADR-033, ADR-035 and ADR-036 stay in dispute across two Governance re-pins, because content failing the scope test was read as a reason to have no library.

**Suggested change**
1. Governance `system-design` (structure): state that the suite-local Ifx is a default component of every System Design, owned by the Ifx AA, even when it holds no content at first.
2. State when it is created: as the first construction step after the `planned` gate (or at the CEO's chosen point) and before any component that would use it.
3. State that empty is valid, that content enters only through the Ifx scope test, and that rejecting a candidate does not remove the library.
4. Make the Framework validator and the system-design template ask for the Ifx component entry, its owner and its content list (possibly "none").
5. Keep the existing rule that the universal `vc.Ifx` package is read-only for suites; say it next to the above so the two layers are not confused.

**Suite action taken:** [[../design/system-design|System design]] 0.6.2 section 10.5, ADR-040 amendment, and plan item C2-00.

## FB-02 Role-combination waiver exists only as prose in older suites

**Observation:** Governance GOV-03 (`role-combination-waivers`, a28c9b7) requires a recorded `waiver.json`; prose in `status.md` waives nothing. Gamer's 2026-12-07 CEO waiver is prose only.

**Gap:** the upgrade receipt and migration notes do not tell an adopting suite that an existing prose waiver stops counting, or when the delivery gate will start to enforce it.

**Suggested change:** add a migration note to the upgrade preview for GOV-03 naming the waiver as a required follow-up, and a `framework doctor` warning when `status.md` mentions a waiver but no `waiver.json` exists.

**Suite action taken:** deferred by the CEO until the delivery gate activates ([[status|status]]).

## FB-03 Runtime host not installed after upgrade

**Observation:** after a successful `upgrade --apply`, `framework status` and `framework ceo` fail with "Install the runtime bundle or supply the pinned upstream/agentic checkout".

**Gap:** the upgrade output does not say that `framework hydrate --suite-lock` is the next step, so the suite looks upgraded but cannot run the runtime commands.

**Suggested change:** print the hydrate step in the upgrade receipt.

**Suite action taken:** none yet.

## FB-04 to FB-14 Cycle 2 process gaps

Eleven further gaps (approval packets, directive scope, intake on a built suite, design overlays, real-browser smoke, waived verification, status row growth, work-item renumbering, build mode, parallel work, undocumented dependencies and evidence) are written up in full, with evidence and suggested changes, in [[framework-gaps-cycle2|Cycle 2 process gaps]] (GP-01 to GP-10). Map: FB-04 = GP-01, FB-05 = GP-02, FB-06 = GP-03, FB-07 = GP-04, FB-08 = GP-05, FB-09 = GP-06, FB-10 = GP-07, FB-11 = GP-08, FB-12 = GP-09, FB-13 = GP-10, FB-14 = GP-11.
