---
title: UI look and feel requirements
address: gamer/business/ui-look-and-feel/requirements
owner: agent/po
status: draft
version: 0.1.0
last_updated: 2026-12-13
tags: [gamer, ui, fluent-2, requirements, card]
---

# UI look and feel requirements

CEO direction of 2026-12-13 for the MAUI and Blazor clients (GAM-TR-001, GAM-TR-002). Rules engines and game rules are unchanged; this document covers presentation only.

## Direction

| ID | CEO direction |
| --- | --- |
| UI-IN-001 | The apps work more like Microsoft Solitaire Collection, with card decks as the central visual and interaction model. |
| UI-IN-002 | Use Microsoft Fluent 2 for the look and feel. |
| UI-IN-003 | Add icons. |
| UI-IN-004 | Improve the user experience. |

## Requirements

| ID | Requirement | Source |
| --- | --- | --- |
| UI-FR-001 | Card games render card faces and backs from a selectable card deck, with the same look on MAUI and Blazor. | UI-IN-001 |
| UI-FR-002 | Fluent 2 design tokens (color, type, spacing, elevation, motion) and controls style both clients, including light and dark themes. | UI-IN-002 |
| UI-FR-003 | The catalog, game chrome and commands use a consistent Fluent icon set with accessible names. | UI-IN-003 |
| UI-FR-004 | Card interaction follows the Solitaire Collection pattern: select or drag to move, visible legal targets, and animated deal, draw and move. | UI-IN-001, UI-IN-004 |
| UI-FR-005 | The presentation keeps SHELL-FR-005 accessible play and the MAUI and Blazor parity of SHELL-AC-07. | UI-IN-004 |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Fluent 2 implementation | SA | Choose the Fluent 2 package or tokens for MAUI and for Blazor (for example Fluent UI Blazor); confirm licensing and fit with ADR-030. |
| Card deck art | CEO | Choose the source of deck art and whether decks are selectable. |
| Scope | PO | Confirm whether board games (Tic-Tac-Toe, Checkers, Chess) receive the same treatment as card games. |
| Acceptance | PO | Define acceptance scenarios for UI-FR-001 to UI-FR-005. |
