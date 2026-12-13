---
title: UI look and feel implementation plan
address: suite/plan/ui-look-and-feel-plan
owner: agent/pm
status: draft
version: 0.1.1
last_updated: 2026-12-13
tags: [gamer, plan, ui, fluent-2, client]
---

# UI look and feel implementation plan

Draft plan for the [UI requirements](../business/requirements/ui-look-and-feel.md) under [[decisions|ADR-039]]. Nothing here is approved; the gate in [[status|work status]] stays `ready` and implementation waits for the `planned` gate.

## Scope

Presentation in `src/client/web/vc.Gamer.Client.Blazor` and `src/client/desktop/vc.Gamer.Client.Maui`, plus their view-model and parity tests. No change to Manager, Engine or Access components.

## Increments

| Increment | Outcome | Traces to |
| --- | --- | --- |
| UI-1 Theme and icons | Fluent 2 tokens with light and dark themes and the icon set in both clients; catalog and game chrome restyled | UI-FR-002, UI-FR-003 |
| UI-2 Card deck | Two selectable CEO-supplied PNG decks (Heritage, Midnight) rendered identically in both clients; Solitaire first | UI-FR-001 |
| UI-3 Card interaction | Select or drag, legal-target highlighting from the engine view, animated deal, draw and move, reduced-motion support; Solitaire first | UI-FR-004 |
| UI-4 Other card games | Gin Rummy and Five-Card Stud adopt the deck and interaction | UI-FR-001, UI-FR-004 |
| UI-5 Board games | Themed boards and pieces for Tic-Tac-Toe, Checkers and Chess (CEO confirmed 2026-12-13; the earlier deferral was scoped to the first cycle). Backgammon is a new game under `backgammon.md`, built as a later "next new requirement" phase (CEO, 2026-12-13) after UI-1 to UI-7, with its own help content, art and tests | UI-FR-001 |
| UI-7 Rules and how-to-play | Catalog help content for the existing games, the help page, first-play prompt and coach marks in both clients (CEO chose the combined page and coach marks in one increment, 2026-12-13) | UI-FR-006 |
| UI-6 Parity and accessibility | Parity tests cover new names and states; keyboard and screen-reader pass | UI-FR-005 |

## Dependencies and gates

1. PO and CEO confirm the drafted acceptance scenarios UI-AC-01 to UI-AC-09 (CEO decisions on deck art, Fluent packages and scope are recorded in ADR-039).
2. Approvals recorded, then the `planned` gate passes before UI-1 starts.
3. Each increment ends with `dotnet build Gamer.slnx -c Release` clean, all tests passing and a smoke launch of both clients.

## Risks

| Risk | Mitigation |
| --- | --- |
| No official Fluent 2 MAUI controls | Token `ResourceDictionary` and Fluent System Icons font; revisit if an official set ships |
| Deck art licensing | Original or openly licensed art only; record licences; no Microsoft Solitaire Collection assets |
| Visual parity between clients is hard to test | Parity stays at view-model and accessible-name level; manual visual review per increment |
| Animation harms accessibility | Honor the OS reduced-motion setting |
