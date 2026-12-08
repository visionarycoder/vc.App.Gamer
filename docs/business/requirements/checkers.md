---
title: Checkers requirements
address: gamer/business/checkers/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, checkers, requirements, board]
---

# Checkers requirements

Second game in the agreed sequence (GAM-IN-002). American checkers for two players sharing one device: Red moves first. The rules engine owns every invariant; the shell and clients present it unchanged.

## Rules

| Rule | Required behavior |
| --- | --- |
| CHK-BR-001 | The board has 8 rows and 8 columns; play uses the 32 dark squares. Each side starts with 12 men on the dark squares of its first three rows. Red moves first. |
| CHK-BR-002 | A man moves one square diagonally forward to an empty dark square. A man never moves backward and never jumps its own men. |
| CHK-BR-003 | A capture jumps an adjacent opposing man to the empty square immediately beyond it, diagonally. Captures are mandatory: when any capture exists, only capture moves are legal. |
| CHK-BR-004 | After a capture, if the same piece can capture again, the chain must continue in the same turn. A chain ends only when no further capture exists. |
| CHK-BR-005 | A man reaching the far row is crowned. A king moves and captures one square diagonally in any direction (flying kings are outside this proposal). A crowned man that lands on the far row with a capture available continues the chain as a king only if the chain rule requires it; the engine documents its choice in the design record. |
| CHK-BR-006 | A side wins when the opponent has no men left or no legal move. A draw is declared after 40 consecutive moves by each side without a capture and without any man advancement; the counter resets on a capture or advancement. |
| CHK-BR-007 | A rejected move explains the reason (no active game, wrong side, not your piece, illegal destination, mandatory capture elsewhere) and preserves board, turn and result. |

## Acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| CHK-AC-01 | Start a new game. | 12 Red men and 12 Black men on the dark squares of rows 1-3; Red to move; no result. |
| CHK-AC-02 | Move a man forward diagonally, then attempt a backward move. | The forward move places the man and passes the turn; the backward move is rejected with the illegal-move reason and changes nothing. |
| CHK-AC-03 | Create a capture opportunity, then attempt a non-capture move. | The non-capture move is rejected (mandatory capture); the capture is accepted and removes the jumped man. |
| CHK-AC-04 | Set up a chain capture. | The whole chain completes in one turn; every jumped man is removed; the turn passes once at the end. |
| CHK-AC-05 | Move a man to the far row. | The man becomes a king and moves/captures diagonally in any direction from then on. |
| CHK-AC-06 | Reduce one side to no men, then block its only remaining piece. | Both conditions end the game with a win for the other side; further moves are rejected. |
| CHK-AC-07 | Play 40 move pairs without capture or advancement. | A draw is announced; the board and turn state are preserved for display. |
| CHK-AC-08 | Play the same opening sequence on MAUI and Blazor. | Both clients show identical board contents, turn and rejection reasons (SHELL-AC-07 pattern). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Variant | CEO | Confirm American checkers (flying kings excluded, mandatory captures, 40-move draw) as the rules baseline. |
| Crowning chain | SA | Confirm the engine's crowning-chain choice (CHK-BR-005) in the design record. |
| Draw rule | PO | Confirm the 40-move draw counter semantics. |

Draft; confers no authority until owners decide.
