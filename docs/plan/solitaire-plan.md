---
title: Solitaire and Util.Randomness implementation plan
address: suite/plan/solitaire-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, solitaire, randomness]
---

# Solitaire and Util.Randomness implementation plan

Branch `feature/solitaire` (worktree `E:\dev\wt\gamer-solitaire`), built on the merged Tic-Tac-Toe slice. Not merged, not pushed.

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified** and the CEO chose to proceed unqualified. No approval or evidence record was created or edited.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions and this plan records that fact. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## CEO decisions applied

- OQ-16 / ADR-021: draw one card; three passes through the stock (the waste is turned over twice).
- Per-game Session Manager with its own `.Contract` (as TTT); each component owns its `.Contract` and consumers reference only that.
- Randomness belongs to a Util component. The Engine never shuffles: the Manager asks `IRandomnessUtil` for an arrangement and hands it to the Engine, so the Engine stays pure and testable.

## Components built

| Component | Projects | Traces to |
|---|---|---|
| Util Randomness | `.Contract`, `.Service` | shuffle/draw of a sequence; reusable by Gin Rummy and Five-Card Stud |
| Engine SolitaireRefereeing | `.Contract`, `.Service` | SOL-BR-001..007 |
| Manager SolitaireSession | `.Contract`, `.Service` | start, draw, move, view, start again, leave |
| Catalog / Composition / Client | edits only | solitaire shipped; DI registration; `/games/solitaire` screen |

Util.Randomness API: `CreatePermutation(count)` and `CreateSeededPermutation(count, seed)`, each returning a permutation of `0..count-1` (a caller maps it onto any sequence). Implementations: `RandomnessUtil` (cryptographic, seeded variant via SplitMix64 + unbiased Fisher-Yates), `SeededRandomnessUtil` (deterministic stream for tests) and `FixtureRandomnessUtil` (fixed order).

## Acceptance coverage

| AC | Evidence |
|---|---|
| SOL-AC-01 deal | Engine deal test; Manager `StartDealsTheCompleteLayout`; bUnit deal render |
| SOL-AC-02 draw / recycle | Engine draw and pass-limit tests; Manager draw test; bUnit draw |
| SOL-AC-03 legal then illegal tableau move | Engine run and rejection tests (unchanged state); Manager rejected-move view; bUnit alert; integration |
| SOL-AC-04 Ace then suit | Engine foundation test; bUnit select-then-foundation |
| SOL-AC-05 King-only empty pile | Engine KingOnly tests |
| SOL-AC-06 win and stuck | Engine win/stuck/draw-to-stuck tests; Manager win and stuck with new deal; bUnit outcome and New deal |
| SOL-AC-07 identical on MAUI and Blazor | **Partial.** Blazor page and MAUI view model agree for the same deal and actions (`feature/maui`, [[maui-plan|MAUI plan]]); no window-level automation. Determinism is shown: same arrangement and actions give identical views, rejections and Blazor markup |

Accessibility: every face-up card and target is a native button with an aria-label and pressed state; status in `role=status`, rejections in `role=alert`; Escape and a Cancel button clear a selection; focus moves to New deal on a win or stuck result; suits are glyphs plus text names, not colour alone.

## Deviations and ambiguities

1. Util projects sit in `src\component\util\` (design text says `src/util`), matching the component layout and the reference-graph test.
2. "Stuck" needs an interpretation: a literal "any legal move" would almost never end a game. A move counts only if it goes to a foundation, goes from the waste to the tableau, or from the tableau exposes a face-down card or empties a pile onto another pile. King-led runs moved into empty piles, face-up rearrangements and foundation-to-tableau retreats do not count. Open for the CEO.
3. Stuck reason is `NoLegalMoveAfterThirdPass` once the third pass is in use, otherwise `NoLegalMove`.
4. Starting a new deal is rejected while a game is in play (`SOL-GAME-IN-PROGRESS`); allowed after a win or stuck result.
5. A foundation pile is not tied to a suit; an Ace may go on any empty foundation. Moving a foundation card back to the tableau is allowed.
6. Turning the waste over keeps the draw order (no shuffle).
7. A `NoGame` state has no snapshot.
8. The Blazor card layout is a simple click-to-select, click-to-place design; drag and drop is not provided.

## Open items

- CEO confirmation of ambiguity 2 and the Util folder layout.
- SOL-AC-07 window-level (UI automation) check of the MAUI client; the view-model parity check is done.
- Design approvals remain pending as noted above.
