---
title: Gamer cycle 2 process gaps
address: suite/plan/framework-gaps-cycle2
owner: agent/pm
status: draft
version: 0.2.0
last_updated: 2026-12-13
tags: [gamer, framework, feedback]
---

# Gamer cycle 2 process gaps

## Scope and evidence

Process gaps found while taking the Gamer suite, which already has built code, through a second cycle: a UI look and feel rework, a help feature for all games, and a Backgammon game. Evidence is from `E:\dev\vc.App.Gamer` commits `41fa6dc` through `e54bd17` (planning documents first, then construction of C2-00 to C2-6). Adopted baseline: Framework `db59305`, Governance `a28c9b7`, Agentic `164508a`, Ifx `df1f7d0`. Suite-local items are in `docs/plan/framework-feedback.md` (FB-01 to FB-03); this file is separate and does not repeat them. Nothing here changes a decision, approval or gate.

## GP-01 No approval packet, and no way to record a partial approval

**Observed:** the `planned` gate needs four CEO approvals (ontology; interactions, validation and decisions; verification design; plan with acceptance scenarios). They span about nine documents, each with its own version, revised across 16+ commits. The CEO approved system design 0.6.1 on its own, while the others stayed open, and 0.6.2 followed with a further edit.

**Gaps**
1. There is no single approval packet: a list of document, version and content hash that the approver signs once.
2. The approval is recorded as prose in the document ("approved 0.6.1"), so a later revision (0.6.2) silently leaves the approved text behind. Nothing tells the approver which delta is unapproved.
3. Nothing defines whether a partial approval (one document of the set) counts toward a gate or must be repeated.
4. Plan section 9 is a checklist the PM maintains by hand; it can drift from the real document versions.

**Effect:** the PM has to re-ask the CEO which versions are approved. Risk of recording `planned` against stale versions.

**Suggested change:** Governance defines an approval-packet record (document, version, sha256, approver, date, delta since prior approval) and `framework validate` checks that the gate's packet matches the working files.

## GP-02 Directives have no scope or expiry

**Observed:** in cycle 1 the CEO said board games should stay unchanged. This was context-specific to limit that cycle's change. It was written into requirements and design as a standing constraint ("board games unchanged"), and later blocked board art and engine-contract work until the CEO clarified: "The previous directive was context specific to limit the scope of change during that development cycle."

**Gaps**
1. No field marks a decision or directive as cycle-scoped, permanent or time-boxed.
2. No step reviews carried-forward constraints at the start of a new cycle.
3. Decision records have a status but no "applies until" condition.

**Effect:** a temporary scope limit hardened into a design rule and was applied beyond its purpose, until the CEO happened to correct it.

**Suggested change:** decisions and CEO directives carry `scope` (cycle id or permanent) and `review_at`; the cycle-start checklist lists every cycle-scoped constraint for the CEO to retire or renew.

## GP-03 No documented path for new intake on an already-built suite

**Observed:** cycle 2 added requirements to a suite with code, a recorded `ready` gate and prior approved documents. The framework gave no guidance for:
1. **Gate state.** Does the suite drop back from `ready` or stay? Nothing says a new requirement set re-opens `planned`, so the PM chose to treat it as a new cycle needing a fresh `planned` gate.
2. **Revising an approved requirement versus adding a new one.** The UI work touched existing game requirements; the Backgammon work is a new domain. Both went through intake, but it is unclear when a revision needs re-approval of the original.
3. **Superseding approved design.** ADR-038 and the earlier engine decisions were reopened (ADR-040). There is no rule for re-resolving ADRs when Governance moves; this was done ad hoc (checked the code, wrote options, asked the CEO).
4. **Intake hash upkeep.** `intake.json` records a sha256 per requirement file; every edit invalidates it and must be refreshed by hand.
5. **Phasing.** A later phase (Backgammon) needs requirements now but design detail later; nothing says how much design is required before the `planned` gate for a deferred phase.

**Effect:** the PM improvised each of these; the CEO accepted the choices, but a different PM could choose otherwise.

**Suggested change:** a "next cycle" procedure covering gate reset or retention, revise-versus-new intake, ADR re-resolution on baseline change, hash refresh tooling (`framework intake --refresh`), and the minimum design for a deferred phase.

## GP-04 Design documents grow by revision notes

**Observed:** to keep the approval trail intact, each revision added "revision" sections, supersession notes and history to approved documents. System design is at 0.6.2 with section 10 as a revision overlay, and decisions are at 0.6.5 with ADR-040 amending ADR-038, ADR-039 and ADR-035/036. A reader must apply the overlay to the base text to learn the current design.

