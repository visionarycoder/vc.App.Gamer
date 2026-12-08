---
title: Solitaire requirements
address: gamer/business/solitaire/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, solitaire, requirements, card]
---

# Solitaire requirements

Third game in the agreed sequence (GAM-IN-002). Klondike solitaire for one player: a standard 52-card deck, seven tableau piles, a stock and waste, and four foundations.

## Rules

| Rule | Required behavior |
| --- | --- |
| SOL-BR-001 | The deal puts 1 card on pile 1, 2 on pile 2, ... 7 on pile 7; only the top card of each pile is face up. The remaining 24 cards form the stock, drawn one at a time to the waste (draw-one is the decision; draw-three is outside this proposal). |
| SOL-BR-002 | The stock cycles: when exhausted, the waste reverses back into the stock (no redealcycle limit is outside this proposal; the engine documents its choice). |
| SOL-BR-003 | A tableau pile builds down by one in alternating colors (for example Red 7 on Black 8). Only face-up top cards and face-up descending alternating-color runs may move as a unit. |
| SOL-BR-004 | An empty tableau pile accepts only a King (or a face-up King run). The decision to allow any card on an empty pile is outside this proposal. |
| SOL-BR-005 | A foundation builds up by one in the same suit, starting from an Ace. Any face-up Ace moves to an empty foundation; the next card of that suit continues it. |
| SOL-BR-006 | A move is legal only if the rules above allow it; an illegal move is rejected with a reason and changes nothing. |
| SOL-BR-007 | The game is won when all 52 cards rest on the four foundations. The game is stuck when no legal move exists; the player may start a new deal. Undo is outside this proposal. |

## Acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| SOL-AC-01 | Start a new deal. | 28 tableau cards in 7 piles (top card face up), 24 stock cards, empty waste and foundations. |
| SOL-AC-02 | Draw the stock repeatedly. | Cards move stock to waste one at a time; when the stock empties the waste recycles per SOL-BR-002. |
| SOL-AC-03 | Move a legal tableau sequence; then an illegal one. | The legal move relocates the run; the illegal move is rejected with a reason and changes nothing. |
| SOL-AC-04 | Place an Ace, then continue its suit. | The Ace founds; subsequent same-suit ascending cards may follow. |
| SOL-AC-05 | Attempt to place a non-King on an emptied tableau pile. | The placement is rejected (Kings only per SOL-BR-004). |
| SOL-AC-06 | Reach a won position; then a stuck position. | The win is announced with all 52 cards on foundations; a stuck position reports no legal moves and offers a new deal. |
| SOL-AC-07 | Play identical actions on MAUI and Blazor. | Both clients show identical piles, waste, foundations and rejection reasons (SHELL-AC-07 pattern). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Draw count | CEO | Confirm draw-one (SOL-BR-001). |
| Stock recycling | PO | Confirm the waste-recycling behavior (SOL-BR-002). |
| Empty pile contents | PO | Confirm Kings-only (SOL-BR-004). |

Draft; confers no authority until owners decide.
