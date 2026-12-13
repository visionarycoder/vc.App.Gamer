---
title: Backgammon requirements
address: gamer/business/backgammon/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-13
tags: [gamer, backgammon, requirements, board]
---

# Backgammon requirements

New game requested by the CEO on 2026-12-13 (BG-IN-001), added alongside the themed board art supplied the same day. Backgammon for two players sharing one device. The rules engine owns every invariant; the shell and clients present it unchanged. Dice come from the existing randomness capability so tests can fix the rolls.

## Rules

| Rule | Required behavior |
| --- | --- |
| BG-BR-001 | The board has 24 points, a bar and two off-board trays. Each side has 15 checkers. Standard start: 2 on the opponent's 24-point, 5 on the 13-point, 3 on the 8-point, 5 on the 6-point (from each side's own view). |
| BG-BR-002 | The side to move rolls two dice. Each die is a separate move of one checker by that many pips toward the player's home. Doubles play four times. |
| BG-BR-003 | A checker may land on an empty point, a point of its own colour, or a point holding exactly one opposing checker (a blot). Landing on a blot hits it and puts it on the bar. A point with two or more opposing checkers is blocked. |
| BG-BR-004 | A side with a checker on the bar must enter it before any other move, onto the opponent's home board by the die value. If it cannot enter, the turn passes. |
| BG-BR-005 | A side must use as many dice as it legally can. When only one die can be played, it must play the larger if either can be played. When no move is legal the turn passes with a stated reason. |
| BG-BR-006 | A side may bear checkers off only when all of its checkers are in its home board. An exact die removes a checker from that point; a higher die removes from the highest occupied point only when none is higher. |
| BG-BR-007 | The first side to bear off all 15 checkers wins. Scoring a gammon or backgammon, and the doubling cube, are outside this proposal. |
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
| BG-AC-08 | Bear off the 15th checker. | The game ends with a win and further moves are rejected. |
| BG-AC-09 | Play the same fixed rolls on MAUI and Blazor. | Both clients show the same board, dice, bar, trays, turn and rejection reasons. |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Variant | CEO | Confirm single-game scoring without gammons or the doubling cube (BG-BR-007). |
| Input | PO | Confirm moves are made by selecting a checker and a destination point, with dice moves chosen from the shown legal destinations. |
| Opponent | PO | Confirm two humans on one device, as the other board games (no computer opponent). |
| Art | PO | Board art is supplied (`backgammon.png`, both themes). Checker and dice art is not supplied; propose drawing them in the client from theme tokens, or request art. |

Draft; confers no authority until owners decide.
