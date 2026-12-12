---
title: Gin Rummy implementation plan
address: suite/plan/gin-rummy-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, gin-rummy]
---

# Gin Rummy implementation plan

Branch `feature/gin-rummy` (worktree `E:\dev\wt\gamer-gin`), built on the merged Solitaire, Checkers and Chess slices and Util.Randomness. Not merged to main, not pushed.

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified** and the CEO chose to proceed unqualified. No approval or evidence record was created or edited.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions and this plan records that fact. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## CEO decisions applied

- OQ-08: two players on one device with a hand-over screen. The incoming player confirms before their hand is shown; the outgoing hand is hidden again after every discard.
- OQ-17: the non-dealer plays first; an empty stock ends the hand as a draw with no score; a player may not draw back the card they just discarded.
- OQ-18: gin bonus 25, undercut bonus 25, a knock wins the deadwood difference, game to 100, no layoff.
- Per-game Session Manager with its own `.Contract`; the Engine stays pure and receives its card arrangement from the Manager, which asks `IRandomnessUtil`.

## Components built

| Component | Projects | Traces to |
|---|---|---|
| Engine GinRummyRefereeing | `.Contract`, `.Service` | GIN-BR-001..007: deal, draw, discard, melds and deadwood, knock, gin, scoring, game end, privacy views, snapshot |
| Manager GinRummySession | `.Contract`, `.Service` | start, reveal, draw, discard, knock, gin, view, next hand, start again, leave |
| Catalog / Composition / Client | edits only | gin-rummy shipped; DI registration; `/games/gin-rummy` screen with scoped CSS |

The scoped CSS bundle (`vc.Gamer.Client.Blazor.styles.css`) is linked from `App.razor`.

## Acceptance coverage

| AC | Evidence |
|---|---|
| GIN-AC-01 deal | Engine deal test (10 + 10, one turned up, 31 in stock, non-dealer first, hidden); Manager start; bUnit hand-over; integration |
| GIN-AC-02 draw | Engine stock and discard draw tests and wrong-turn/stage rejections; Manager draw; bUnit draw to 11 cards |
| GIN-AC-03 discard | Engine discard, own-discard and not-in-hand tests; Manager discard hides hand; bUnit discard returns to hand-over; integration |
| GIN-AC-04 melds and deadwood | Engine analysis: sets, runs, Ace low only, no wrap, best arrangement, invalid hands |
| GIN-AC-05 knock and gin | Engine knock at 10 accepted and at 11 rejected, gin, knock-at-zero as gin, undercut, tie, no layoff; Manager rejected knock leaves game unchanged; bUnit rejection alert and knock result |
| GIN-AC-06 scoring and game end | Engine target reached, winner, next hand dealer alternation and scores carried, draw hand; Manager draw hand and next hand; bUnit result and next hand |
| GIN-AC-07 identical on MAUI and Blazor | **Partial.** Blazor page and MAUI view model agree for the same arrangement and actions (`feature/maui`, [[maui-plan|MAUI plan]]); no window-level automation. Determinism is shown: the same arrangement gives identical snapshots, views and markup |

Accessibility: cards are native buttons with an aria-label (name and meld or deadwood state) and `aria-pressed`; status in `role=status`, rejections in `role=alert`; Escape clears a selection; focus moves to the reveal or next-hand button; suits are glyphs plus names, not colour alone. Hidden hands are never rendered, not just visually hidden.

## Deviations and ambiguities

1. GIN-AC-01 says 32 cards in stock; the ontology reading of 31 after the turn-up card is implemented (52 - 20 - 1).
2. Player Two deals the first hand, so Player One plays first; the dealer alternates each hand.
3. When the stock is empty after a discard the hand ends as a draw, scores unchanged.
4. A knock with zero deadwood is treated as gin; a gin claim with deadwood is rejected.
5. Equal deadwood after a knock is a tie and nobody scores.
6. The own-discard rule is almost vacuous in normal play because the discard is always hidden after a turn change; it is enforced and tested through a restored position.
7. No big gin and no exposed melds; melds are found automatically with the lowest deadwood (Ace 1, 2-10 pips, face cards 10).
8. Click-to-select with Discard, Knock and Go gin buttons; the engine rejects with a reason rather than the UI hiding options.

## Open items

- CEO confirmation of ambiguities 1, 3 and 5.
- GIN-AC-07 window-level (UI automation) check of the MAUI client; the view-model parity check is done.
- Design approvals remain pending as noted above.
