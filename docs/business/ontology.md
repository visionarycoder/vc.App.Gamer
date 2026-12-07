---
title: Gamer ontology
address: suite/business/ontology
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, ontology]
---

# Gamer ontology

Candidate terminology for the Gamer suite. The Product Owner approves terms after discovery; the CEO confirms the product direction. Entries link to the requirement that motivates them.

## Shell terms

| Term | Meaning and constraint | Source |
| --- | --- | --- |
| Shell | The application that hosts the game catalog and runs game sessions. The shell never decides move legality or outcomes. | GAM-SH-001, SHELL-FR-002 |
| Catalog | The shell's listing of available games, grouped by category. | SHELL-FR-001 |
| Category | A classification of games: board, card or strategy. A game belongs to exactly one category in the catalog. | GAM-SH-001 |
| Game | A playable rule set identified by a stable key, owned by one rules engine. The catalog shows a game as available or unavailable; it never invents rules. | SHELL-FR-001, SHELL-FR-002 |
| Session | One running instance of a game, governed by that game's rules engine from start until result. A new session has no inherited state. | SHELL-FR-002, SHELL-FR-003 |
| Result | The outcome a rules engine reports for a finished session: a win for one side, a draw, or the game-specific terminal states a rules engine defines. The shell displays results unchanged. | SHELL-FR-003 |
| Client | A presentation surface for the shell: the MAUI client or the Blazor client. Clients share the rules engines; neither decides rules independently. | GAM-TR-001, GAM-TR-002 |

## Shared game terms

| Term | Meaning and constraint | Source |
| --- | --- | --- |
| Player | A participant role. Local shared-device play needs no account; a player is identified by role (for example X and O), never by person. | tic-tac-toe.md, shell proposal scope |
| Turn | The opportunity to play. A rejected attempt consumes neither a turn nor a cell. | TTT-BR-002, TTT-BR-006 |
| Move | An accepted placement or action that changes game state exactly as the rules engine defines. | TTT-BR-006 |
| Rejection | A refused attempt with an explained reason. A rejection preserves board, turn and result. | TTT-BR-006 |
| Rules engine | The component that owns one game's invariants: legality, turn order, terminal states. Engines are pure: no UI, no clock, no storage. | SHELL-FR-002, VBD |
| Suite-local Ifx | The shared library inside this suite holding game contracts, primitives and catalog metadata. Upstream vc.Ifx stays read-only. | GAM-SH-003 |

## Game-specific terms

Game-specific terms (marks, board and cell for Tic-Tac-Toe; pieces and kings for Checkers; cards, hands, decks and piles for the card games) are defined in each game's requirements document and reconciled here when the Product Owner approves them.

## Status

Draft. No term is approved until the Product Owner records the approval and the CEO confirms the product direction. The [requirements intake](intake.json) indexes the source documents and their digests.
