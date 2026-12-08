---
title: Five-Card Stud requirements
address: gamer/business/five-card-stud/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, five-card-stud, requirements, card]
---

# Five-Card Stud requirements

Fifth game in the agreed sequence (GAM-IN-002). Two-player Five-Card Stud for players sharing one device: each player receives five cards and the best five-card poker hand wins the pot.

## Rules

| Rule | Required behavior |
| --- | --- |
| FCS-BR-001 | A standard 52-card deck is shuffled; each player receives exactly five cards. The deal order and any hole-card arrangement follow the documented choice (CEO decision pending; the MVP deals five face-up cards to each player because both players share one device). |
| FCS-BR-002 | Hand ranks, strongest first: straight flush, four of a kind, full house, flush, straight, three of a kind, two pair, one pair, high card. A straight is A-2-3-4-5 or 5-high through A-high; Ace plays high or low in A-2-3-4-5 only. |
| FCS-BR-003 | Ties compare kickers by the standard ranking; identical best five-card hands tie and the pot is split (or the documented tie behavior applies). |
| FCS-BR-004 | Betting rounds, antes and folded hands are outside this MVP proposal; the CEO may add them as a separate increment. The MVP is deal-and-showdown. |
| FCS-BR-005 | After the showdown the result is displayed and a new deal is available. |

## Acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| FCS-AC-01 | Start a new deal. | Each player holds exactly five cards from one shuffled deck; no card is dealt twice. |
| FCS-AC-02 | Evaluate each hand rank with a fixture hand. | The engine ranks every fixture correctly, including wheel straight (A-2-3-4-5) and ace-high straight (10-J-Q-K-A). |
| FCS-AC-03 | Compare two pair vs pair, flush vs straight, and kicker ties. | The stronger hand wins; kicker ties compare the documented way. |
| FCS-AC-04 | Deal identical five-card hands to both players. | The tie is announced with the documented split behavior. |
| FCS-AC-05 | Play identical deals on MAUI and Blazor. | Both clients show identical hands and results (SHELL-AC-07 pattern). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Betting | CEO | Confirm deal-and-showdown MVP; betting is a later increment. |
| Deal visibility | PO | Confirm five face-up cards for shared-device play. |
| Tie behavior | PO | Confirm split-pot semantics. |

Draft; confers no authority until owners decide.
