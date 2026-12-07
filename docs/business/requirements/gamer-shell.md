---
title: Gamer shell requirements
address: gamer/business/shell/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, shell, requirements]
---

# Gamer shell requirements

vc.App.Gamer is a shell that runs multiple games: board games, card games and strategy games. Tic-Tac-Toe is the first game and the framework proof. The shell, not any single game, is the delivered application.

## Product direction

Original CEO statements, preserved verbatim. The 2026-12-04 statements were recorded in the previous attempt (archived outside the suite); they remain the product baseline because the CEO reissued the same direction on 2026-12-06.

| Input | User statement | Date | Effect |
| --- | --- | --- | --- |
| GAM-SH-001 | "Gamer should be a shell that runs multiple games. Board games. Card games. Strategy games." | 2026-12-06 | The application is a catalog shell hosting multiple games across three categories. |
| GAM-SH-002 | "Tic-Tac-Toe was intended to be a MVP to prove the vc.Framework. Create a full featured gaming application." | 2026-12-06 | Tic-Tac-Toe proves the pipeline first; the full suite follows the agreed sequence. |
| GAM-SH-003 | "You can create a local Ifx (software framework) to address shared libraries." | 2026-12-06 | A suite-local Ifx holds the shared game contracts and primitives. Upstream vc.Ifx stays read-only. |
| GAM-IN-001 | "I want it to be an exemplar for using the vc.Framework." | 2026-12-04 | Requirements stay traceable through design, implementation and verification. |
| GAM-IN-002 | "I agree with the implementation sequence." | 2026-12-04 | Sequence: Tic-Tac-Toe, Checkers, Solitaire, Gin Rummy, Five-Card Stud, Chess. |
| GAM-IN-003 | "I want to implement clients in Maui and Blazor. Use Aspire." | 2026-12-04 | Both clients and the Aspire AppHost are in scope. |
| TTT-IN-001 | "Can you create the requirements documentation for Tic-tac-toe?" | 2026-12-04 | Tic-Tac-Toe requirements exist at [tic-tac-toe.md](tic-tac-toe.md) revision 0.1.1. |

## Game catalog

Categories are first-class: the shell groups games by category and the contract carries the category so a game never hard-codes its placement.

| Category | Games (agreed sequence) | Requirements document |
| --- | --- | --- |
| Board | Tic-Tac-Toe, Checkers | [tic-tac-toe.md](tic-tac-toe.md), checkers.md |
| Card | Solitaire, Gin Rummy, Five-Card Stud | solitaire.md, gin-rummy.md, five-card-stud.md |
| Strategy | Chess | chess.md |

Additional games in any category are additive: a new game needs a rules engine, a catalog entry and client presentation, and must not change another game's rules.

## Shell feature requirements

Proposed for CEO approval. Each row needs an owner decision before it becomes a delivery baseline.

| ID | Feature | Required behavior | Acceptance |
| --- | --- | --- | --- |
| SHELL-FR-001 | Catalog | The shell lists every available game with its category. A player selects a game to start. Unavailable games are shown as unavailable, never silently missing. | SHELL-AC-01 |
| SHELL-FR-002 | Session | Starting a game opens one session governed by that game's rules engine. The shell never decides move legality or outcomes. | SHELL-AC-02 |
| SHELL-FR-003 | Result | The shell displays the result the rules engine reports. The shell cannot alter, invent or hide a result. | SHELL-AC-03 |
| SHELL-FR-004 | Navigation | A player can leave a game and return to the catalog. Whether an abandoned session survives is undecided (see decisions). | SHELL-AC-04 |
| SHELL-FR-005 | Accessible play | Every shipped game is playable with keyboard and screen reader, without relying on color alone (TTT-BR-008 pattern per game). | SHELL-AC-05 |
| GAM-TR-001 | MAUI client | A .NET MAUI client supports the complete catalog and every shipped game, including accessible input. | SHELL-AC-06 |
| GAM-TR-002 | Blazor client | A Blazor web client supports the same journeys in a browser. Both clients use the same rules engines; neither decides rules independently. | SHELL-AC-07 |
| GAM-TR-003 | Aspire orchestration | An Aspire AppHost coordinates the local development environment, including the web app and any backing services. The launch path for the MAUI target against that environment is documented. | SHELL-AC-08 |

## Proposed acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| SHELL-AC-01 | Open the catalog on either client. | Every shipped game appears exactly once with its category; selecting a game starts a fresh session under that game's rules. |
| SHELL-AC-02 | Play a full game of Tic-Tac-Toe through the shell. | Moves are accepted and rejected only by the Tic-Tac-Toe rules engine; the shell shows the engine's turn, result and rejection reasons unchanged. |
| SHELL-AC-03 | Finish a game on one client and start it again. | The finished result is displayed until the player starts again or leaves; a new session has no inherited state. |
| SHELL-AC-04 | Leave a game mid-session and return to the catalog. | The documented navigation behavior holds (decision pending: discard vs preserve). |
| SHELL-AC-05 | Use keyboard only, with a screen reader, on each shipped game. | Start, play, recover from rejection, identify the result and play again are possible without a pointer; positions and contents are announced. |
| SHELL-AC-06 | Play every shipped game on the MAUI client. | Each game completes end-to-end on device with the same results as the Blazor client for identical inputs. |
| SHELL-AC-07 | Play identical move sequences on MAUI and Blazor. | Both clients show identical cell/board contents, turn and result for every action. |
| SHELL-AC-08 | Start the local environment from a clean machine with documented prerequisites. | The Aspire dashboard shows the web app and required services ready; both clients complete a game without manual endpoint edits. |

## Outside the current proposal

Deferred; the CEO may revisit any of these as separate increments: online or remote play, player accounts, cumulative scores and leaderboards, saved games across restarts, undo and resignation, clocks, matchmaking, tournaments, Android/iOS/macOS MAUI targets, localization, and additional strategy games beyond Chess.

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Scope and sequence | CEO | Confirm the six-game catalog and the delivery sequence (GAM-IN-002). |
| Navigation state | CEO and PO | Decide whether an abandoned session survives navigation (SHELL-FR-004). |
| Persistence | CEO and PO | Decide whether results or settings persist across restarts. |
| Accessibility targets | PO | Confirm supported interaction modes and acceptance targets per game. |
| Technology baseline | EA | Record MAUI target platforms, Blazor hosting model, Aspire version and supported browsers. |
| Verification | TA | Define independent checks for reachable positions, rejection behavior and accessible play. |

This page is a draft inventory and confers no authority. Decisions are recorded against it only when an owner makes them.
