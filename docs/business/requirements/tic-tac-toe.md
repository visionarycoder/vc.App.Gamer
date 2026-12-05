---
title: Tic-Tac-Toe requirements
address: gamer/business/tic-tac-toe/requirements
owner: agent/po
status: draft
version: 0.1.1
last_updated: 2026-12-04
tags: [gamer, requirements, tic-tac-toe]
---

# Tic-Tac-Toe requirements

Two players take turns marking a shared board. The first player to complete a line wins. If the last empty cell fills without a winning line, the game ends in a draw.

This is the first proposed playable increment of **vc.App.Gamer**. It demonstrates how a business decision can be traced from a player journey through a rule to an observable acceptance result. The examples describe expected behavior. Independent verification and user acceptance remain pending.

## Product direction

| Input | User statement on December 4, 2026 | Effect |
| --- | --- | --- |
| GAM-IN-001 | “I want it to be an exemplar for using the vc.Framework.” | Keep requirements traceable through delivery. |
| GAM-IN-002 | “I agree with the implementation sequence.” | Tic-Tac-Toe precedes Checkers, Solitaire, Gin Rummy, Five-Card Stud and Chess. |
| TTT-IN-001 | “Can you create the requirements documentation for Tic-tac-toe?” | Document the first game for review. |
| GAM-IN-003 | “I want to implement clients in Maui and Blazor. Use Aspire.” | Require both clients and Aspire in the first increment. |

**Proposed scope.** Two people share one device and agree who plays X and O. X starts each game. The game assigns every local selection to the active mark. It cannot establish which person made the selection. No player account is required. Local play describes the players sharing one device. Offline operation remains undecided. The players may start another game after a result.

