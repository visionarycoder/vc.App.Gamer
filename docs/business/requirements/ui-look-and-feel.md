---
title: UI look and feel requirements
address: gamer/business/ui-look-and-feel/requirements
owner: agent/po
status: draft
version: 0.1.4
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
| UI-IN-005 | Every game has a rules and game play screen explaining how the game works (business rules) and how it is played (UI interactions). The CEO did not prescribe the presentation. |

## Requirements

| ID | Requirement | Source |
| --- | --- | --- |
| UI-FR-001 | Card games render card faces and backs from a selectable card deck, with the same look on MAUI and Blazor. | UI-IN-001 |
| UI-FR-002 | Fluent 2 design tokens (color, type, spacing, elevation, motion) and controls style both clients, including light and dark themes. | UI-IN-002 |
| UI-FR-003 | The catalog, game chrome and commands use a consistent Fluent icon set with accessible names. | UI-IN-003 |
| UI-FR-004 | Card interaction follows the Solitaire Collection pattern: select or drag to move, visible legal targets, and animated deal, draw and move. | UI-IN-001, UI-IN-004 |
| UI-FR-006 | Every game has a help page (Goal, Rules, Controls, Tips) opened from a help button in the game and from its catalog tile, and a one-time first-play prompt that offers the page or short coach marks over the live board, with skip and replay. The rules text is catalog data shared by both clients; the controls text and coach marks name the interactions of that client. Backgammon joins when it is built. | UI-IN-005, UI-IN-004 |
| UI-FR-005 | The presentation keeps SHELL-FR-005 accessible play and the MAUI and Blazor parity of SHELL-AC-07. | UI-IN-004 |

## Acceptance scenarios

Card games only (Solitaire, Gin Rummy, Five-Card Stud), per the CEO decision of 2026-12-13. Each runs on MAUI and Blazor.

| ID | Given and when | Expected observation |
| --- | --- | --- |
| UI-AC-01 | Open a card game with the default deck (Heritage), then select Midnight in settings. | Every card face and back uses the chosen deck; the choice persists after restart; card identity (rank, suit) and accessible names are unchanged. |
| UI-AC-02 | Open any card game in light theme, then dark theme (and with the OS high-contrast setting on). | Colors, type, spacing and corner radius follow the Fluent 2 tokens; all text and cards stay legible; no control is clipped. |
| UI-AC-03 | Open the catalog and a game screen. | Every game and every command (new deal, draw, settings, back) shows an icon, and each icon has an accessible name equal to the existing label. |
| UI-AC-04 | In Solitaire, select a card, then move it by drag and by selecting a target. | Legal targets are highlighted from the engine view; the move succeeds the same way both ways; an illegal drop is rejected with the engine's reason and the cards return. |
| UI-AC-05 | Deal, draw and move in Solitaire with animation on, then with the OS reduced-motion setting on. | Deal, draw and move animate briefly; with reduced motion they complete without animation; the final state is identical. |
| UI-AC-06 | Play a full Gin Rummy hand and a Five-Card Stud deal. | Both use the selected deck and the same selection pattern; results match the engine unchanged (SHELL-FR-003). |
| UI-AC-07 | Play the same actions by keyboard only and with a screen reader. | Every move is possible, focus lands where the view model nominates, and status and rejections are announced (SHELL-FR-005). |
| UI-AC-08 | Play identical actions on MAUI and Blazor. | Status, rejection text, accessible names and selected-deck state match (SHELL-AC-07 pattern). |
| UI-AC-10 | Open a game's help from its catalog tile and from inside the game. | The same page opens with the Goal, Rules, Controls and Tips sections; the rules text matches the engine rules in the game's requirements; closing returns to where the player was. |
| UI-AC-11 | Launch a game for the first time, then again. | A one-time prompt offers the help page or coach marks; coach marks can be skipped and replayed from the help page; the prompt does not return unless replayed. |
| UI-AC-12 | Open help with a keyboard and a screen reader, and with reduced motion on. | All content is reachable and announced in reading order; coach marks need no animation; MAUI and Blazor show the same rules text (SHELL-AC-07 pattern). |
| UI-AC-09 | Open Tic-Tac-Toe, Checkers and Chess. | They use the themed board art and piece art in the selected theme, and behave as before (rules unchanged). |

## Decisions before planning

| Area | Owner | Decision needed |
| --- | --- | --- |
| Fluent 2 implementation | SA | **Decided 2026-12-13 (CEO):** Fluent UI Blazor for Blazor; Fluent 2 tokens and Fluent System Icons font for MAUI (ADR-039). |
| Card deck art | CEO | **Decided 2026-12-13:** two selectable CEO-supplied decks, Heritage (default) and Midnight (ADR-039). |
| Scope | CEO | **Decided 2026-12-13:** card games only for now; Tic-Tac-Toe, Checkers and Chess unchanged. |
| Acceptance | PO | **Drafted 2026-12-13** (UI-AC-01 to UI-AC-09); awaiting PO and CEO confirmation. |

## Board art (2026-12-13)

The CEO supplied themed board art (Heritage and Midnight) for Chess, Checkers and Backgammon, generated by ChatGPT. The CEO confirmed on 2026-12-13 that it is applied (UI-5), which supersedes the earlier "board games unchanged" decision (that was scoped to the first development cycle only). Tic-Tac-Toe boards and piece art for Chess, Checkers and Tic-Tac-Toe (`gamer-game-pieces.zip`, 8 px-agnostic 256x256 anchor 128,128, per-theme) were supplied too. The CEO also asked for a Backgammon game, registered as `backgammon.md` (BG-IN-001); Backgammon checker, dice and doubling-cube art was supplied afterwards, so no art is missing. Deck art is likewise AI-generated by ChatGPT on 2026-12-13.
