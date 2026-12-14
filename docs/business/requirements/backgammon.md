---
title: Backgammon requirements
address: gamer/business/backgammon/requirements
owner: agent/po
status: draft
version: 0.1.2
last_updated: 2026-12-13
tags: [gamer, backgammon, requirements, board]
---

# Backgammon requirements

New game requested by the CEO on 2026-12-13 (BG-IN-001), added alongside the themed board art supplied the same day. Backgammon for two players sharing one device. The rules engine owns every invariant; the shell and clients present it unchanged. Dice come from the existing randomness capability so tests can fix the rolls. The doubling cube is a decision-bearing rule the engine owns, not a client feature.

## Rules

| Rule | Required behavior |
| --- | --- |
| BG-BR-001 | The board has 24 points, a bar and two off-board trays. Each side has 15 checkers. Standard start: 2 on the opponent's 24-point, 5 on the 13-point, 3 on the 8-point, 5 on the 6-point (from each side's own view). |
| BG-BR-002 | The side to move rolls two dice. Each die is a separate move of one checker by that many pips toward the player's home. Doubles play four times. |
| BG-BR-003 | A checker may land on an empty point, a point of its own colour, or a point holding exactly one opposing checker (a blot). Landing on a blot hits it and puts it on the bar. A point with two or more opposing checkers is blocked. |
| BG-BR-004 | A side with a checker on the bar must enter it before any other move, onto the opponent's home board by the die value. If it cannot enter, the turn passes. |
| BG-BR-005 | A side must use as many dice as it legally can. When only one die can be played, it must play the larger if either can be played. When no move is legal the turn passes with a stated reason. |
| BG-BR-006 | A side may bear checkers off only when all of its checkers are in its home board. An exact die removes a checker from that point; a higher die removes from the highest occupied point only when none is higher. |
| BG-BR-007 | The first side to bear off all 15 checkers wins the game. The game is worth the cube value times 1 for a single win, 2 for a gammon (the loser has borne off none) and 3 for a backgammon (the loser has borne off none and has a checker on the bar or in the winner's home board). |
| BG-BR-010 | The doubling cube starts centred at 1. Before rolling, the side to move (or either side while centred) may offer a double. The opponent takes, and then owns the cube at the doubled value (2, 4, 8, 16, 32, 64), or drops and loses the game at the current value. Only the cube owner may redouble. A side may not double after the cube reaches 64. |
| BG-BR-008 | The first roll to decide who starts is one die each, re-rolled on a tie; the starter plays that roll. |
| BG-BR-009 | A rejected move explains the reason (no active game, wrong side, no roll, checker on the bar, blocked point, illegal bear-off) and preserves board, dice and turn. |

## Acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| BG-AC-01 | Start a new game. | 15 checkers per side in the standard layout, the bar and trays empty, and the opening roll decides the starter. |
| BG-AC-02 | Roll a 3 and a 1 and play both. | Each die moves one checker, the board updates, and the turn then passes. |
| BG-AC-03 | Roll doubles. | Four moves are available and used one at a time. |
| BG-AC-04 | Land on a single opposing checker. | It goes to the bar and its owner must enter it before any other move. |
| BG-AC-05 | Try to land on a point with two opposing checkers. | The move is rejected as blocked and nothing changes. |
| BG-AC-06 | Roll when no legal move exists. | The turn passes with the reason shown. |
| BG-AC-07 | Move all checkers home, then bear off with exact and higher dice. | Exact and highest-point rules apply; a bear-off before all are home is rejected. |
| BG-AC-08 | Bear off the 15th checker. | The game ends with a win, the score reflects single, gammon or backgammon times the cube, and further moves are rejected. |
| BG-AC-10 | Offer a double and the opponent takes. | The cube shows the doubled value on the taker's side and only the taker may redouble. |
| BG-AC-11 | Offer a double and the opponent drops. | The game ends, the offerer wins at the pre-double cube value. |
| BG-AC-09 | Play the same fixed rolls on MAUI and Blazor. | Both clients show the same board, dice, bar, trays, turn and rejection reasons. |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Variant | CEO | Decided 2026-12-13: doubling cube and gammon and backgammon scoring are included (BG-BR-007, BG-BR-010); single game, not a match (match play, the Crawford rule and the Jacoby rule are not included). |
| Input | CEO | Decided 2026-12-13: moves are made by selecting a checker and then a destination point, with dice moves chosen from the shown legal destinations. |
| Opponent | CEO | Decided 2026-12-13: two people on one device; no computer opponent at this time. |
| Art | CEO | Decided 2026-12-13: supplied by the CEO, ChatGPT-generated: boards, checkers (15 per side, red and light), dice (red and light, faces 1 to 6) and doubling cube faces 2 to 64, in the Heritage and Midnight themes, 256x256 PNG anchored at 128,128. |

Draft; confers no authority until owners decide.