Computer opponents, remote play, undo, resignation, clocks, saved games, history, cumulative scores and alternate board sizes are outside this proposal. The Product Owner should revisit these options when planning subsequent play modes. The [standard game description](https://mathworld.wolfram.com/Tic-Tac-Toe.html) supplies the game convention. The local interaction choices are product proposals.

## Player journeys and feature requirements

| Priority | Feature | Use case and starting condition | Player action and observable outcome | Acceptance |
| --- | --- | --- | --- | --- |
| 1 | TTT-FR-001 Start | TTT-UC-001 Two players have selected Tic-Tac-Toe with no game in progress. | Either player starts a game. Both see nine empty cells and X to move. | AC-01 |
| 2 | TTT-FR-002 Play | TTT-UC-002 A game is active. | The active player selects an empty cell. Both see the mark and the next turn or final result. An invalid choice leaves the same player able to retry. | AC-02–06 |
| 3 | TTT-FR-003 Finish | TTT-UC-003 A legal choice completes a line or fills the board. | Both players see the final position and winner or draw. Further moves cannot alter it. | AC-07–11 |
| 4 | TTT-FR-004 Play again | TTT-UC-004 The players have reviewed a finished game. | Either player starts another game. Both see a fresh board with X to move. An active game cannot be overwritten. | AC-12 |
| Across all | TTT-FR-005 Accessible play | TTT-UC-005 A player uses a keyboard or screen reader. | The player can start, inspect, play, recover from a rejected move, identify the result and play again without relying on color or a pointer. | AC-13 |

## Client and orchestration requirements

GAM-IN-003 establishes the technology choices. The following criteria propose how to demonstrate them.

| ID | Requirement | Acceptance |
| --- | --- | --- |
| GAM-TR-001 | Provide a .NET MAUI client supporting the complete game, including accessible input and play again. | AC-01–14 |
| GAM-TR-002 | Provide a Blazor web client supporting the same journeys in a browser. | AC-01–14 |
| GAM-TR-003 | Use an Aspire AppHost to coordinate the local development environment, including the web app and any required backing services. Document how to launch the MAUI target against that environment. | AC-15 |

Both clients must use the same game rules. Neither may independently decide move legality or outcomes. Each client must support a complete game on its own device. Switching clients during a game and synchronizing a live game across devices are outside this proposal.

## Proposed terminology

These candidate meanings apply to this game at revision 0.1.1. The Product Owner can reconcile them with the suite ontology during discovery.

| Term | Meaning and constraint | Source |
| --- | --- | --- |
| Game | One board and two player roles from start until win or draw. A new game has no inherited moves. | TTT-FR-001, TTT-FR-004 |
| Player and mark | Each player has exactly one distinct symbol, X or O, for the game. A mark records ownership of a cell. | TTT-FR-002 |
| Board and cell | The board has three rows and three columns. Each intersection is one cell, either empty or occupied by one mark. | TTT-FR-001 |
| Turn and move | A turn is the opportunity to play. A move is an accepted placement. A rejected attempt consumes neither a cell nor a turn. | TTT-FR-002 |
| Winning line | Three cells in one complete row, column or main diagonal bearing the same mark. | TTT-FR-003 |
| Result | A win for X, a win for O or a draw. A finished game has exactly one result and no active player. | TTT-FR-003 |

## Business rules

Columns A, B and C run left to right. Rows 1, 2 and 3 run top to bottom. A1 is the upper left cell. These coordinates identify positions independently of the client.

| Rule | Required behavior | Acceptance |
| --- | --- | --- |
| TTT-BR-001 | Accept a placement only at an existing empty cell. Never replace or move a mark. | AC-03, AC-04 |
| TTT-BR-002 | X moves first. Accept only the active mark. After a legal nonterminal move, pass the turn to the other mark exactly once. | AC-01, AC-02, AC-05 |
| TTT-BR-003 | After placing a mark, award its owner a win if it completes any listed line. Multiple lines on one move yield one win. | AC-07–09 |
| TTT-BR-004 | Declare a draw only when all nine cells are occupied and neither player has won. Evaluate victory first. | AC-08–10 |
| TTT-BR-005 | Start with nine empty cells, no result and X active. A new game is available before play or after completion only. | AC-01, AC-12 |
| TTT-BR-006 | An accepted move changes exactly the chosen cell. A rejected action explains the reason and preserves the board, turn and result. | AC-02–06, AC-11, AC-12 |
| TTT-BR-007 | Display the current turn during play. On completion display the winner and winning line or lines, or a draw. Keep the final board visible until the players leave or start again. Reject further moves. | AC-07–11 |
| TTT-BR-008 | Provide keyboard access, visible focus, readable cell positions and contents, and accessible turn, error and result announcements. | AC-13 |

**All eight winning lines**

| Direction | Cell triples |
| --- | --- |
| Rows | A1 B1 C1 · A2 B2 C2 · A3 B3 C3 |
| Columns | A1 A2 A3 · B1 B2 B3 · C1 C2 C3 |
| Diagonals | A1 B2 C3 · C1 B2 A3 |

## State transitions and decision order

Apply the first matching row. Evaluate the last three rows against the board including the proposed legal placement.

| Current state | Action or condition | Effect | Next state |
| --- | --- | --- | --- |
| No game, won or drawn | Start | Initialize under TTT-BR-005 | X to move |
| X or O to move | Start | Preserve current game and explain why | Unchanged |
| No game, won or drawn | Attempt placement | Reject because no game is active | Unchanged |
| X or O to move | Wrong mark, invalid coordinate or occupied cell, checked in that order | Reject with the first applicable reason | Unchanged |
| X or O to move | Placement completes a line | Place mark and identify winner | Won |
| X or O to move | No line and no empty cells remain | Place mark and announce draw | Drawn |
| X or O to move | Otherwise | Place mark and announce next player | Other mark to move |

In every reachable position, X and O have equal counts or X has one additional mark. During play equal counts imply X to move. A win ends play immediately, even when empty cells remain.

## Acceptance scenarios

Each sequence starts with a fresh game unless stated otherwise. Coordinates are successive accepted moves starting with X. For every rejected attempt compare all cells, active mark and result before and after. Where the client prevents an action, verify the unavailable choice in the client and the rejection separately at the game boundary.

| ID | Given and when | Expected observation |
| --- | --- | --- |
| AC-01 | Before starting, attempt A1, then start. | First attempt rejected. All cells empty, X active, no result. |
| AC-02 | Play A1 B2. | Only A1 contains X and B2 contains O. Turn passes to O then X. |
| AC-03 | Play A1. Attempt A1 again, then play B2. | Occupied cell reported. O retains the turn and places at B2. |
| AC-04 | Attempt D1 and A0. | Both are outside the board. X can still make the first move. |
| AC-05 | Play A1. Attempt an explicitly attributed X move at B1. | Wrong turn reported. B1 remains empty and O is active. |
| AC-06 | Play A1 B1 A2 B2. | Two marks in a column do not win. X remains able to play. |
| AC-07 | For each listed line, let X take its cells in order and O take any two distinct cells outside it on intervening turns. Also play A1 A2 B1 B2 C3 C2. | All eight X cases win on move five. In the separate game O wins on move six along A2 B2 C2. |
| AC-08 | Play A1 B1 C1 A2 B2 C2 B3 A3 C3. | X wins on move nine along A1 B2 C3. No draw. |
| AC-09 | Play A1 B1 C1 A2 A3 C2 C3 B3 B2. | X completes both diagonals on move nine. Show both lines and a single X win. |
| AC-10 | Play A1 B1 C1 B2 A2 C2 B3 A3, then C3. | After eight moves X is active. After nine the board is full with no line. Announce a draw. |
| AC-11 | Play A1 A2 B1 B2 C1 and attempt C3. Also attempt A1 after AC-10. | Both attempts rejected because play has ended. The first game still shows X winning the top row and C3 empty. The second still shows a draw. |
| AC-12 | Attempt a new game after A1. Separately start again after each of an X win, O win and draw. | Active game preserved with O to move. Each completed game can be replaced by an empty board with X active and no prior result or highlights. |
| AC-13 | Using only the keyboard with a screen reader, start, play A1, revisit A1, then play A2 B1 B2 C1 and start again. | Focus is visible. Each cell exposes its position and contents. Occupancy is conveyed, O retains the turn after revisiting A1, and the player hears turn changes, X’s top-row win and the fresh X turn. |
| AC-14 | Play AC-11’s winning sequence and AC-10’s draw by touch in MAUI and by pointer in Blazor. Repeat the occupied-cell attempt in AC-03. | After every action both clients show identical cell contents, turn or result and rejection reason. One gesture places at most one mark. |
| AC-15 | From a clean local start with documented prerequisites, run the Aspire AppHost. Open Blazor and launch the documented MAUI target. Play AC-11 in each. | The Aspire dashboard shows the web app and required services ready. Both clients complete the game without manually starting backing services or editing endpoint addresses. |

## Decisions before planning

All items below are unresolved pending owner review. The proposal has no approval or execution evidence. Record decisions against this revision before treating it as a delivery baseline.

| Area | Owner | Decision needed |
| --- | --- | --- |
| Behavior and terminology | Product Owner | Confirm local shared play, X opening, new-game restrictions, journeys and candidate meanings. |
| Accessibility | Product Owner | Confirm supported interaction modes and acceptance targets for AC-13. |
| Performance | Solution Architect | Establish target devices, move-response threshold and measurement window. |
| Resilience and data | Product Owner and Solution Architect | Confirm whether leaving or closing discards play and whether any state must survive interruption. |
| Security and regulatory | Security Architect and Product Owner | Review shared-device trust, data collection and applicable obligations. |
| Operations | Infrastructure AA and DevOps Architect | Identify supported environments and how to verify and restore a working installation. |
| Verification | Test Architect | Define independent checks for reachable positions, rejection behavior and accessible play on the chosen client. |
| Technology | Enterprise Architect | Record MAUI, Blazor and Aspire versions, MAUI target platforms, supported browsers, Blazor hosting model and offline expectations. |

See the [framework adoption guide](https://github.com/visionarycoder/vc.Framework/blob/main/docs/adoption.md) and [requirements review process](https://github.com/visionarycoder/vc.Governance/blob/0f87cae3437002d2f7ec41d087c675a3adfa83ea/docs/software-delivery-governance/workflows/project-delivery.md#review-requirements-before-committing-work).
