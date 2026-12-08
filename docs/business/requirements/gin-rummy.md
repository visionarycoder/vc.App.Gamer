---
title: Gin Rummy requirements
address: gamer/business/gin-rummy/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-06
tags: [gamer, gin-rummy, requirements, card]
---

# Gin Rummy requirements

Fourth game in the agreed sequence (GAM-IN-002). Two-player Gin Rummy for players sharing one device: a standard 52-card deck, ten-card hands, draw-and-discard until a player knocks or gins.

## Rules

| Rule | Required behavior |
| --- | --- |
| GIN-BR-001 | Each player holds 10 cards. The deal alternates between the players; the dealer's first hand is decided by the documented choice (CEO decision pending). The remaining 32 cards form the stock with its top card turned up as the discard pile start (the decision to seed the discard pile is pending). |
| GIN-BR-002 | On a turn a player draws exactly one card (stock top or discard top), then discards exactly one card. |
| GIN-BR-003 | A meld is a set (three or four of the same rank) or a run (three or more consecutive cards of the same suit). An Ace is low only (A-2-3); A-2-3 does not wrap. |
| GIN-BR-004 | Deadwood is the count of cards not in any meld of the player's hand. A player may knock when deadwood is 10 or fewer; a player gin s when the whole hand forms melds (deadwood 0). |
| GIN-BR-005 | On a knock the opponent may lay out their melds and, if their deadwood is strictly less than the knocker's, undercut. The engine documents the scoring it applies (standard: win scores 100 plus the opponent's deadwood; gin adds a bonus; undercut scores the knocker's hand value plus 100? — CEO/PO decision pending, engine stays neutral). |
| GIN-BR-006 | The game ends when a player reaches the target score (100 is the modern target; 250 is traditional — CEO decision pending). |
| GIN-BR-007 | Exposed melds during play, scoring variants and game-to variants are outside this proposal unless the CEO decides otherwise. |

## Acceptance scenarios

| ID | Given and when | Expected observation |
| --- | --- | --- |
| GIN-AC-01 | Start a new game. | Each player holds 10 cards; the stock holds 32; the discard pile state matches the documented deal. |
| GIN-AC-02 | Draw from the stock; then from the discard. | Both draws are accepted and remove the drawn card; drawing when the stock is empty follows the documented recycle-or-end choice. |
| GIN-AC-03 | Discard; then attempt to draw your own discard. | The discard is accepted; drawing your own discard follows the documented choice (default: allowed, as in standard play). |
| GIN-AC-04 | Form a set and a run; compute deadwood. | The engine reports the correct deadwood count for the hand. |
| GIN-AC-05 | Knock with deadwood 10; then knock with deadwood 11. | The first is accepted; the second is rejected with the reason. |
| GIN-AC-06 | Gin the hand; then undercut a knock. | Gin is detected with deadwood 0; an undercut is detected when the opponent's deadwood is strictly lower; scores follow the documented decision. |
| GIN-AC-07 | Play identical sequences on MAUI and Blazor. | Both clients show identical hands, discard, deadwood and results (SHELL-AC-07 pattern). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Deal and discard seed | PO | Confirm the deal order and discard-pile seeding (GIN-BR-001). |
| Scoring and target | CEO | Confirm the scoring table and the target score (GIN-BR-005, GIN-BR-006). |
| Exposed melds | CEO | Confirm whether exposed melds are in scope. |

Draft; confers no authority until owners decide.