**Gaps**
1. No convention separates the current design from its change history.
2. No rule on whether a superseded section is deleted, struck or kept.
3. Approvers must review overlays rather than a consolidated design, and cannot tell what is current without cross-reading.
4. Traceability tables (validation) grow addenda instead of being regenerated.

**Effect:** approval and tracing cost rises each cycle; stale sections (for example the boundary type inventory, section 5.7) remain after the decision that obsoleted them.

**Suggested change:** require a consolidated current design per approval with history in a separate changelog file (or git history), and have `framework validate` flag sections marked superseded that are still in the body.

## Construction-phase findings (added after C2-0 to C2-5 were built, 2026-12-13)

Evidence: `E:\dev\vc.App.Gamer` commits `402a174` through the merge of `feature/c23`. These came from building, not from planning.

## GP-05 No real-browser smoke is required, so a blank UI passed every test

**Observed:** the Blazor client rendered a blank page after C2-1 (`FluentProviders` wrapped the layout and swallowed it). Unit and bUnit tests, the build and the integration tests all passed. It was found only when the first Playwright test ran, several increments later.

**Gaps**
1. The verification design lists test levels but does not require that the app is launched and one page is checked in a real client before an increment is done.
2. "Done" for a UI increment is not defined to include a visible-result check.

**Suggested change:** for any suite with a UI, the verification design must include a launch-and-render smoke test, and the done check for UI increments must name it.

## GP-06 An approved verification need had no way to be retired or marked unrunnable

**Observed:** the approved plan assumed a Windows runner for MAUI window automation (plan item 11, due before C2-6). None existed. The CEO later said to ignore MAUI visual testing. This was handled as a plan edit, with risk R-2 accepted. The MAUI window, deck, board and help pages and motion have never been launched.

**Gaps**
1. No record of verification that is waived or unrunnable, with who waived it and what remains unverified.
2. The waiver changed an approved verification target without a re-approval step (same pattern as GP-01 and GP-02).
3. Sub-agents each reported "not run" for MAUI separately; nothing collects these into one residual-risk list.

**Suggested change:** a verification waiver record (item, reason, approver, residual risk) that the gate and the status report read.

## GP-07 The status "Plan" row accumulates history and is the merge hotspot

**Observed:** `docs/plan/status.md` keeps one table row whose text grows with every increment (now several thousand characters). Each increment, and each parallel branch, edits the same line, so it is unreadable and conflict-prone. The same pattern appeared in the plan (rows annotated "done 2026-12-13; ...").

**Suggested change:** status holds current state only; per-increment results go in an append-only log (one line per entry), and `framework validate` can check the log against the plan rows.

## GP-08 Renumbering a work item has no tooling

**Observed:** moving C2-7 to C3-0 meant editing `validation.md`, `project-plan.md` and `status.md` by hand, plus any text that cites the id.

**Suggested change:** work-item ids are defined once and referenced by key, and a validate check flags a cited id that is not defined.

## GP-09 The gate build can be misleading with incremental builds

**Observed:** after merging two branches, an incremental build reported 7 warnings although the suite builds with warnings as errors. A `--no-incremental` build reported 0. The gate check does not say which build mode counts.

**Suggested change:** the done check should specify a clean build and the exact command.

## GP-10 Parallel (fleet) work lacks a convention for integration

**Observed:** three sub-agents ran in separate git worktrees on branches from one base commit, and merged cleanly only because their file sets barely overlapped. Shared files (`App.razor`, `motion.css`, `Solitaire.razor`, the csproj, `Directory.Packages.props`) were the risk. Nothing says how work packages declare the files they own, who merges, or how a help text that depends on another increment (Solitaire drag help versus drag delivery in C2-3) is kept consistent.

**Suggested change:** work packages list owned files and cross-package dependencies in the plan, and the merge step re-runs the full build and tests as a named check.

## GP-11 Nothing checks that new dependencies and test evidence are documented

**Observed:** C2-6 added a test dependency (`Deque.AxeCore.Playwright`) and tests, and the plan and status were marked done without a provenance row or a verification entry. It was found only when the CEO asked whether everything was documented. Residual risks (MAUI never launched, one flaky UI test, SEC-06 only partly checked) were likewise held in chat and status prose.

**Gaps**
1. `framework validate` does not compare `Directory.Packages.props` with the provenance document.
2. A done item need not cite its verification evidence or list its residual risks.
3. Security-review conditions (such as SEC-06) have no tracked closure state.

**Suggested change:** a done check that lists new dependencies, evidence and residual risks, and a validate rule that every pinned package has a provenance row.

## Candidate order for upstream

GP-01 and GP-03 block the next gate decision; GP-02 and GP-04 reduce rework. GP-05 and GP-06 affect verification quality and should be considered with them. GP-07 to GP-11 are process hygiene. None needs a suite-side change.
