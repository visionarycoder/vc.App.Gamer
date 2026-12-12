---
title: Five-Card Stud implementation plan
address: suite/plan/five-card-stud-plan
owner: agent/pm
status: draft
version: 0.1.0
last_updated: 2026-12-12
tags: [gamer, plan, five-card-stud]
---

# Five-Card Stud implementation plan

Branch `feature/five-card-stud` (worktree `E:\dev\wt\gamer-stud`), built on main (Tic-Tac-Toe, Checkers, Chess, Solitaire, Util.Randomness). Not merged, not pushed.

## Host qualification and approvals (honest record)

- The protected runtime host is **not qualified** and the CEO chose to proceed unqualified. No approval or evidence record was created or edited.
- The `planned` gate in [[status|work status]] was not passed through the normal workflow; the CEO delegated the decisions and this plan records that fact. The design's own approvals remain pending.
- Upstream repositories were read-only. `E:\dev\gamer-host\home` and tokens were not touched.

## Decisions applied (CEO-delegated)

- Scope is deal and showdown only: no betting or chips. Two players share one device; all ten cards are face up.
- Deal alternates from Player One (arrangement entries 0, 2, 4, 6, 8 to Player One; 1, 3, 5, 7, 9 to Player Two).
- Equal ranks tie and the pot is split equally; suits never break a tie.
- The Engine never shuffles: the Manager asks `IRandomnessUtil.CreatePermutation(52)`. Deck order is Clubs, Diamonds, Hearts, Spades, Ace to King.
- Ace is low only in the wheel (A-2-3-4-5, five high); no wraparound.
- Phases: NoGame, Dealt, Showdown. Showdown is an explicit step; a new deal is allowed only after it.

## Components

| Project | Role |
| --- | --- |
| `vc.Gamer.Engine.FiveCardStudRefereeing.Contract` / `.Service` | Pure deal, showdown, hand ranking, compare, snapshot/restore |
| `vc.Gamer.Manager.FiveCardStudSession.Contract` / `.Service` | Session lifecycle with revisions via `IGameStateAccess`; uses `IRandomnessUtil` |
| `vc.Gamer.Client.Blazor` `FiveCardStud.razor` + scoped `.razor.css` | Accessible screen at `/games/five-card-stud` |
| Shared (minimal) | `Gamer.slnx`, `GamerModule`, Composition csproj, `catalog.json` (shipped), `Home.razor` route, Blazor csproj, `App.razor` scoped-CSS bundle link |

## Acceptance coverage

| AC | Evidence |
| --- | --- |
| FCS-AC-01 deal | Engine deal tests; Manager start tests; bUnit `DealShowsTwoLabelledHands…`; integration composed-stack test |
| FCS-AC-02 ranking | Engine hand-category, kicker and wheel tests |
| FCS-AC-03 winner | Engine compare tests; Manager showdown; bUnit `ShowdownAnnouncesTheWinner…` |
| FCS-AC-04 tie | Engine equal-hands test; bUnit `TieIsAnnounced…` |
| FCS-AC-05 determinism / parity | Engine and Manager determinism tests; bUnit identical-markup test. cross-client parity is shown between the Blazor page and the MAUI view model by the MAUI plan tests (`feature/maui`); window-level automation is not done |

Existing catalog, Home and composition tests were updated for five shipped games.

## Open items

- Deal order, face-up visibility and tie handling were decided here; product-owner confirmation is pending.
- Betting rounds and chips are out of scope for this slice.
- The scoped CSS bundle link relies on static web assets; verify outside Development hosting.
