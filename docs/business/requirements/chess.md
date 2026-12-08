---
title: Chess requirements
address: gamer/business/chess/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, chess, requirements, strategy]
---

# Chess requirements

Sixth game in the agreed sequence (GAM-IN-002) and the strategy category's first game. Two-player Chess for players sharing one device: White moves first. The full standard ruleset applies; the engine is the only authority on legality.

## Rules

| Rule | Required behavior |
| --- | --- |
| CHS-BR-001 | The board has 8 rows and 8 columns; each side starts with 16 pieces on the first row and second row (White) / eighth and seventh rows (Black). White moves first. |
| CHS-BR-002 | Piece movement follows the standard rules: pawn (forward, two from the start, capture diagonally), knight (L-shape, jumps), bishop (diagonal), rook (straight), queen (straight+diagonal), king (one square). |
| CHS-BR-003 | A move is legal only if it does not leave or place the mover's king in check; checks, checkmate and stalemate are detected by the engine. |
| CHS-BR-004 | Castling: the king moves two squares toward a rook only if neither piece has moved, no pieces stand between them, the king is not in check, and the king does not pass through or land on an attacked square. |
| CHS-BR-005 | En passant: a pawn that has moved two squares may be captured by an adjacent enemy pawn as if it had moved one, only on the immediately following move. |
| CHS-BR-006 | Promotion: a pawn reaching the last rank promotes; the MVP promotes to a queen automatically (the CEO may choose a promotion picker as a later increment). |
| CHS-BR-007 | Draws: stalemate, the fifty-move rule (50 moves by each side without a capture and without a pawn move), threefold repetition of the same position with the same side to move, and insufficient material for checkmate (king vs king, king+minor vs king). |
| CHS-BR-008 | A rejected move explains the reason (no active game, wrong side, not your piece, illegal move, would leave check) and preserves board, turn and result. |

## Acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| CHS-AC-01 | Start a new game. | The standard starting position; White to move; no result. |
| CHS-AC-02 | Run perft from the start position to depth 4 (and depth 5 if the test budget allows). | The move-generation counts match the known values (20/400/8902/197281; depth 5 = 4865609) proving movement and check filtering. |
| CHS-AC-03 | Play fool's mate (1. f3 e5 2. g4 Qh4#). | Black delivers checkmate; the game ends with a White loss; further moves are rejected. |
| CHS-AC-04 | Attempt castling through check, after moving the king or rook, and with pieces between. | Each attempt is rejected with the correct reason; a legal castling move is accepted and moves the rook too. |
| CHS-AC-05 | Set up en passant and capture; then delay the capture. | The immediate capture is legal and removes the passed pawn; a delayed capture is not. |
| CHS-AC-06 | Promote a pawn; reach stalemate; reach the fifty-move and threefold positions. | Promotion applies the documented choice; stalemate, fifty-move and repetition draws are announced. |
| CHS-AC-07 | Play identical openings on MAUI and Blazor. | Both clients show identical boards, turn, check/mate state and rejection reasons (SHELL-AC-07 pattern). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Promotion | CEO | Confirm automatic queen promotion for the MVP. |
| Draw material | TA | Confirm the insufficient-material set (CHS-BR-007). |
| Board presentation | AA | Confirm the client board layout and coordinate labels (A-H, 1-8). |

Draft; confers no authority until owners decide.
