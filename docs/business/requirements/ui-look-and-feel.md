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

## Acceptance scenarios

Card games only (Solitaire, Gin Rummy, Five-Card Stud), per the CEO decision of 2026-12-13. Each runs on MAUI and Blazor.

| ID | Given and when | Expected observation |
| --- | --- | --- |
| UI-AC-01 | Open a card game with the default deck, then select the second deck in settings. | Every card face and back uses the chosen deck; the choice persists after restart; card identity (rank, suit) and accessible names are unchanged. |
| UI-AC-02 | Open any card game in light theme, then dark theme (and with the OS high-contrast setting on). | Colors, type, spacing and corner radius follow the Fluent 2 tokens; all text and cards stay legible; no control is clipped. |
| UI-AC-03 | Open the catalog and a game screen. | Every game and every command (new deal, draw, settings, back) shows an icon, and each icon has an accessible name equal to the existing label. |
| UI-AC-04 | In Solitaire, select a card, then move it by drag and by selecting a target. | Legal targets are highlighted from the engine view; the move succeeds the same way both ways; an illegal drop is rejected with the engine's reason and the cards return. |
| UI-AC-05 | Deal, draw and move in Solitaire with animation on, then with the OS reduced-motion setting on. | Deal, draw and move animate briefly; with reduced motion they complete without animation; the final state is identical. |
| UI-AC-06 | Play a full Gin Rummy hand and a Five-Card Stud deal. | Both use the selected deck and the same selection pattern; results match the engine unchanged (SHELL-FR-003). |
| UI-AC-07 | Play the same actions by keyboard only and with a screen reader. | Every move is possible, focus lands where the view model nominates, and status and rejections are announced (SHELL-FR-005). |
| UI-AC-08 | Play identical actions on MAUI and Blazor. | Status, rejection text, accessible names and selected-deck state match (SHELL-AC-07 pattern). |
| UI-AC-09 | Open Tic-Tac-Toe, Checkers and Chess. | They behave and look as before this change (board games deferred). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Fluent 2 implementation | SA | **Decided 2026-12-13 (CEO):** Fluent UI Blazor for Blazor; Fluent 2 tokens and Fluent System Icons font for MAUI (ADR-039). |
| Card deck art | CEO | **Decided 2026-12-13:** two selectable decks: the public-domain Vector-Playing-Cards set (default) and an original AI-generated set (ADR-039). |
| Scope | CEO | **Decided 2026-12-13:** card games only for now; Tic-Tac-Toe, Checkers and Chess unchanged. |
| Acceptance | PO | **Drafted 2026-12-13** (UI-AC-01 to UI-AC-09); awaiting PO and CEO confirmation. |
